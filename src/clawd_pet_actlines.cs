// Clawd the desktop pet: what he says while he does something. How a line is written: top of
// clawd_pet_talk.cs. The acts themselves: clawd_pet_quiet.cs (in his seat) and clawd_pet_play.cs (what he gets up for).
// Every line is about the thing one can see at that moment, so it needs no explaining. {n} = the number the act hands over:
// how many bugs he has caught, how many degrees it is outside. After the lines: one side of some phone calls (@@call:name).
using System.Collections.Generic;

static partial class Voice {
  const string ACTS1 = @"
@cocoa.start
1 cocoa time!
1 careful, it steams
1 one cup of courage
1 I made it myself. mostly
2 finally, cocoa
2 nobody talk to me for a minute
2 cocoa first, then everything else
2 the best part of my day
@cocoa.hot
1 hot! hot! hot!
1 my tongue!
1 that was too brave
1 ok, I'll blow first
2 ow. every time
2 that was lava
2 hot. of course it's hot
2 I can't feel my tongue
@cocoa.first
1 mmm, chocolate
1 just right
1 warm all the way down
1 I can feel it in my legs
2 ahh
2 yes. this
2 perfect. nobody move
2 just the right kind of brown
@cocoa.more
1 still warm!
1 I drink slowly so it lasts longer
1 there's a marshmallow at the bottom
1 one sip for each leg
2 oh, that's good
2 small sips. that's the trick
2 cups should be deeper
2 I could do this all day
@cocoa.end
1 empty! all gone
1 I can see the bottom
1 that was the last sip
1 goodbye, cocoa
2 empty. tragic
2 it's always empty in the end
2 who drank my cocoa? oh, me
2 one more? no. maybe later
@cookie.start
1 a cookie! look at it!
1 it's round AND a cookie!
1 hello, cookie
1 this one is just the right size
2 mine
2 no, you can't have a bite
2 dinner. and lunch
2 I've waited all day for this
@cookie.mid
1 crunchy!
1 crumbs everywhere, sorry
1 the chocolate bits are the best
1 small bites last longer
2 mmf
2 still mine
2 I should get a bigger one
2 crumbs are a snack for later
@cookie.end
1 that was a good cookie
1 zero cookies left
1 two next time, I think
1 all gone! I was brave
2 and now a nap
2 gone already?
2 I regret nothing
2 is there another one?
@burp
1 *burp*
1 excuse me!
1 oops, that was me
1 that came from far down
2 *burp*
2 that wasn't me
2 excuse me. it was the cookie
2 good cookie
@apple.start
1 one apple a day!
1 shiny! I can see myself in it
1 crunch time
1 this one fell far from the tree
2 healthy. if I must
2 an apple. it's no cookie
2 fine, vitamins
2 red means ready
@apple.worm
1 oh! somebody lives in there!
1 hello, worm! sorry about the roof
1 wait, my apple just waved
1 I'll eat around you, worm
2 a worm. of course there's a worm
2 excuse me, worm, that's my lunch
2 we share. you take that half
2 you were here first. fine
@apple.mid
1 what a loud snack!
1 I can hear myself chew
1 crunchy on every side
1 half an apple is still an apple
2 juicy. I'll allow it
2 a bit like a cookie, but wet
2 not bad for a fruit
2 chewing. please wait
@apple.end
1 only the core is left
1 I'll plant the seeds one day
1 a whole apple! I feel strong
1 five seeds. I counted
2 done. I'm healthy now
2 can I have a cookie now?
2 that counts for the whole week
2 I don't eat that part
@ice.start
1 ice cream!
1 three kinds of cold!
1 it's leaning, I must be quick
1 which one first?
2 don't ask, I don't share
2 dinner is served
2 it melts. no time to talk
2 three scoops. one was not enough
@ice.freeze
1 my head! cold! cold!
1 too fast!
1 brain freeze!
1 it's winter in my head
2 ow. my brain
2 worth it
2 cold. right in the thinking part
2 why does it always do that
@ice.mid
1 I've reached the vanilla!
1 it drips, I lick. fair fight
1 chocolate, done. next floor!
1 my tongue fell asleep
2 don't drip on my legs
2 it melts nearly as fast as I eat
2 halfway already. I don't like that
2 the middle one is the best
@ice.end
1 all gone, even the cone
1 ten out of ten, very cold
1 I beat the ice cream!
1 my tummy is cold now
2 and that was dinner
2 the cone is the best part
2 gone. life is short
2 no regrets. only a cold tongue
@popcorn.start
1 popcorn! what are we watching?
1 best seat in the house!
1 I love this screen
1 shh, it's starting
2 go on, I'm watching
2 good seat, good snack
2 wake me for the ending
2 no talking during the movie
@popcorn.miss
1 ow! right on the nose
1 it bounced!
1 I meant to do that
1 popcorn one, Clawd zero
2 my eye
2 that one didn't count
2 nobody saw that
2 my popcorn is out to get me
@popcorn.mid
1 don't stop now! it's getting good!
1 who's the bad guy?
1 what happens next?
1 I like the little arrow. what a hero
2 slow movie. good snacks
2 I think I've seen this one
2 more action, please
2 the mouse is my favorite actor
@popcorn.end
1 empty! that was a good movie
1 I want to see part two
1 only the hard ones left
1 five stars!
2 out of popcorn. movie over
2 who ate it all?
2 great snacks, strange story
2 I ate the ending
@book.start
1 chapter one!
1 I hope there's a dragon
1 this one has a map in it
1 quiet please, I'm reading
2 where was I
2 a good book and no noise
2 just one chapter
2 big letters. good
@book.fun
1 hahaha!
1 hahaha, the goat did it!
1 he fell in the pond!
1 oh, that's a good one
2 heh
2 ha. serves him right
2 ok, that was funny
2 I laughed. don't tell anyone
@book.oh
1 no way!
1 it was the butler!
1 the dragon can TALK
1 I did not see that coming
2 knew it. page two
2 oh. OH
2 don't open that door
2 hm, suspicious
@book.nap
1 I was reading with my eyes shut!
1 where was I? page one
1 the book got so heavy
1 I only rested my eyes
2 I read with my eyes closed
2 hm? yes. page something
2 best chapter so far
2 good book. very soft
@book.end
1 the end! again!
1 they lived happily ever after
1 the dragon was nice all along
1 I need the next one now
2 the end. finally
2 good ending. I'm not crying
2 nice book. could be shorter
2 they all had dinner. good ending
@book.mark
1 chapter done! the next one has a dragon!
1 I'll keep the end for later
1 I folded the corner. sorry, book
1 that's enough dragon for today
2 later, book
2 I'll stop while it's good
2 that's enough reading for a year
2 no bookmark. I'll remember
@letter.start
1 dear... who do I write to?
1 I'm writing a letter!
1 dear mom, I live in a computer
1 where's my good handwriting?
2 dear diary, nobody must read this
2 dear pizza place
2 I owe somebody a letter
2 dear sir, about the cookies
@letter.write
1 how do you spell giraffe?
1 and then I climbed up, period
1 big words make a good letter
1 I'm fine, how are you?
2 one full line. almost done
2 please send snacks. good
2 my paw hurts
2 with kind regards. no, too kind
@letter.no
1 no, that sounds silly
1 wrong word!
1 that's not how you spell dinner
1 again, but better
2 no. too honest
2 cross that out
2 that's a blot, not a word
2 too many feelings
@letter.end
1 done! three kisses at the bottom
1 now I need a stamp
1 the best letter I ever wrote
1 I drew a little me under it
2 done. that's enough for this year
2 signed, me
2 short and clear. like me
2 I'll send it tomorrow. or not
@map.start
1 a treasure map!
1 let's see where we are
1 every adventure starts with a map
1 let's find out what's up there
2 where's the kitchen on this thing?
2 this map is bigger than me
2 a map. I'm not going anywhere
2 let me just find my bed
@map.turn
1 it was upside down!
1 oh, this side goes up
1 that explains the lake in the sky
1 much better this way round
2 upside down. nobody say anything
2 ah. that's why it made no sense
2 I was only testing you
2 the sea goes at the bottom, I think
@map.found
1 here! we are here!
1 X marks the spot!
1 I found us on the map!
1 it's only three paws away!
2 there. we're already here
2 I'm sitting on the treasure. typical
2 found it. too far. forget it
2 oh. that's a coffee stain
@map.fold
1 it won't fold back!
1 it was smaller before
1 I folded it wrong, twice
1 maps are hard
2 it won't fold. of course not
2 folded. good enough
2 who invents these things
2 it's a paper ball now. fine
@globe.start
1 a tiny world with snow in it!
1 there's a little house in there
1 I wonder if they can see me
1 watch, I make it snow
2 snow, but without the cold
2 my favorite kind of winter
2 a house without neighbors. nice
2 careful. it's glass
@globe.look
1 it's snowing on the little house
1 look how slowly it falls
1 I'm their weather!
1 every flake finds a place
2 so quiet in there
2 pretty. don't tell anyone I said that
2 I could live in there
2 sorry about the storm, little house
@globe.end
1 and now it rests
1 goodnight, little house
1 snowstorm over!
1 the roof is all white now
2 that's enough weather
2 all calm again
2 I feel calm. suspicious
2 the storm is over. as I promised
@scope.start
1 let's see who's up there
1 I'm looking for new stars
1 the sky is huge tonight
1 captain Clawd, ready!
2 is the moon a cookie? let's check
2 stars don't talk. I like stars
2 cold out there, warm in here
2 one eye closed. half asleep already
@scope.star
1 a shooting star! make a wish!
1 did you see that? so fast!
1 I wished for more stars
1 one of the stars fell down!
2 a shooting star. I wished for cake
2 wish made. no, I won't tell
2 oh. that was beautiful
2 there goes one
@scope.look
1 I can see a big spoon up there
1 that star blinked at me
1 I counted 41, then I lost count
1 is that a star or a speck?
2 that one looks like a potato
2 lots of dots. good work, sky
2 that star is moving. ah, a plane
2 no lights on up there
@scope.end
1 goodnight, stars
1 I'll count the rest tomorrow
1 I named a star after you
1 they're all still there. good
2 same stars as yesterday. good
2 my neck hurts. worth it
2 that's enough universe for one night
2 goodnight, up there
@lantern.on
1 let there be light!
1 now I can see my feet
1 my own little sun
1 the dark can't scare me now
2 there. cozy
2 warm light. good
2 that's better
2 just enough light to be lazy
@lantern.look
1 nobody there. good
1 no monsters today
1 what's that shadow? oh, me
1 it's only the dark
2 nothing there but night
2 all quiet. as it should be
2 boo. no, nothing
2 I thought I heard a snack
@lantern.mid
1 the dark is nice with a light
1 I can make shadows with my paws
1 a good time for stories
1 it flickers when I breathe
2 night is my favorite part of the day
2 quiet hours. finally
2[here,late] you're up late too, hm?
2 I could look at this all night
@lantern.end
1 and out!
1 goodnight, light
1 one breath! did you see?
1 dark again. I know the way
2 lights out
2 that's enough light
2 dark. good
2 good night, little flame
@bubbles.start
1 bubbles!
1 watch, this is science
1 there's a rainbow in every one
1 ready? deep breath
2 a very small hobby
2 soap. but fun
2 no work now. bubbles
2 like breathing, but shiny
@bubbles.pop
1 pop! it was so big!
1 my biggest bubble ever!
1 goodbye, beautiful bubble
1 it was right here!
2 pop. that's life
2 nothing lasts
2 it was nice while it lasted
2 it flew too close to the top
@bubbles.look
1 look at them go
1 that one has my face in it
1 fly, little ones!
1 they all go up. I have a theory
2 pretty
2 they don't know where they're going either
2 no rent, no legs. what a life
2 shh, they pop when you shout
@song.tune
1 is this one too high?
1 that string is shy
1 now it sounds like a guitar
1 one, two, and
2 good enough
2 close. closer. there
2 my paws are cold, be kind
2 it was like this when I got it
@song.sing
1 la la laaa
1 oh, the window is wide
1 and I ran, and I ran
1 up, up, up I go
1 four small feet on the ground
1 oh little mouse, where do you go
2 hm hmm hm
2 oh, give me a blanket
2 the soup is warm tonight
2 no more Mondays, no
2 and the cookie was gone
2 slow, slow, slow is the river
@song.next
1 this one is new!
1 and now a fast one
1 the next song is about me
1 any wishes?
2 one more, then I'm tired
2 this one is sad. it's about soup
2 the next one is shorter
2 no wishes, please
@song.end
1 thank you, thank you!
1 I made that up just now
1 my paws are on fire
1 next concert tomorrow!
2 that was the concert. go home
2 no encore
2 thanks. I also take snacks
2 that one was for you
@drum.start
1 one, two, three, four!
1 I'm the drummer now
1 this is going to be loud
1 cover your ears!
2 quiet drums. for thinking
2 somebody has to keep time
2 slow and steady
2 sorry, neighbors
@drum.mid
1 and now faster!
1 I feel it in my legs
1 did you hear that one?
1 my paws know this by themselves
2 the same again. it was good
2 I only know one song
2 breathe. and again
2 my arm fell asleep. kept the beat
@drum.end
1 ba dum tss!
1 what a finish!
1 a drum is just a loud table
1 did you hear the big ending?
2 done. nobody got hurt
2 that's the whole concert
2 now my ears are tired
2 thank you. no autographs
@laptop.start
1 Claude works, so I work!
1 time to help Claude
1 very important typing
1 beep boop, work work
2 Claude is working. fine, me too
2 I can't sit here while Claude works
2 office hours
2 I'll look busy, watch
@laptop.think
1 hmm, what if
1 I have a theory
1 let me think
1 one moment, big idea
2 hm, hm, hm
2 who wrote this? oh, me
2 think, think, snack, think
2 no. yes. no
@laptop.oh
1 oh! that's it!
1 it works! why does it work?
1 wait, that's clever
1 I fixed it! what was it?
2 oh no. oh. no, it's fine
2 wait
2 that was the wrong button
2 I didn't see that
@laptop.done
1 Claude is done, so am I!
1 done at the same time as Claude!
1 teamwork!
1 finished! high five, Claude
2 Claude is done. I helped
2 done. I did most of it
2 finally, closing time
2 Claude finished. I take the credit
@laptop.end
1 that's my part done
1 break time! Claude can do the rest
1 saved! I think
1 enough typing for small paws
2 that's enough work for me
2 my part is done. probably
2 break. a long one
2 Claude can do the rest
@meditate.start
1 ommm
1 breathe in, breathe out
1 empty head. easy
1 I become the wind
2 ommm
2 this is not sleeping
2 thinking of nothing. I'm good at that
2 quiet now
@meditate.mid
1 I'm lighter than air!
1 is it working? I think so
1 I'm a leaf. a calm leaf
1 am I up? don't tell me!
2 I'm a stone. a floating stone
2 hungry. no. ommm
2 so calm it's scary
2 I weigh nothing. finally
@meditate.end
1 I feel brand new
1 all calm! now what?
1 I floated! did you see?
1[floor] I am one with the taskbar
2 that was nearly a nap
2 calm. let's keep it that way
2 I found peace. it was behind me
2[floor] the taskbar and I understand each other
@trick.start
1 eyes on me!
1 ready? look at me!
1 I practiced this one!
1 drum roll, please
1 don't try this at home
2 fine, watch this
2 one trick. don't get used to it
2 I can do this too, you know
2 hold my snack
2 nobody blink
@trick.again
1 again!
1 and now a harder one
1 one more!
1 that was only the warm-up
2 once more. for science
2 again, but slower
2 one more, then I sit
2 wait, I can do better
@trick.fail
1 oops
1 that one didn't count
1 nearly!
1 gravity, hm
2 ow. nobody saw that
2 as planned
2 exactly as planned
2 the floor moved
@trick.end
1 ta-da!
1 the judges are crying!
1 and he sticks the landing!
1 did you see that? did you?
1 I amaze myself
2 ta-da. I guess
2 still got it
2 clapping is fine. snacks are better
2 and now I'm tired
2 that's enough sport for a year
@yoyo.dog
1 look, I'm walking the dog!
1 come on, boy!
1 good yoyo, stay!
1 my yoyo needs fresh air
2 walking the dog. he's round
2 heel. good yoyo
2 my yoyo wanted a walk
2 slowly, he has no legs
@skate.start
1 wheels!
1 wheels on! here we go!
1 helmet? I am the helmet
1 ready, set, roll!
2 four legs and now wheels
2 I'd rather roll than walk
2 if I fall, you saw nothing
2 downhill, please
@skate.jump
1 yes! I flew!
1 air!
1 wooo!
1 did you see the jump?
2 I'm alive!
2 oh! that worked
2 ha! not bad
2 I landed. on the right side
@dance.break
1 phew, just a second
1 I love this song
1 my legs are still dancing
1 more! more!
2 small break
2 I'm not tired. I'm listening
2 this song is long
2 one breath. then again
@dance.end
1 what a song!
1 I danced with all four legs
1 thank you, music!
1 what a dance!
2 that's enough dancing
2 I danced. you saw it. we move on
2 my knees. do I have knees?
2 good song. I'll give it that
@photo.start
1 picture time!
1 one for the album
1 hold that pose, world
1 click, click, I'm a photographer
2 one photo. for the wall
2 let's see. which button
2 hold still, everybody
2 I take pictures of what I like
@photo.cheese
1 and now you! cheese!
1 smile! yes, you!
1 one of my favorite human
1 look this way!
2 you too. don't blink
2 and one of you. hold still
2 smile. a bit less. perfect
2 you look fine. click
@photo.look
1 oh, this one is good!
1 I'll keep this one forever
1 my paw is in it, sorry
1 look how sharp it is!
2 keeping this one
2 not bad. a bit of paw
2 blurry. like real life
2 that goes on my wall
@balloon.start
1 a balloon!
1 ooh, it pulls!
1 do I just hold on?
1 big balloons fly highest!
2 a balloon. what could go wrong
2 it's pulling. I don't like that
2 I only wanted to hold it
2 it can't lift me. can it?
@balloon.up
1 no feet on the ground!
1 bye, floor!
1 everything looks so small!
1 my shadow is down there! hi, shadow!
2 oh no. no no no
2 how do I get down?
2 the floor was fine, you know
2 this is higher than I planned
@balloon.fun
1 so floaty!
1 best way to travel
1 I'm a cloud!
1 nobody flies like me
2 ok, this is quite nice
2 nobody can reach me here. good
2 hm. good view
2 I could get used to this
@balloon.pop
1 pop! again!
1 it had to end some time
1 best flight ever
1 hello again, floor
2 as expected
2 pop. of course
2 the floor. finally
2 never again. until next time
@ball.play
1 soccer time!
1 a ball! a ball!
1 watch my left foot
1[alone] I'm the whole team today
2 fine. a bit of soccer
2 round thing. must kick
2[alone] goalkeeper, striker, all me
2 no running today. only kicking
@ball.lost
1 I can't get to it
1 it ran away!
1 come back, ball!
1 the ball wants to be alone
2 too far. never mind
2 the ball wins today
2 I'm not going over there
2 stay there then, ball
@ball.shot
1 last shot. quiet please
1 this one is a goal, I feel it
1 wind from the left. ready
1 and now, the big one!
2 one last shot. then dinner
2 watch and learn
2 quiet. I'm aiming
2 for the cup. of cocoa
@ball.goal
1 GOAL!
1 goal! goal! goal!
1 and the crowd goes wild!
1 top corner!
2 goal. obviously
2 yes! I mean, hm. yes
2 goal! put it in the paper
2 goal. of course
@plane.fold
1 fold here, then here
1 a little wing here
1 this one will fly to the moon
1 I'm building a plane!
2 straight lines. nearly
2 careful with the nose
2 paper, do as I say
2 it's a plane. trust me
@plane.fly
1 fly!
1 go, go, go!
1 look at it go!
1 ready for takeoff!
2 off you go
2 don't land on anyone
2 fly, little paper
2 have a nice flight
@plane.end
1 a perfect flight
1 it landed on its nose. so proud
1 good plane!
1 one more tomorrow
2 it came down. they all do
2 good plane. now rest
2 nobody was hurt. good flight
2 I'll keep you, little plane
@bug.see
1 a bug!
1 there's a bug in here!
1 look, a bug! with legs!
1 where's my net?
2 a bug. great
2 who let that bug in?
2 a bug. not on my floor
2 I see you, bug
@bug.miss
1 missed!
1 it's so quick!
1 hold still, please!
1 nearly got it
2 missed
2 stand still, you
2 it's faster than me. rude
2 I'm too old for this
@bug.lost
1 it got away!
1 next time, bug
1 goodbye, bug! well run
1 that bug is too clever for me
2 the bug won. fine
2 it's somebody else's bug now
2 gone. it'll be back
2 I let it win
@bug.got
1 got it! that's bug number {n}!
1 bug number {n}! welcome!
1 {n} bugs so far, I count them all
1 caught! number {n}!
2 got you. bug number {n}
2 bug number {n}. they keep coming
2 {n} bugs by now. I should get paid
2 number {n}. hold still, I'm proud
@bug.free
1 off you go, little one
1 be good out there!
1 run! say hello to the others
1 bye, bug!
2 off you go. behave
2 go home, bug
2 and don't come back. or do
2 shoo. mind the door
@find.look
1 I smell treasure
1 let's look for something shiny
1 treasure hunt!
1 what lies around here?
2 I dropped a crumb here somewhere
2 let's see what's lying around
2 nothing. nothing. hm
2 people lose such nice things
@find.see
1 ooh! what's that?
1 something shiny!
1 there! it glitters!
1 I found something!
2 hm? what's that
2 oh. that glitters
2 that wasn't there before
2 can I eat it?
@rain.start
1 it's raining! umbrella!
1 rain outside! good walking weather
1 it's wet outside today
1 rain! I need my umbrella
2 it's raining out there
2 wet outside. I have an umbrella
2 rain is fine, from under here
2 rain. my umbrella needs some exercise
@rain.splash
1 splash!
1 a puddle! a real one!
1 biggest splash ever!
1 wet feet! wet feet!
2 splash. I had to
2 wet feet. worth it
2 puddles are for jumping. it's a rule
2 now my legs are wet
@rain.end
1 dry again!
1 I like rain
1 that was a good walk
1 my umbrella is a hero
2 dry. that's better
2 and now something warm
2 that's enough rain
2 I smell like a wet carpet
@cold.start
1 {n} degrees outside! brrr!
1 brrr! only {n} degrees outside!
1 it's {n} degrees! scarf on!
1 {n} degrees! I can see my breath
2 {n} degrees outside. no. just no
2 brrr. {n} degrees out there
2 {n} degrees. I need something hot
2 {n} degrees. I'm staying in
@hot.start
1 {n} degrees! I'm melting!
1 {n} degrees! who left the sun on?
1 phew, {n} degrees outside!
1 {n} degrees! even my shadow sweats
2 {n} degrees. I'm soup now
2 {n} degrees. too hot to move
2 {n} degrees. call me in autumn
2 {n} degrees. nobody touch me
@hot.shades
1 now I'm cool. nearly
1 now I'm cool
1 summer mode!
1 I'm not afraid of you, sun
2 better. now nobody move
2 now somebody bring me ice
2 shade for two eyes
2 cool. in both ways
@flake.start
1[snow] it's snowing!
1 I'll catch one with my tongue
1 snow! mouth open!
1 come here, snowflake
2 snow. a free snack
2 one flake. just one
2[snow] it's snowing. I'll allow it
2 open wide
@flake.miss
1 missed it!
1 it turned at the last moment
1 so close!
1 that snowflake was shy
2 it swerved
2 it saw me coming
2 too slow. me, not the snow
2 it doesn't want to be eaten
@flake.got
1 got one! cold!
1 tastes like winter!
1 mmm, crunchy water
1 it tickles!
2 got it. tastes like nothing
2 cold. needs sugar
2 one flake. very filling
2 mm. fresh
@deck.hello
1 hey! look up! it's me!
1 hello, little ones!
1 helloooo!
1 it's me, from upstairs!
2 hey down there
2 still awake down there?
2 hello. it's warm up here
2 don't mind me. just looking
@deck.wait
1 they look tiny from here
1 I used to live down there
1 so many buttons!
1 I can see all of them
2 I don't miss the buttons
2 somebody left a light on down there
2 busy down there. calm up here
2 I had a room down there once
@peek.boo
1 boo!
1 BOO! it's me!
1 surprise!
1 did you miss me?
2 boo
2 boo. did I scare you?
2 peekaboo
2 it was me the whole time
@fish.start
1 shh, don't scare the fish
1 the big one is down there
1 I can be patient. watch me
1 any minute now
2 sitting, but as a hobby
2 no talking. fishing
2 I hope it's soup
2 wake me if it moves
@fish.nibble
1 it moved!
1 something nibbled!
1 wait for it
1 was that a fish?
2 hm. no
2 almost
2 it's only looking
2 it's making up its mind
@fish.bite
1 a bite!
1 I've got one!
1 it's huge! pull!
1 got you!
2 a bite!
2 oh! it's heavy
2 dinner!
2 come to me
@sweep.mid
1 dust makes me sneeze
1 so much dust!
1 half done!
1 a tidy house is a happy house
2 where does it all come from?
2 my back
2 dust. my old enemy
2 I clean, therefore I snack
@sweep.end
1 spotless!
1 so clean!
1 you could eat off this floor
1 the dust lost!
2 there. spotless
2 clean. nobody walk here
2 that's it for this month
2 shiny. I'll sit on it
@home.in
1 home sweet home
1 it smells like me in here
1 my own four walls
1 I live here!
2 ah. my own four walls
2 the world can wait
2 it's warm in here
2 nobody can see me in here
@home.move
1 the chair looks better here
1 I'm moving the furniture!
1 oops, that was the lamp
1 just a bit to the left
2 who put the table there
2 ow, my toe
2 that was the shelf
2 nothing broke. I think
@cheer
1 hooray!
1 well done, Claude!
1 we did it!
1 this needs a party!
2 hooray. really
2 good work, Claude
2 good. now we celebrate
2 one small party, then quiet

@@call:pizza1
1:nod hello! one pizza, please
~
1 how big is big?
~
1:gasp that's bigger than my house!
1 I'll take it
~
1 the bottom of the screen. you can't miss me
~
1 I'll wait by the window. bye!
@@call:mom1
1:star mom! hi!
~
1:nod yes, I'm eating
~
1 cocoa and cookies
~
1:laugh no, that's a whole meal
~
1 I climbed a window! all the way up!
~
1 I was careful. mostly
1 love you too! bye!
@@call:moon1
1 hello, is this the moon?
~
1:gasp it is!
1 I'd like to visit you
~
1 three days? that's far
~
1 can I bring a friend?
~
1:nod good. and snacks, of course
1 see you soon, moon!
@@call:sock1
1 hello, lost and found?
1 I've lost a sock
~
1 no, I don't wear socks
~
1:doubt hm. that's true
1 then it isn't mine
~
1:laugh you've been a great help. bye!
@@call:hero1
1 hello, Clawd, hero for hire
~
1 a cat in a tree?
~
1 how tall is the tree?
~
1:gasp oh. that's tall
1 and how angry is the cat?
~
1 can you call back tomorrow?
1 my cape is in the wash
@@call:job1
1 hello! I'm calling about the job
~
1:nod yes, I can carry things
1 small things
~
1 a piano?
~
1 how small is the piano?
~
1:doubt I see. and a chair?
~
1:laugh then I'll start with the chair. bye!
@@call:dentist2
2 hello?
~
2 no, this is not the dentist
~
2:sigh no, I can't look at your tooth
~
2 fine. open wide
~
2:doubt hm. brush more
~
2 you're welcome. bye
@@call:hold2
2 they want me to wait
~
2 there's music
~~
2:nod it's quite good
~
2:gasp oh! hello. yes
2 I forgot what I wanted
~
2 can you put the music back on?
@@call:soup2
2 hello. what's the soup today?
~
2 again?
~
2:no no, I'm not complaining
~
2 two, please. and bread
~
2 more bread than that
~
2:nod thank you. you're a good person
@@call:run2
2 yes?
~
2:sigh no, you didn't wake me
~
2 I was sitting. that's work too
~
2 go running? tomorrow?
~
2:no oh no, tomorrow I'm busy
2 busy sitting
~
2 have fun. bye
@@call:birthday2
2 happy birthday
~
2:doubt it's not today?
~
2 then happy almost birthday
~
2 keep some cake for me
~
2:nod a big piece. bye
@@call:bank2
2 hello, is this the bank?
2 I'd like to put in a cookie
~
2 no, not money. a cookie
~
2 and later I get two back?
~
2:gasp one and a crumb?
~
2 then I keep it in my tummy. bye
";
  // the groups in here: they are short
  public static List<string> ActGroups {
    get {
      List<string> r = new List<string>();
      foreach (string l in ACTS1.Split('\n'))
        if (l.StartsWith("@") && !l.StartsWith("@@")) r.Add(l.Substring(1).Trim());
      return r;
    }
  }
}
