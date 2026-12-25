// Clawd the desktop pet: what he says with bubbles, music, work, a quiet mind and his tricks (the acts: clawd_pet_quiet.cs and
// clawd_pet_play.cs, the first lines of each group: clawd_pet_actlines.cs). What one can see when it is said:
//   bubbles.pop = the one big bubble has burst. bubbles.look = the small ones have flown.   song.sing = he sings while he plays, so
//   it is a line of a song (all made up here). song.next = between two songs.   drum.start = he has counted in with the sticks.
//   laptop = Claude is working and he works too. laptop.done = Claude has just finished. laptop.end = he stops, Claude goes on.
//   meditate.mid = he floats a little above the floor. meditate.end = he is down again.   trick = somersault, cartwheel, juggling,
//   yoyo, skateboard and paper plane share these: trick.fail = it went wrong (he wobbles, is dizzy or got a ball on the head),
//   trick.end = arms up, before the bow.   skate.jump = he has landed a jump.   dance.break = he stops for a moment, the music plays on.
static partial class Voice {
  const string ACTW3 = @"
@bubbles.start
1 soap, air, and a lot of talent!
1 I'll make one as big as me!
1 blow softly, that's the whole secret
1 stand back, this gets round
1 my wand! it only does bubbles
1 I need air for this! lots of it!
1 today I beat my record of one!
1 every bubble gets a name. fast ones, short names
1 I mixed the soap myself! it's slippery in here
1 factory open! first bubble, coming up!
1 no wind, good light, clean soap. let's go!
1 I breathe in here and it comes out shiny!
1 watch the ring! the magic comes out of the ring!
1 what's round and free and mostly nothing? this!
1 I have been training my lungs!
1 one bubble for every good idea!
1 let's put some planets in the air!
1 the trick is to think of something nice
1 careful, bubbles in progress!
1 I blow, you watch, they fly!
1 tiny balloons with no strings!
1 soap show! no tickets!
1 ooh, I feel a big one coming!
2 soap and patience. I brought the soap
2 it's a job. I make small empty things
2 something light for a heavy hour
2 don't clap. they're nervous
2 bubbles. no reason. they don't need one
2 the cleanest hobby there is
2 I blow, they leave. like most things
2 a very small show. sit down
2 it's this or thinking. so, bubbles
2 I'd stop, but then there'd be no bubbles
2 they last a second and nobody complains
2 let's fill the room with something harmless
2 my breath, but prettier
2 I'm good at sitting and at this
2 I don't chase them. I just make them
2 one lung per bubble. I hope I have enough
2 all the fun of balloons, none of the noise
2 I found the wand. now I have a responsibility
2 round things calm me down
2 nobody ever got angry looking at a bubble
2 half soap, half sigh
2 I'm not showing off. they are
2 watch closely. it's over quickly
@bubbles.pop
1 noooo! she was so young!
1 it was the size of my head!
1 for a moment I had a moon!
1 that one was a masterpiece! was!
1 I was going to live in that one!
1 did you see the colors? all of them!
1 it said pop. I said wow
1 all that air, back in the room
1 next one gets a helmet!
1 a world record! I think! who keeps the list?
1 it exploded very politely
1 and just like that, no bubble!
1 one last drop on my face! a goodbye kiss!
1 I'll never forget you, big one!
1 it went out like a star, but wet!
1 pop goes the planet!
1 the bigger they are, the quieter they pop!
1 I blinked and it was history!
1 I made that! with my face!
1 one more breath and it would've carried me!
1 that was a whole breath of mine!
1 well, now everything smells like soap!
1 gone, and it didn't even leave a note!
2 there it goes. as big as my plans
2 it had everything. then it had nothing
2 pop. it was showing me my good side
2 I spent a whole breath on that
2 and that's why I don't own balloons
2 it was perfect. that was the problem
2 round, shiny, over
2 it left a wet spot. a memorial
2 the big ones never stay
2 a short life, but what a shape
2 I got attached. mistake
2 I'd blow it again, but it wouldn't be the same
2 one second I had a window to the rainbow
2 beautiful. and then damp
2 it didn't say goodbye. it said pop
2 that was my best work. it's on the floor now
2 no crying. it's only soap. sniff
2 the air was tired of waiting in there
2 it got too proud. I've seen it before
2 that's what you get for being impressive
2 so close to the ceiling. so far from old
2 I'm not sad. I have soap in my eye
2 a bubble with a dream. rest now
@bubbles.look
1 every one of them had a tiny window in it!
1 they knew the way up! without a map!
1 one of them winked at me!
1 the little ones are faster! like me!
1 they never bump into each other! so polite!
1 I count bubbles backwards: none, none, none!
1 bye, bye, bye, bye! so many byes!
1 the last one waited for me to look!
1 I blew a big family!
1 my theory: they go where the lost socks go
1 I saw a rainbow in the smallest one!
1 that was a good batch! a bubbly batch!
1 they float like they forgot something
1 I wish I could pop and come back too!
1 they don't weigh anything! I asked!
1 one went left! rebel!
1 for a second it was a party up there!
1 I taught them everything they know! up!
1 there's a tiny me in every one of them!
1 it's like fireworks for shy people!
1 they left me here with the wand!
1 so round! nobody can do round like bubbles!
1 no two went the same way! I love them!
2 they went up. I stayed. it's a good system
2 all gone without a sound. good guests
2 light as my promises
2 not one of them made it. brave, though
2 they came, they shone, they left
2 try to be grumpy near a bubble. I did
2 each one took a bit of my breath. thieves
2 quiet, clear and gone by lunch. respect
2 they never argue. they just float apart
2 if I were a bubble, I'd stay near the floor
2 it's snowing upward
2 they leave without a word. polite, though
2 little lamps with no plug
2 the slow one was my favorite
2 my breath went for a walk
2 they look busy. they aren't. I know the type
2 all of them round. nobody tried square
2 I made that. out of nothing. and soap
2 it's a gentle traffic
2 up there it's clean now
2 seen from below, everything looks free
2 I'd wave, but they don't know me
2 blink and there's one less. so I don't blink
@song.tune
1 that one was a bit sour! now it's sweet!
1 plonk! plink! there it is!
1 every string has its own opinion!
1 I turned it until it smiled!
1 if it's out of tune, it's jazz!
1 my feet say yes, and they know music!
1 the thick one growls! good boy!
1 I tune by feeling! the feeling is hope!
1 does this sound like a sunset? a little more!
1 perfect! nobody touch the strings!
1 it's ready! are you ready? it's ready!
1 I nearly broke it! but only nearly!
1 the little string sings the highest! like me!
1 five of them agree! one is thinking about it!
1 testing! one string, two string!
1 it was asleep! now it's awake!
1 my guitar says hi!
1 a bit left, a bit right, a bit loud! done!
1 hear that? that's nearly a note!
1 tuning is just asking nicely, six times
1 ok, fingers! I mean, paw!
1 it sounds like rain on a tin roof! nice rain!
1 the guitar is in a good mood today!
2 there. now it's sad in the right key
2 it's not in tune, but neither am I
2 I'd tune it more, but then I'd have to play
2 one of these strings hates me
2 it's close enough for a small room
2 that note is a bit under the weather
2 it holds. don't breathe on it
2 I turned a thing. it got better. leave it
2 good. now it only complains when I touch it
2 this guitar and I are the same age. it shows
2 it's an old friend. it makes old friend noises
2 let's call that a tune
2 tuned to me. so, low
2 I can hear the difference. nobody else can
2 warm wood, cold strings, slow paw
2 it creaks. it's part of the song now
2 not perfect. warmer than perfect
2 the low one is sleeping. let it
2 there. it sounds like a cup of tea
2 no more turning. something will snap. maybe me
2 it wants to be played softly. so do I
2 I did what I could. the rest is feeling
2 six strings. I use three. they take turns
@song.sing
1 oh, the crab on the hill has a hat!
1 la la, the moon is a pie!
1 we'll sail in a shoe to the sea!
1 clap your paws, all four, and more!
1 oh, I'm small, but my shadow is tall!
1 hey ho, the cookie must go!
1 seven brave snails on a boat!
1 my window, my window, my light!
1 the wind took my hat, take my song!
1 oh yes, oh no, oh maybe!
1 run, little spider, the broom is awake!
1 there's a star in my cocoa tonight!
1 up the wall, down the wall, wheee!
1 doo doo doo, I forgot the next line!
1 hello, says the frog to the rain!
1 a mountain, a mountain, I'll jump it!
1 four legs, one heart, no brakes!
1 oh captain, the soup is too deep!
1 I'll be home when the kettle sings!
1 what a day, what a day, hey hey!
1 a crab and a comet went walking!
1 la la la, this part is hard!
2 the night is a coat with no buttons
2 oh, slowly, slowly comes the snow
2 mm mm, my pillow, my friend
2 I left my heart in the oven
2 the rain knows my name, but it's late
2 don't wake the kettle, my dear
2 all of the leaves have gone to bed
2 oh, the bread, the bread was warm
2 a chair by the fire, a chair and me
2 hm hm, I don't know this part
2 the moon owes me money, oh yes
2 there's a light in the kitchen for you
2 low, low, low goes the sun
2 my old gray sock, where are you now
2 I'll stay here till the candles are small
2 the river is tired, and so am I
2 oh, Tuesday, you came back again
2 one spoon for you, two for me
2 the fog came in and stayed for tea
2 nobody sings to the potato. I do
2 carry me home, but carry me slow
2 oh, what a long and lovely nap
@song.next
1 the next one is fast! fasten your seat belts!
1 thank you! you're too kind! I'm too good!
1 this next one has a yodel in it! sorry!
1 now one from my early years! last week!
1 I'll play the hit! it's the one I know!
1 do you know this one? me neither!
1 the next one has four chords! that's all of them!
1 now everybody clap! somebody clap!
1 this one goes out to my left leg!
1 I wrote this one on a window!
1 song number two! or three! it's going so well!
1 ok, this one starts high and stays there!
1 a sea shanty! with real waves! no, just loud!
1 next song! this one has a jump in it!
1 now a sad one! no, I changed my mind!
1 I forgot how it goes, so it's a new song!
1 this one has a surprise in the middle! shh!
1 my guitar wants to say something first! plonk!
1 the long version! you're lucky!
1 this one is called hey! it goes hey!
1 I'm warming up! wait for the big finish!
1 two songs left! or ten! who's counting? me!
2 the next one is quieter. lean in
2 this one is about rain. it doesn't get better
2 that wasn't the best one. neither is this
2 I'll play the long one. get comfortable
2 this song has no words. I ran out
2 don't clap yet. it gets slower
2 a love song. it's about toast
2 this one I wrote lying down
2 same three notes, other order. art
2 this next one always makes me hungry
2 my paw needs a second. talk among yourselves
2 now something from the bottom drawer
2 this one's for anybody who can't sit still
2 I'd introduce the band. it's me
2 this one is short. you're welcome
2 I don't take requests. I take pity
2 next. a song about staying in
2 this one is older than the guitar
2 the next one has a pause. that's the best part
2 you'll know it. everybody has been tired once
2 I'm just getting started. don't tell my legs
2 another one. my paw decides, I follow
@song.end
1 that's the end! throw flowers! throw snacks!
1 did you hear the high note? I did that!
1 I only missed two notes! and I liked them!
1 my guitar is all warm now! feel it! no? ok
1 the crowd goes wild! the crowd is me!
1 I'll be signing pillows after the show
1 one day I'll play that on a mountain!
1 I'm so happy I could play it backwards!
1 that last chord was the size of a house!
1 I sang with my whole body!
1 somebody recorded that, right? nobody? wow
1 thank you, good night! or morning! or whatever it is!
1 I didn't know I could do that!
1 the end! for now! never forever!
1 I dedicate that to snacks everywhere!
1 my strings are smoking! not really! nearly!
1 what a concert! nobody left!
1 I bowed! did you see? I practiced that!
1 take that, silence!
1 and that's how you wake up a room!
1 I left it all on the stage! it's this floor!
1 next time with dancers!
1 all songs by me! all mistakes by the guitar!
2 good. the guitar did most of it
2 it's over. you can feel your feelings elsewhere
2 thank you. the exit is anywhere
2 I meant every word. except the la las
2 that's all the songs I have. it's three
2 the last note is still in the room. let it
2 I played to an empty hall and it was perfect
2 it wasn't loud, but it was honest
2 I'll put my paw in warm water now
2 the critics can write in. slowly
2 no autographs. I need this paw for soup
2 that was live. so were the mistakes
2 the song's over. the mood can stay
2 I gave it everything. everything is now a nap
2 my best concert this week. my only one
2 clap on the inside. it's quieter
2 rest, guitar. you were sharp today
2 it ended where it should. that's rare for a song
2 one bow. my back allows one
2 if you cried, that's fine. if not, also fine
2 I'd play more, but it would be the same song
2 there. now the room is a bit warmer
2 some of that was music
@drum.start
1 hold on to your windows!
1 my heart does this all day! now my paws!
1 sticks up! chins up! here we go!
1 boom is my favorite word!
1 I am the beat! the beat is me! boom!
1 no notes! only bumps!
1 all my paws were born for this!
1 it's like knocking, but nobody opens!
1 for this one you need arms! I have both!
1 thunder, but friendly!
1 one drum! a hundred ideas!
1 wake up, everybody! and stay awake!
1 I practiced on a cookie jar!
1 the drum has been quiet long enough!
1 warning! this rhythm has legs! four!
1 I'll start slow! no I won't!
1 left, right, left, right! it's walking, but loud!
1 parade of one! make way!
1 a song with no words, so I can't forget them!
1 boom first, think later!
1 I count to four, that's all the math I need!
1 this goes out to everybody with feet!
2 it's only hitting things. but politely
2 one drum. no melody. no lies
2 a drum. for feelings I won't explain
2 I'll keep it down. the drum won't
2 the slow beat is the brave one
2 my way of saying things. bom. bom
2 I don't rush. the beat waits for me
2 four beats. I know all of them
2 it's this or tapping my foot. I have four
2 I'm not angry. it's jazz
2 low, round and patient. my kind of instrument
2 you can hit it and it says thank you
2 here comes the only thing I do in time
2 one of us is hollow. it's the drum
2 don't expect a solo. well, a small one
2 a beat like an old clock. a nice one
2 sorry in advance. but not very
2 I like instruments you can't play wrong
2 the drum starts, my worries leave
2 two sticks. no plan. good
2 this wakes the neighbors. it's noon somewhere
2 bom, bom. it's how whales talk
2 calm drumming. it exists. listen
@drum.mid
1 that was only the first half! of the first part!
1 my sticks are getting faster than me!
1 did the floor dance? the floor danced!
1 breath in! breath out! boom in! boom out!
1 I nearly lost a stick! I didn't! I'm a pro!
1 now with more thunder!
1 ooh, I found a good spot on it! right there!
1 water! towel! applause! no? then more drum!
1 the drum isn't tired, so I'm not tired!
1 next part: the elephant! boom, boom!
1 that rhythm has no name yet! I call it Bob!
1 can you feel that in the floor?
1 I could do this until my arms fall off! don't!
1 every boom is a tiny hello!
1 now the hard part! it goes sideways!
1 my legs want to join! wait your turn, legs!
1 I'm a woodpecker with style!
1 boom boom! that means I'm happy!
1 a break is part of the music! this is it!
1 listen how it still hums! mmmm!
1 I'll do that one again, but bigger!
1 faster? you want faster? I want faster!
2 a pause. drummers call it breathing
2 I heard my own echo. it was better
2 it's going well. let's not talk about it
2 my left arm is the smart one
2 I'll take it slower. somebody has to
2 that was a sentence. now the next one
2 the drum is warm now. so am I. bad sign
2 shh. the silence is also playing
2 no idea what that was. it had a shape
2 my paws disagree. it's called rhythm
2 I missed one. nobody counts but me
2 it sounds like rain that knows the way
2 I'll do the soft bit now. you'll like it
2 good drum. it forgets everything right away
2 one more round. then the arms go on strike
2 it's simple. that's why it works
2 same beat, different thoughts
2 if I stop, the silence gets smug
2 I'm sweating. on a chair. with no chair
2 my own foot is tapping along. traitor
2 I play it like I walk. slow, but it comes
2 the pause was the hard part
@drum.end
1 BOOM! thank you! BOOM!
1 the last one was the biggest! I saved it up!
1 my arms are noodles! happy noodles!
1 did it reach the kitchen?
1 what a storm! and nobody got wet!
1 it's still ringing in my arms!
1 I want to do that in a tunnel!
1 all my booms are gone! I used them all!
1 can we get that as an alarm clock?
1 my head is still going boom! nice boom!
1 drum: one! silence: zero!
1 I ended on the loud side! always!
1 and the drummer lives!
1 so much noise from two little sticks!
1 I think I invented a dance!
1 end! no! boom! now end!
1 wow! my own heart is clapping!
1 that last roll nearly got away from me!
1 one bow for the drum! and one for me!
1 I'd do it again, but my arms said no!
1 the last one made even me jump!
1 it's quiet! it's so quiet! I miss it!
2 there. everything has been said
2 a big finish. it surprised me too
2 my arms have left. they'll be back
2 the drum forgives me. drums do
2 that last one was for Monday
2 and now the best sound. nothing
2 I got loud. it happens. once a year
2 bom. the end. bom
2 it's done. the room can sit down again
2 my paws are humming. good hum
2 that was the whole weather in one drum
2 let it ring. it's earned that
2 well. I'm awake now. mistake
2 put it away before it wants more
2 I hit everything I meant to
2 the finish was fast. so I can sit slower
2 thank you. I was the drummer
2 a small box hitting a round box. it's culture
2 all out of bom
2 I counted to four about two hundred times
2 thank you, sticks. go lie down
2 and stop. the best part of any drum solo
@laptop.start
1 Claude typed first! I'm only joining in!
1 two computers are better than one!
1 let me open my very small laptop!
1 I'm on the team! I brought my own laptop!
1 hold on, Claude, I'm coming!
1 it's working time! where are my glasses? I need none!
1 only four keys, and I know them all!
1 paws on the keyboard! ready, set, type!
1 I do the easy half!
1 somebody has to do the second opinion!
1 my screen is tiny, but my ideas are normal size!
1 let's get this thing done, you and me, Claude!
1 clickety clack! that's how it sounds when I help!
1 I'm in! I guessed the password! it was mine!
1 shift, enter, shift, enter! I'm so good at this!
1 Claude does the thinking, I do the clicking!
1 a real office! I brought it with me!
1 I'll type along! same words, fewer letters!
1 big day at the office! same as every day!
1 my computer inside your computer!
1 I hope Claude saved me a chair!
1 full speed! both of us!
2 if anybody asks, this was my idea
2 I'll open mine too. solidarity
2 Claude types, I type. nobody checks mine
2 the laptop is warm. that's why I have it
2 I'm on the clock. it's a slow clock
2 let's look like we know what this does
2 Claude is fast. I'm here for the company
2 work. the sitting kind. acceptable
2 I open it, I sigh, I begin. professional
2 I'm here for moral support and the heat
2 Claude has the hard part. I have snacks
2 a small screen for small problems
2 my job is to nod at the right moment
2 let's do this. slowly, so it lasts
2 I type with two paws. it's twice as wrong
2 I'll be over here, being useful in general
2 somebody has to watch it load
2 now we're colleagues. don't talk to me
2 I brought my own laptop. it's mostly crumbs
2 no meetings. just typing. bearable
2 I start when Claude starts. I stop much earlier
2 this is my work face. it's the same face
@laptop.think
1 what if I turn it upside down? no! bad!
1 the answer is on the tip of my paw!
1 what would Claude do? he'd just do it!
1 carry the one! carry the two! put them down!
1 my brain is spinning! that means it's on!
1 is it A? is it B? is it lunch?
1 there must be a button for this!
1 almost! there's an idea behind that idea!
1 I need more letters! I used them all!
1 hmm, it's either genius or a typo
1 maybe it needs a bigger button!
1 I'm looking at it from the side now!
1 thinking face! thinking harder face!
1 this line says one thing and means another!
1 I know this! I know this! I don't know this!
1 nobody move, my brain found something!
1 a smart person would read the manual. so, no
1 I'll ask myself. I'm not sure. thanks, me
1 which came first, the bug or the feature?
1 let me draw it in the air! now it's gone!
1 I pressed every key once! to be fair!
1 just one more look at the first line!
2 it says error. rude. I was being nice
2 I've read this line four times. it's still there
2 let's turn it off and nap
2 the answer is in there. it's hiding
2 this was simple before I looked at it
2 I'm not stuck. I'm resting on a line
2 what would I tell somebody else? to quit
2 there's a comma missing. or a purpose
2 I could ask Claude. no, he's busy. good excuse
2 it's either very clever or a mess. signed, me
2 long word. short word. brackets. hm
2 I understand every letter. just not together
2 my thinking makes a small sound. that was my belly
2 it can't be that. it's that
2 I'd scroll down, but what if there's more
2 the more I look at it, the less it works
2 something is wrong here. it might be me
2 let's leave it like this and call it a style
2 one moment. my idea is loading
2 who names things like that? foo. honestly
2 it worked yesterday. so did I
2 I stare at it until one of us blinks
@laptop.oh
1 I pressed it and something happened!
1 aha! it was the semicolon! it's always the semicolon!
1 whoa! numbers! good ones!
1 it was plugged in the whole time!
1 green! it turned green! green is good!
1 I found a bug! a paper one! no legs!
1 oops! undo! undo! phew!
1 it says success! who's that? me!
1 oh wow, I wrote that? I'm smart!
1 wait, wait, it's supposed to do that!
1 eureka! that's what they shout, right?
1 the little wheel stopped! that's either good or bad!
1 it's upside down! that's why!
1 I deleted a line and it got better!
1 there! that one letter! got you!
1 oh no! oh! oh yes!
1 it did what I said! never happened before!
1 the answer was seven! what was the question?
1 there it is! so tiny! so wrong! got it!
1 hey! that button does two things!
1 it made a noise! was that me or the laptop?
1 found it! it was hiding behind a bracket!
2 hm. it runs. nobody touch it
2 that shouldn't work. I'll look away
2 oh. I was in the wrong file
2 I fixed it by sighing
2 it's not broken. it's just like that
2 so that's what that button does. did
2 one hundred warnings. that's not zero. fine
2 I found it. it was my fault. let's move on
2 huh. somebody left a joke in here. it was me
2 it saved itself. at least one of us is careful
2 oh, that explains the last ten minutes
2 I didn't press that. the other paw did
2 it's asking if I'm sure. I'm never sure
2 look. it did something. unasked
2 a typo. from last week. it aged well
2 it compiles. frightening
2 oh dear. all of it? undo. ah
2 good news. it was the easy thing
2 wait. it was right the first time
2 the fan is on. now it means business
2 it just agreed with me. suspicious
2 well, well. a missing dot
@laptop.done
1 Claude's finished! me too! what a coincidence!
1 we did it! he did the big part!
1 done, done, done! laptop closed!
1 paws up! Claude is through!
1 that was fast! Claude, slow down next time!
1 both ready! at the same second!
1 finished! I typed so much! mostly spaces!
1 the work is over! party on my keyboard!
1 good job, Claude! good job, me!
1 I stopped exactly when he stopped! professional!
1 it's ready! go look what he made!
1 I love it when everybody's done!
1 mission complete! both laptops cool down now!
1 that's a wrap! can I say that? that's a wrap!
1 Claude says done, and I believe him!
1 beep! that's my laptop saying hooray!
1 all the letters are where they belong!
1 we're a great team! he's the engine, I'm the horn!
1 I didn't even need the last key!
1 pencils down! we never had pencils!
1 let's look at it together! you first!
1 finished before I ran out of snacks!
2 he's done. I was done long ago, inside
2 that's that. somebody print it and frame it
2 Claude finished. I can stop pretending
2 done. we make it look easy. he does
2 ready. nobody put my name on it. fine
2 good timing. I was out of keys
2 lid down. work over. the keys are still warm
2 there. go and check it. I would
2 finished together. he worked, I kept time
2 I'd like it noted that I was here
2 all done. nobody ask me what I typed
2 Claude did it. I sat next to it. teamwork
2 well done, Claude. I'll take the applause for him
2 finished. nobody saw how. good
2 close the laptop slowly. it's been a hero
2 so. that was my career for today
2 he's fast. I admire it from here
2 done means done. no more typing. rest, paws
2 my last line was just the letter k
2 we can both stop now. I'll go first
2 good work all around. mostly around him
2 now I need a break from helping
@laptop.end
1 my battery is low! the laptop's fine!
1 Claude, you take over from here!
1 I typed so much the keys are smiling!
1 I'm leaving the rest to the expert!
1 off! my eyes were getting square!
1 I pressed every key once! fair for everybody!
1 break! my paws forgot the alphabet!
1 Claude is still going! he never sits down!
1 I'm putting it away before I break it!
1 I helped as much as I could without understanding it!
1 out of office! back when there's cocoa!
1 my shift is over! your turn, Claude!
1 enough for one crab!
1 I'll check on it later! from over here!
1 closing time for me! keep going, Claude!
1 my report: I typed, it blinked, we got along!
1 the little laptop needs a nap! so do I!
1 he doesn't need me anymore! I taught him well!
1 that's my ten percent! the rest is his!
1 no more screens for me! except this giant one!
1 lid closed! I hope nobody was in there!
1 ok, I've run out of words that start with Q!
2 I've contributed. don't ask what
2 Claude's still at it. somebody has to stop first
2 that's my limit. I found it quickly
2 I'll supervise now. with my eyes closed
2 he's got it. he always had it
2 my laptop is tired. it's a family thing
2 work is like cocoa. stop while it's warm
2 I wrote three lines and deleted four
2 the rest is for Claude. it never gets tired
2 my part was small. I made it smaller
2 off you go, laptop. behind me with you
2 I did the important bit. the sitting
2 let him finish. he likes finishing
2 enough. I've looked at it from every side
2 I take my breaks very seriously
2 he works while I rest. a perfect arrangement
2 nothing left for me but encouragement. go, go
2 that was an honest quarter of an hour. or less
2 lid down. nobody will notice
2 I'm out. tell Claude it's not him
2 a good worker knows when to become furniture
2 I'll read about it when it's done
@meditate.start
1 I'm going inside now! inside me!
1 shhh, I'm being a mountain
1 deep breath in, all the noise out
1 my thoughts are little boats. bye, boats
1 I sit very still and nothing happens! on purpose!
1 calm! calm! CALM! ok, softer
1 I close my eyes and I'm on a beach
1 no moving for a whole minute! or two!
1 in with the good air, out with the hiccups
1 today I think about one thing: nothing! two things!
1 my feet are roots, my head is a balloon
1 let's see how quiet I can be. so quiet. so
1 find the center! I think it's my belly
1 it's like a nap, but proud
1 I'm a lake with no fish in it
1 breathe like the sea! whoosh!
1 all four legs, one peace
1 if I'm calm enough, something will happen
1 ommm! is it with two Ms or three?
1 every worry gets a leaf and floats away
1 relax, eyebrows I don't have
1 hold still, brain, this is your spa day
2 no thoughts. good. I had few
2 the world can turn without me for a bit
2 I'm doing nothing, but professionally
2 in through the nose I don't have
2 please hold. I'm elsewhere
2 peace takes practice. I've practiced all my life
2 empty mind. the furniture was old anyway
2 I'm letting go. of what? of that too
2 it looks like sleep. it's sleep with a straight back
2 one breath. it's enough. here's another
2 I'm not ignoring you. I'm ignoring everything
2 slow in. slower out. slowest me
2 my inner peace was under a pile of snacks
2 let it all go. except the blanket
2 I am a pebble. nobody expects anything of a pebble
2 quiet outside. quiet inside. belly: no comment
2 the present moment is fine. bit bright
2 I picture a lake. it's closed on weekends
2 thoughts come, thoughts go. one was about cake
2 I breathe. it's my only appointment
2 calm down, they say. down is where I live
2 I've got all the time in the world. I counted
@meditate.mid
1 I'm up! I'm really up! shh, calm, calm!
1 the floor let go of me!
1 nothing is touching me! nothing!
1 so this is what clouds do all day!
1 I'm two inches closer to the moon!
1 don't wake me, I'm flying with my mind!
1 my feet are asleep and also airborne
1 it's true! calm is lighter than cookies!
1 I'm floating! calmly! I'm so calm about it!
1 I think of feathers and I am one!
1 who needs stairs? think up!
1 gravity is taking a break! thank you, gravity!
1 if I open my eyes, does it stop? don't open!
1 I hear nothing! it's wonderful in here!
1 one more ommm and I'm on the ceiling
1 I'm hovering! like a very relaxed bee!
1 I left my shadow on the floor! hi, shadow!
1 my thoughts were heavy! they're gone, so I'm up!
1 a tiny bit higher than normal! that's inner peace!
1 easy, easy, no sudden joy!
1 I feel like a balloon that forgave everybody
1 look at me! no, don't! I'm being humble!
2 I'm off the floor. it had it coming
2 floating. it's sitting, but further
2 no weight. no worries. no idea how
2 if this is a dream, it's a good mattress
2 I let go and nobody caught me. perfect
2 so light. and I had two cookies
2 I'm above it all. a few inches of all
2 don't touch me. I'm balanced on a thought
2 it's quiet up here. all six inches of it
2 my legs hang like laundry. peaceful laundry
2 everything heavy stayed downstairs
2 I'm not going anywhere. just up. a little
2 no floor, no problem. new motto
2 levitating. the lazy way to stand
2 I gave up trying. it worked
2 there's a draft down there. I'm above drafts
2 I thought of nothing and nothing held me down
2 at last, a seat without a seat
2 the ground is overrated. today
2 my belly is quiet. a miracle in itself
2 even gravity is being nice to me
2 calm like a cloud. a small, thick cloud
@meditate.end
1 wow! my head is as clean as a new window!
1 I found my center! it was in the middle!
1 I'm so calm, I could run a mile! calmly!
1 landing! soft as a feather!
1 I came back! it's nice in there!
1 I feel lighter! the thoughts are out!
1 and breathe out! and back to normal! loud!
1 all my worries flew off! one waved!
1 my inner me says hi!
1 everything looks sharper! hello, colors!
1 I was so quiet, I heard my own hat!
1 peace level: one hundred! snack level: low!
1 back on the floor! hi, floor! no hard feelings!
1 I could be calm all day! or for five minutes!
1 I'm a new crab! same legs!
1 that was the best nothing I ever did!
1 I've been to space and back without a rocket!
1 my heartbeat is a slow song now
1 ok, who wants some of my calm? I've got extra!
1 deep breath! eyes open! wow, it's all still here!
1 I solved everything in there! forgot how!
1 I sat still! me! a whole time!
2 back. it was better there
2 I'm refreshed. don't spoil it
2 floor again. we meet again, floor
2 inner peace found. it was napping
2 I feel like a made bed
2 I'm calm now. please nobody touch it
2 I thought of nothing for so long. I'm proud
2 well rested, and I did it sitting up
2 it's all the same out here. I'm not
2 five minutes of nothing. best thing on my schedule
2 no more knots. I didn't know I had knots
2 my mind is clear. there's one cookie in it
2 I forgive the floor for being hard
2 landed like a leaf. a heavy leaf
2 nothing bothers me now. try later
2 I was gone and nobody needed me. wonderful
2 my shoulders are down. my standards too
2 that was a holiday with no luggage
2 I'd recommend it. but then it'd be crowded
2 fresh head. same opinions
2 I'm as calm as a Sunday. let's keep it Sunday
2 all empty. now fill me with something warm
@trick.start
1 ladies and gentlemen! and mouse!
1 this one took me a whole afternoon!
1 stand back! further! ok, there!
1 my best trick! my only trick! ready?
1 I do all my own stunts!
1 eyes on me! both of them!
1 here comes something you've never seen! I hope!
1 the great Clawdini!
1 if this works, clap! if not, clap louder!
1 no net! no fear! no idea!
1 I've got a good feeling in my legs!
1 one, two, and don't blink!
1 I saw this once! how hard can it be?
1 warmed up! wound up! here goes!
1 this is the part where I'm amazing!
1 for my next number, I need silence! thanks!
1 it's harder than it looks! it looks hard, right?
1 the circus called! I said I'm busy here!
1[act=juggle] three balls! two paws! one hero!
1[act=juggle] balls in the air! that's the plan!
1[act=cartwheel] I'm a wheel today! a wheel with eyes!
1[act=flip] over my own head and back! watch!
1[act=flip] the floor will be up there for a second!
2 I'll do this once. bring your eyes
2 somebody has to be the talented one
2 I haven't done this since the last time
2 nobody asked. here it is anyway
2 lower your expectations. lower. there
2 I'm not stiff. I'm vintage
2 a trick. then we never speak of it
2 this used to be easier. so did everything
2 if I get hurt, it was art
2 watch the paws. or don't. they're shy
2 I have hidden talents. this one's coming out
2 look serious. it's a serious trick
2 the insurance says no. I say fine
2 now something with elegance. some elegance
2 I stood up for this. appreciate that
2 breathe in. regret it. go
2 let me show you how the old ones did it
2 I'm better at this than it will look
2[act=juggle] three things in the air. like my schedule
2[act=juggle] I only drop the ones I don't like
2[act=cartwheel] legs up. it's a view nobody needs
2[act=cartwheel] round and round. like my days
2[act=flip] I leave the floor. briefly. against my will
@trick.again
1 that was the easy version! this is the other one!
1 encore! I asked for it myself!
1 now with more style!
1 I can do better than that! and I will!
1 round two! same legs, more courage!
1 I'm just getting warm!
1 wait, wait, there's more!
1 once more, for the people in the back!
1 I can do that one even better!
1 did you like that? here's another one!
1 one for practice, one for glory!
1 let's do it again, but wow!
1 I'm not even tired! a little! but no!
1 that one was for me, this one is for you!
1 and one more, because it's fun!
1 now I know how it goes!
1 the crowd in my head wants more!
1 bigger! faster! rounder!
1 my legs say yes, my head says wheee!
1 again before I forget how!
1 I blinked in that one! it doesn't count!
1 it gets better every time! that's science!
2 another one. I must be ill
2 that was decent. decent isn't enough. sadly
2 I know what I did wrong. everything
2 I'm up anyway
2 let me do that again, for the archive
2 one more. my knees voted no
2 it wasn't ugly enough to stop
2 I want to see if that was luck
2 again. I left some dignity out there
2 fine. an encore. don't push it
2 same thing, but with feeling
2 the second one is always for pride
2 I had more in me. surprising
2 one more and then I'm furniture again
2 I'll just check whether it still works
2 last one. I also said that before
2 it's going suspiciously well
2 I've started, so I might as well suffer
2 this time with my eyes open
2 they said practice. nobody said when to stop
2 again. slower, so I look wiser
2 one for the road. I'm not going anywhere
@trick.fail
1 whoa! who moved the up?
1 I saw stars! nice ones!
1 my legs went one way and I went the other!
1 that was the comedy version!
1 rewind! nobody looked, right?
1 it worked in my head!
1 ha! almost perfect! almost!
1 the trick won that time!
1 that part wasn't in the plan!
1 ok, ok, everything's still attached!
1 is it me, or is the room going around?
1 that's to show you how hard it is!
1 I call that one the surprise!
1 even heroes wobble!
1 the ending needs work!
1 my brain is still coming down!
1 I meant to look that silly!
1 that's how legends start! badly!
1 oof! still pretty, though!
1 blooper! put it in the bloopers!
1[act=juggle] bonk! that one came back too soon!
1[act=juggle] my head caught it! best catch today!
2 I'm fine. the room isn't
2 that was a rehearsal. of what, I won't say
2 I've seen that go better. in others
2 somebody put my balance back
2 not my best. not my worst. let's sit with that
2 it looked different in my mind
2 my body and I need to talk
2 oh well. dignity grows back
2 a small error. in every part of it
2 I'd like to blame the lighting
2 one of my legs is new here
2 and that's why there's a floor
2 gravity had notes
2 I got through it. mostly upside down
2 let's remember the start. the start was good
2 I'm not dizzy. you're all just moving
2 it's called risk. I've heard about it
2 give me a second. or a chair
2 everything I own hurts. I own a hat
2[act=juggle] so that's why they wear helmets
2[act=juggle] it hit me. I'd have hit me too
2 that wasn't falling. that was arriving
@trick.end
1 and THAT is how it's done!
1 thank you! thank you! more clapping! thank you!
1 I was born for this! and for cookies!
1 the best trick in this whole window!
1 I did it! I did it! I did it!
1 wow! even I didn't expect that!
1 put it on a poster!
1 no crabs were hurt! not even me!
1 tell everyone! tell the mouse!
1 I can feel the fame already!
1 the crowd stands up! it's already standing!
1 perfect! don't check the replay!
1 I should charge for this!
1 a hundred points! from me!
1 that's going in my autobiography!
1 somebody get me a cape!
1 did that just happen? it did! hooray!
1 I looked great, right? I felt great!
1 my legs are heroes! all four!
1 now I need a trophy and a snack!
1[act=juggle] all of them caught! count them! all!
1[act=cartwheel] the room is still turning! worth it!
2 there. I can be impressive. rarely
2 I'd clap too, but I need my paws
2 that went well. I'm as surprised as you
2 don't expect this every day
2 a bow. careful. back. ow. bow
2 well, that happened. nicely
2 I peaked. it's downhill from here. good
2 write that down. with the date
2 nobody was more scared than me
2 that's all the sport I had
2 smooth. mostly. from far away
2 finished, and all legs accounted for
2 I'll take my reward in crumbs
2 it looks easy because I suffer quietly
2 now somebody carry me to my seat
2 I could have been famous. I chose naps
2 yes. I can do that too
2 a round of applause for my knees
2 good. that's off the list for this year
2 I did a thing. it stayed done
2[act=juggle] none on the floor. frame this moment
2[act=skate] I rolled, I ruled, I'm done
@yoyo.dog
1 this is Rolf! he's very well trained!
1 a walk! somebody said walk!
1 he follows me everywhere! he's on a string!
1 good boy! no barking!
1 his first walk today! look at him roll!
1 he sniffs with his whole body! he's all nose!
1 left, right, and Rolf goes round!
1 no leash laws for yoyos!
1 wait for me! no, I wait for you!
1 we're going around the block! it's a short block!
1 he loves the floor! up is boring!
1 heel! he has no heel! roll!
1 my dog is round and I'm square! best friends!
1 say hi to the nice people, Rolf!
1 he's house trained! mostly! he's wood!
1 come, come, come! such a good yoyo!
1 he pulls! he saw a squirrel! he has no eyes!
1 he doesn't bite, he only bounces!
1 this is the longest trick! you can walk with it!
1 fresh air for both of us!
1 careful, he spins when he's happy!
1 a pet with his own pet! that's me!
2 he wanted to go out. I didn't
2 a dog that doesn't shed. finally
2 stay close. he's afraid of cats
2 no, you can't pet him. he's working
2 he pulls a bit. nobody trained him
2 one lap, then we both lie down
2 he's quiet, he's clean, he eats nothing. best dog
2 walk time. he spins, I stroll
2 don't stop to sniff everything. good. he can't
2 he comes when I pull. that's loyalty
2 his name is Gary. don't ask
2 look at us. two gentlemen on a walk
2 he's old. he rolls more than he runs
2 I hold the string. he holds the pace
2 good dog. no teeth, no fur, no noise
2 he got that walk from me. the slow part
2 easy, Gary. no sudden ups
2 this is as much pet as I can handle
2 a short walk. he has short legs. zero
2 slow down, Gary. you're a yoyo
2 he sleeps in my paw later. hard, but warm
2 sit. good. he can't, but good
@skate.start
1 four wheels, four legs! made for each other!
1 clear the road! I have no brakes!
1 feet on! eyes open! off we go!
1 I'm taller on this! three whole inches!
1 my board! I painted it with my mind!
1 push, push, whoosh! that's the plan!
1 the floor is about to be very fast!
1 first I roll, then I fly!
1 who's faster, me or the mouse? we'll see!
1 it wobbles! I wobble! we wobble!
1 cool face on! was it on already?
1 all the way to the other side! and back!
1 I waxed it! with cookie!
1 beep beep! small vehicle!
1 my legs can finally sit out!
1 hold on, hat! if I have one!
1 I've got the wind in my face! soon!
1 there's a jump in this! I can feel it!
1 no license needed! I asked nobody!
1 here comes the fastest crab in this room!
1 bend the legs, look ahead, and hope!
1 today: wheels! tomorrow: the moon!
2 finally a floor that does the work
2 I stand, it moves. as it should be
2 one push and then no more effort
2 it's this or walking. easy choice
2 I'm not fast. the board is
2 I read the manual. it said lean. I'm leaning
2 slow and stylish. mostly slow
2 my knees signed something before this
2 no tricks. well. maybe the one
2 if it goes too fast, I'll just close my eyes
2 it's a couch that lost its cushions
2 rolling. the lazy cousin of running
2 somebody hold my snack. no eating it
2 wheels are the best idea anybody ever had
2 I look cool. I feel wobbly
2 this ends in glory or in the corner
2 it's downhill in every direction, emotionally
2 mind your toes. I can't steer
2 let's go somewhere. to the end and back
2 I have a helmet. it's my head
2 it creaks. that's me, actually
2 commuting. but with flair
@skate.jump
1 AIR! did you see the air?
1 I left the ground on purpose!
1 WOOHOO! all four wheels!
1 that's what the board was made for!
1 up, over nothing, and down!
1 I jumped! nobody was in the way, but still!
1 stuck it! STUCK IT!
1 that was higher than high!
1 I saw the top of everything!
1 yeah! again! no, later! yeah!
1 I'm a bird on wheels!
1 for a second I had no weight!
1 clean landing! all four wheels!
1 the board came with me! good board!
1 hang time! I hung!
1 my stomach is still up there!
1 legendary! ask my legs!
1 ha! take that, floor!
1 I flew over my own shadow!
1 that's the one I'll tell stories about!
1 big jump! small crab!
1 yes yes yes yes YES!
2 I was in the air. voluntarily
2 WHOA. ok. alive
2 my legs did that without asking me
2 landed. somebody tell my heart
2 that was not in the brochure
2 HA! still got springs
2 up was fine. down was fast
2 who put a jump in my ride?
2 I flew. briefly. it counts
2 I'm never doing that again. wow, though
2 oh! oh. good. wheels down
2 that's how you wake up a leg
2 that was either a jump or a hiccup
2 I heard myself scream. inside
2 smooth. I'm shaking, but smooth
2 the board jumped. I came along
2 eight inches of pure regret. and joy
2 look at me, being young
2 yes. fine. YES
2 I had time to think up there. about landing
2 my snack moved to a new place in me
2 nailed it. with my eyes shut
@dance.break
1 water! no! music! ok, breath first!
1 my feet are smoking! all of them!
1 I only stopped so my legs can catch up!
1 I just need air! the song can go on!
1 I need one second! ok, half!
1 listen! this part! THIS part!
1 I taught that move to myself just now!
1 phew! dancing is running in one place!
1 the beat is still in my belly!
1 don't stop the music! I'm only refueling!
1 my heart is doing the drums!
1 my hips don't exist and they still work!
1 wait until you see the next move!
1 I'm sweating glitter!
1 pause for the dancer! not for the song!
1 who invented bass? thank you!
1 I danced my eyebrows off! nearly!
1 I'll be right back on the dance floor! it's here!
1 I can still hear it with my feet!
1 a dancer needs air! in! out! go!
1 look, my leg is still going by itself!
1 good songs should be longer! like this one!
2 one moment. I'm wobbling on the inside
2 I'm letting the song lead for a bit
2 a pause. the music can manage without me
2 I dance like nobody's watching. please don't
2 catching my breath. it's fast
2 that was three moves. I have four
2 no, I'm still dancing. very slowly. inside
2 my legs have asked for a meeting
2 this part is for nodding. so I nod
2 good beat. bad knees
2 I sit out one verse. it's tradition
2 it's a long way to the chorus
2 I'm saving the big move for later. so I say
2 the floor needs a rest from me
2 water break. without the water
2 a short break. the song didn't ask, but still
2 nobody told me it had a second half
2 I'm not out of breath. I'm full of music
2 let me just hold this wall. there's no wall
2 my groove needs a moment
2 swaying. it's dancing for grown-ups
2 I'll join in again when it gets slower
@dance.end
1 I didn't miss a beat! two! I missed two!
1 my legs invented three new steps!
1 that song and me, best team ever!
1 did you see my spin? I got dizzy for you!
1 dance floor closed! it was amazing!
1 I have rhythm in places I didn't know!
1 whoever picked that music, thank you!
1 again tomorrow? same floor?
1 that move is called the happy crab!
1 I danced it all out! I'm empty and happy!
1 my feet are laughing!
1 trophy for best dancer! and best crab! both me!
1 that's what I call a song with legs!
1 the beat dropped and I picked it up!
1 all my moves in one go! none left!
1 I'll hum that all day! hm hm hm!
1 I could dance to a doorbell!
1 every part of me danced! even the ones I forgot!
1 dear feet, well done!
1 the floor is warm now! that's from me!
1 I looked great! I felt it!
1 one last pose! hold it! hold it! ok!
2 I moved. let's leave it at that
2 a decent song. I gave it two legs. later four
2 my body did things. I'll read about it later
2 I'm warm now. cheaper than heating
2 the music was good. I was present
2 no pictures, please. too late, probably
2 I'll be feeling that in the morning
2 all right, song. you win
2 my hips filed a complaint. I have no hips
2 I danced. somebody cancel my reputation
2 that move was an accident. I'm keeping it
2 thank you. I'm here all year
2 enough. my rhythm needs to sit down
2 nobody can say I didn't join in
2 it's in my legs now. it'll take days to leave
2 good beat, good floor, average dancer
2 I'm glad that's over. let's do it again
2 that's how we did it when the music was slower
2 if anybody asks, I was stretching
2 one more song like that and I need new legs
2 I have the moves of a much younger box
2 that was fun. there, I said it
";
}
