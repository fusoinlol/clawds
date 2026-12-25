// Clawd the desktop pet: what the two of them say in the snowball fight, the race, leapfrog and tug of war (the acts:
// clawd_pet_duo2.cs, the first lines of each group: clawd_pet_duolines.cs). How a line is written: top of clawd_pet_talk.cs.
// What one can see when it is said:
//   snow = only in winter, first to five hits. snow.rest = both rub their paws warm. snow.hit = he was hit. snow.ha = the one who
//   threw it. snow.miss = he ducked or jumped, it flew past. snow.win = {n} is how often the winner hit; a hug comes next.
//   race = best of three. race.early = one starts before the GO, the other one calls him back. race.win = first over the line.
//   race.again = he lost the first run. race.even = one run each. race.all = he won the whole thing, confetti. race.lose = the other.
//   frog.start = one makes himself small, the other one says this and jumps. frog.turn = no more screen, both turn round.
//   frog.mid = a break after five jumps. frog.end = {n} jumps in all.   tug = best of three with a real rope. tug.pull = both pull,
//   red in the face. tug.win = the other one has just landed on the floor. tug.again = the one who fell. tug.lose = he lost, a hug next.
static partial class Voice {
  const string DUOW2 = @"
@snow.start
1 look out! I'm loaded!
1 snow in my paws, mischief in my heart!
1 you and me! snow! now!
1 last one dry is the winner!
1 duck, Squinty!
1 I've made nine snowballs in my mind!
1 this is the big one! the snow battle!
1 no mercy! ok, a little mercy!
1 I never miss! almost never!
1 get ready to be a snowman!
1 hands up! I have snow!
1 we need a winner! it's going to be me!
1 put your hat on! this gets cold!
1 I challenge you! with snow!
1 three, two, one, splat!
1 you have five seconds to run!
1 may the best thrower win!
1 I brought my throwing arm!
1 watch out for my curveball!
1 look up! no, look at me! no, duck!
1 loser makes the cocoa!
1 it's going to snow! on you! in a second!
2 I've been nice all day. that ends now
2 a small snow war. nothing personal
2 you've got a big face. easy target
2 somebody left snow here. a pity for you
2 I don't run. I aim
2 five hits and we go in. deal
2 you look too warm
2 en garde. with snow
2 stand still. this is science
2 let's settle this like adults. with snow
2 I'll say sorry afterwards
2 soon your face will be as cold as my paws
2 I learned this from a snowman
2 you throw, I throw, somebody gets wet
2 round one. I don't plan a round two
2 the snow told me to do it
2 get your scarf. this is serious
2 you have the height. I have the anger
2 be brave. it's only frozen water
2 I'm slow, but my snow is fast
2 we could also talk about it. no? snow, then
2 I made this one with love. catch
@snow.rest
1 pause! my paws are ice cubes!
1 white flag! for ten seconds!
1 hold it! there's snow in my eye!
1 time out! I need to blow on my paws!
1 wait! who's winning? is it me?
1 freeze! haha! freeze!
1 stop! my arm needs a nap!
1 a break, please! I'm half snowman!
1 brr, brr, brr! one moment!
1 peace! until my paws work again!
1 halftime! where's the cocoa?
1 hold your snow! breathe!
1 I can't tell which paw is mine!
1 wait, wait! warm up first!
1 everybody stop! it's paw time!
1 quick break! no throwing! promise?
1 rub, rub, rub! that's better!
1 stop! I'm laughing too much!
1 we're both frozen! let's thaw!
1 truce! shake on it! no, too cold!
1 my snowballs are getting smaller! so are my arms!
1 one minute! then I'll be terrible again!
2 wait. I'm freezing in a bad way
2 no more snow. for thirty seconds
2 my paws have left the chat
2 time out. I'm turning blue
2 hold on. I need to find my paws
2 peace. I said peace. put it down
2 a pause. even wars have lunch
2 stop throwing. start shivering
2 I surrender for one minute only
2 my arms have gone to sleep. jealous
2 let's stand here and complain
2 one moment. I'm defrosting
2 rubbing paws. very dramatic
2 nobody warned me that snow is cold
2 enough. who's got gloves
2 I can hear my teeth
2 break time. no sneaky ones
2 warm thoughts. soup. toast. soup
2 this is the part I like. the stopping
2 my paws squeak now
2 intermission. snacks would be nice
2 I'll be mean again in a second
@snow.hit
1 ouch! that's cold!
1 pfff! snow in my mouth!
1 ok, that was a good one!
1 you got me! this time!
1 I'll get you back for that!
1 ack! right between the eyes!
1 brrr! down my neck!
1 I didn't see that coming!
1 who threw that? oh, you!
1 great! now I'm half white!
1 my turn! my turn!
1 that one had ice in it!
1 lucky shot!
1 argh! I was about to throw!
1 hey, I wasn't ready!
1 it's melting on my face!
1 that was a sneaky one!
1 direct hit! call the captain!
1 so cold! so fast! so rude!
1 I felt that in my ideas!
1 wait! snow tastes great!
1 splat! that's me! I'm the splat!
2 ow. that's my good side
2 wonderful. now I'm wet
2 right in the grumpy part
2 you'll get that one back
2 I didn't need that eye
2 I was going to dodge. tomorrow
2 snow. in my face. how original
2 that was uncalled for
2 refreshing. I hate it
2 my face just went numb. thanks
2 noted. you're on my list
2 you aim well for somebody so loud
2 great. I'm a dessert now
2 I tasted winter. needs sugar
2 that one had my name on it
2 I closed my eyes. it still found me
2 brr. I felt that in my soup
2 you threw that with joy. shame
2 I'm not angry. I'm cold and angry
2 is it still on my face. don't tell me
2 cold. wet. rude. in that order
2 fine. that was funny. once
@snow.ha
1 yes! right on target!
1 splat! beautiful!
1 how's the snow today? cold?
1 I never doubted my arm!
1 express delivery!
1 you should see your face! it's all snow!
1 hit! that's my favorite sound!
1 oh yes! one for the books!
1 two eyes, one snowball, wow!
1 you look great in white!
1 bullseye! in the middle of the Squinty!
1 did you see that curve?
1 did it go down your neck? did it?
1 somebody call a snowplow!
1 boop! from far away!
1 that's what practice looks like!
1 knock knock! snow here!
1 you've got something on your face!
1 my arm is magic!
1 point for me! or two!
1 I threw it and it listened!
1 one Squinty, lightly frosted!
2 got you. didn't even blink
2 oh no. did that hit you. oh no
2 that's for talking during my nap
2 cold? good
2 you stood there so nicely
2 I aimed at your ego. close enough
2 nobody expects the quiet one
2 one throw. no effort
2 that looked better than I planned
2 and people say I'm lazy
2 clean hit. I'll say I aimed
2 I've been waiting all winter for that
2 a gift. from me. to your face
2 right where I wanted it
2 heh. you're all white
2 I'd say sorry, but look at you
2 the tall ones are easy
2 don't wipe it off. it suits you
2 thank you for not moving
2 my aim is better than my mood
2 enjoy your free ice cream
2 bullseye. I'll be modest later
@snow.miss
1 haha! nothing!
1 you missed a whole Clawd!
1 I'm too quick! try glue!
1 nice throw! to nobody!
1 whoosh! there it goes!
1 I saw that one coming from space!
1 almost! not really!
1 my dodge was better than your throw!
1 the snow went that way! I'm here!
1 duck! and up! ta-da!
1 you hit the air! poor air!
1 too high! too low! too bad!
1 can't catch a Clawd like me!
1 look! still dry!
1 is that all you've got?
1 wiggle left, wiggle right, safe!
1 swing and a miss!
1 I'm like the wind! the wind with eyes!
1 and I danced out of the way!
1 keep trying! I like the breeze!
1 one point for my legs!
1 I moved before you even thought it!
2 you hit the view. nice
2 I stepped aside. like a gentleman
2 I'm small. it's an advantage
2 close. for somebody else
2 did you mean the wall
2 I ducked. that's all the sport I do
2 thanks. I needed a breeze
2 the snowball left without me
2 my laziness saved me. I leaned
2 you blinked. I saw it
2 wrong address
2 your aim needs a map
2 was that a warning? I'm warned
2 it went around me. out of respect
2 I've been missed by better
2 and down. and up. phew
2 a pity. such a nice snowball
2 my reflexes woke up. back to bed, reflexes
2 nice try. do it slower
2 not today, snow
2 it flew. I didn't. smart
2 still dry. still grumpy
@snow.win
1 {n} hits! did you count? I did!
1 winner! cocoa for everybody!
1 the trophy is a snowball! it's melting!
1 I won! and I can't feel my arms!
1 {n} times! right on the Clawd!
1 crown me! with snow!
1 undefeated! since five minutes ago!
1 what a battle! what a me!
1 that's it! the war is over! I won!
1 {n} splats! I'm an artist!
1 victory dance! brrr! victory dance!
1 you fought well! I fought better!
1 all hail the snow captain!
1 yes! my throwing arm is a hero!
1 I'll tell everyone! {n} hits!
1 best snowball fight in history!
1 I win! let me hug the loser!
1 nobody beats me in the cold!
1 game over! warm up time!
1 look at me! the winter champion!
1 champion! sorry about your face!
1 {n} hits! that's a snowman's worth!
2 {n} hits. no hard feelings. some cold ones
2 over. I'm the boss of winter
2 I win. please applaud quietly
2 {n}. and I was tired the whole time
2 that's game. come here, you're shaking
2 victory. it tastes like cold water
2 winner. now carry me inside
2 I didn't want to win. I just did
2 {n} times. I'm sorry for about two
2 done. put the snow away
2 the quiet one wins. always
2 I won. my paws lost
2 you can have the rematch. in summer
2 {n} hits. science
2 the better Clawd won. it was close
2 hail me. briefly
2 my arms are up. that means I won
2 I win. you get the first hug
2 snow fight over. nap next
2 well fought. badly dodged
2 I won. don't look so cold about it
2 {n} snowballs well spent
@race.ask
1 last one there is a turtle!
1 you look slow today! prove me wrong!
1 I need to run! come run with me!
1 my legs want a race! do yours?
1 let's see those short legs go!
1 ready, set, me first!
1 a race! winner gets to brag!
1 I was practicing in my dreams! race me!
1 I'm the fastest! want to check?
1 zoom time, Squinty!
1 three rounds! no pushing!
1 race? race? race? please?
1 on your marks! get your feet!
1 bet you can't catch me!
1 run with me! it's good for everything!
1 a quick race! my feet are itching!
1 two runners, one winner, go!
1 somebody has to be the fastest! let's find out!
1 I drew a start line! in my head!
1 come on, Squinty! wake up your legs!
1 my legs are warm! are yours?
1 I have too much energy! help me lose some!
2 you run around all day. let's make it count
2 I feel fast. it's rare. race me
2 a race. don't get used to it
2 loser goes and gets the snacks
2 my legs woke up angry. race
2 I can beat you. in my head I already did
2 run with me. I'll regret it later
2 three rounds. I need two
2 I'm faster than I look. I look asleep
2 you've got long legs. I've got excuses ready
2 bet you a nap I win
2 you against me. bring your legs
2 I'd like to win something today
2 quick race. I'm warming up by talking
2 race? I'll even stand up for it
2 I heard you're fast. I heard it from you
2 come on, tall one. show me your dust
2 my doctor said run. he didn't say win
2 you run like a giraffe. I like my chances
2 first to the end, twice
2 a race. I've been sitting on this speed all day
2 let's see what all that jumping is good for
@race.ok
1 yes! yes! yes! let's go!
1 I've been ready since yesterday!
1 my feet are already running!
1 you'll only see my back!
1 deal! no crying!
1 let me stretch! done! go!
1 ha! you don't know my legs!
1 any time, any floor!
1 I accept! dramatically!
1 fast is my middle name!
1 oh, you want to see fast?
1 ok! I'll wait for you at the finish!
1 get your goggles! I make wind!
1 it's on, Squinty!
1 I was hoping you'd ask!
1 challenge accepted! cape on! no cape!
1 sure! I'll go easy on you! no I won't!
1 one deep breath! and ready!
1 race? I love races!
1 you talk, I run!
1 engines on! vroom!
1 you're fast? I'm faster! let's see!
2 ok. wake me at the finish
2 sigh. where's the line
2 I'll win. but I'll complain about it
2 fine. I was sitting too well anyway
2 running. on purpose. ok
2 you asked for it. nicely, but still
2 I accept. my legs will hear about it later
2 all right. I'll use my secret speed
2 let me put my laziness down first
2 deal. but walking home after
2 I hope you brought a broom. for my dust
2 fine. but I'm doing it my way. fast
2 I run twice a year. today's one
2 ok. it's too late to say no, right
2 prepare to see the back of a short one
2 I'm in. the rest of me will follow
2 bring it on. quietly
2 if I win, you stop talking about it
2 sure. I needed a reason to lie down later
2 very well. my nap can wait
2 you're fast. I'm hungry. hungry is faster
2 one race. then we never run again
@race.early
1 stop! I was still counting!
1 not yet! your legs are too excited!
1 I said two! two isn't go!
1 back, back, back!
1 nice try, Squinty!
1 halt! start again!
1 whoa! where are you going?
1 that was a false start!
1 the race hasn't started yet!
1 freeze! walk back slowly!
1 ha! caught you! back to the line!
1 my count isn't done! come back!
1 hold your horses! all of them!
1 you can't win before it starts!
1 wait for the word! the word is GO!
1 I saw that! everybody saw that!
1 patience! it's only one more number!
1 no no no! together!
1 sneaky! very sneaky! back!
1 the line is there! you're here!
1 hey! the finish isn't running away!
1 too soon! save it! save it!
2 where do you think you're going
2 you're early. for the first time ever
2 I saw your foot. put it back
2 the number was two. it's not a suggestion
2 come back. we'll try it with rules
2 patience, tall one
2 wait for the word. it's a short word
2 no. bad start. again
2 you forgot me here
2 did I say GO. I did not say GO
2 turn around. nicely
2 your legs can't count
2 stop running away from math
2 false start. true story
2 back. I haven't even bent my knees
2 I'm still warming up my mouth
2 very fast. also very wrong
2 one more number. you can do it
2 you cheat like a beginner
2 that's a jump, not a race. back
2 ah. somebody's nervous
2 I get a head start too then. no? back
@race.win
1 first! did you blink?
1 winner! me! this one!
1 did you feel the wind? that was me!
1 I'm lightning with legs!
1 yes! one for me!
1 I beat you by a whole Clawd!
1 look ahead! that's me!
1 fast, faster, me!
1 the finish line loves me!
1 I flew! nearly!
1 so fast I'm early for tomorrow!
1 woosh! what a run!
1 my legs are a blur!
1 one point for speed!
1 too quick for the eye!
1 eat my dust! it's good dust!
1 nobody can stop these legs!
1 hooray for short distances!
1 and the winner is! me!
1 you almost had me! almost!
1 I braked and I still won!
1 my feet got here before my eyes!
2 done. where's my prize
2 I'm here. you're there. interesting
2 fast. for a sitting person
2 first. I could smell the finish
2 I blinked and I won
2 I ran like there was cake at the end
2 well. that surprised us both
2 quiet feet, quick feet
2 you lost to this. look at it
2 one for the short legs
2 me first. write it down
2 there. now I've run
2 my legs kept a secret
2 easy. don't look at my breathing
2 I win. can we stop now
2 beat you. with a yawn left over
2 somebody tell my legs they were great
2 I didn't know I had that in me
2 even my shadow is tired
2 ha. slow and steady is a lie
2 I wasn't running. I was leaving. fast
2 the tall one is behind me. new feeling
@race.again
1 wait! I was looking at something!
1 my feet slipped! the next one's mine!
1 I was only warming up!
1 double or nothing!
1 that was my slow run! now the fast one!
1 I let you have that! for fun!
1 hmm! new plan: run faster!
1 you're quick! I'm quicker next time!
1 my legs were on the wrong setting!
1 rematch! right now!
1 it's not over! I'm just getting started!
1 one lost! two to win!
1 I know what I did wrong! I was behind!
1 the wind was against me! only me!
1 now I'm angry! the fun kind!
1 you saw my best trick: losing first!
1 I tripped over your dust!
1 ok! this time I'm using all my legs!
1 again, again! I want my win!
1 nobody remembers round one!
1 I was saving my good legs!
1 that was close! if you squint! like you!
2 I was being polite. that's over
2 my legs thought it was a walk
2 fine. next one I'll try
2 you won one. don't hang it on the wall yet
2 the floor was uphill on my side
2 round two. I'll take it personally
2 that was a test run. you passed
2 my start was perfect. the rest wasn't
2 I stopped to think. bad idea
2 again. less thinking this time
2 give me a second. I'm finding my other speed
2 I've been slower. ask anyone
2 one more. my pride is awake now
2 you got lucky. and fast. mostly fast
2 I was saving energy. for what, I don't know
2 again. I owe myself an apology
2 I ran like a suitcase
2 so you're fast. good to know
2 I'd like to try it without losing
2 nobody told my knees it was a race
2 I ate too well for the first run
2 fine. now I'll run like dinner's ready
@race.even
1 one each! this is like a movie!
1 my heart is racing too!
1 everything on the last run! everything!
1 this is the one for the history books!
1 equal! exactly equal! for one more minute!
1 I can't look! I have to! I'm in it!
1 now nobody blink!
1 last chance to be a legend!
1 we're both so good! but one is better!
1 the final! I need music for this!
1 deep breath, legs! this is it!
1 a tie! ties are for necks! run!
1 one more! winner takes the glory!
1 I'm so nervous! I love it!
1 this decides everything! until tomorrow!
1 tied! my knees are shaking! yours?
1 last lap of destiny!
1 all or nothing! probably all!
1 ok, Squinty! no more jokes! go!
1 even! that's my least favorite number!
1 whoever wins, I win! wait, no!
1 one and one! that makes one more!
2 a tie. nobody gets to sit yet
2 one each. how annoying
2 now it matters. I hate that
2 last run. then the floor and I reunite
2 all square. let's make it uneven
2 one more. I'm running on crumbs
2 it's a tie. I don't wear ties
2 the last one. look serious
2 equal. my legs want to stay equal
2 if I win this, I'm unbearable
2 this one is for the cookies
2 final run. I've used up all my excuses
2 well. that's exciting. ugh
2 winner sits first
2 I can feel my heart. it says stop
2 one each. we could shake hands. no
2 I have two good steps left. watch
2 it's all or nap
2 let's finish this. softly. but finish it
2 so. you and me and the line
2 tie. I'd accept half a prize
2 last one. my legs voted. I overruled them
@race.all
1 the winner of everything! me!
1 I'm faster than the internet!
1 fastest legs on the whole screen!
1 what a race! what a winner!
1 put my name on the floor!
1 a parade, please! a small one!
1 I did it! did you see? I did it!
1 champion of the running world!
1 my legs and I are very happy!
1 two out of three! the math says me!
1 hooray! confetti! all for me!
1 nobody is faster! I checked!
1 I'm keeping this feeling forever!
1 speed has a name! it's mine!
1 best race of my life! again!
1 victory lap! after a break!
1 I won! and you made me work for it!
1 autographs later! one at a time!
1 number one! that's me! one!
1 from zero to hero in no time!
1 I'm so fast I surprised myself!
1 tell the turtles! tell everybody!
2 I won. somebody write that down
2 champion. at running. me. I know
2 less confetti. ok, a bit more
2 and now I retire
2 best of three. best of us. me
2 tell everyone. quietly, but everyone
2 victory. nobody talk to me for an hour
2 I'd do a lap. I won't
2 that's one thing I'm good at. who knew
2 so that's what winning is. loud
2 gold. I'll trade it for soup
2 I'm the fastest here. there are two of us
2 short legs win again. remember it
2 that's my running for the year
2 it's lonely at the top. good
2 I was hungry the whole way. that's the trick
2 winner. you may pat me once
2 please clap. softly. I'm tired
2 I beat the tall one. I can sleep now
2 look at that. fast and modest
2 my legs want a statue. a sitting one
2 first place. does it come with a chair
@race.lose
1 you earned it, Squinty!
1 wow! you flew!
1 ok! you're the king of fast!
1 I lost! but I lost quickly!
1 congratulations! teach me that!
1 good race! my paw! shake it!
1 next week I'll have new legs!
1 you won! I'm proud! and a bit sad!
1 so close! so fun! let's do it again!
1 silver is shinier anyway!
1 I'm the second fastest in the world!
1 what do you put in your soup?
1 hooray for you! and for me a bit!
1 today I'm the one who cheers!
1 you ran like the wind! I ran like me!
1 I gave it everything! it wanted more!
1 you're amazing! grr! amazing!
1 I want a rematch! tomorrow! bring snacks!
1 that was the best losing I ever did!
1 my legs did their best! good legs!
1 ok, ok! the trophy goes to you!
1 who knew that naps make you fast?
2 well run. I hate it
2 second of two. a medal is a medal
2 you win. enjoy it. not too loudly
2 I was close. to sitting down
2 congratulations. I mean it. once
2 fine. you run, I'll do the thinking
2 my legs and I need to talk
2 you're good at being in a hurry
2 I ran. that's my victory
2 second place has less pressure
2 good race. help me sit
2 I'd clap, but I'm lying down inside
2 I'll win the next one. the sitting one
2 next time we race to the fridge
2 your legs are longer. I'm telling the judge
2 you won. I'll be over it by lunch
2 I came second. it's almost a podium
2 tell them it was close
2 you're fast, tall one. there, I said it
2 I gave it almost everything
2 you may brag. for one minute. starting now
2 I lost to somebody nice. it helps
@frog.start
1 make yourself small! I'm coming over!
1 fold yourself up! frog time!
1 hop, hop, hooray! down, Squinty!
1 I jump over you, you jump over me!
1 be a rock! a soft one!
1 ready, frog? here comes a frog!
1 tuck your eyes in! I'm flying over!
1 let's hop across the whole world!
1 froggy rules: no standing up!
1 heads down, hearts up!
1 this is how frogs take the bus!
1 who can hop more? let's see!
1 squat! stay! good Clawd!
1 look, a hurdle! it's you!
1 ribbit means go! ribbit!
1 today we're frogs!
1 don't move! I measured it! with my eyes!
1 here I hop!
1 you're the hill and I go over it!
1 I'll be so high! wave when I pass!
1 the only sport with frogs in it!
1 bend your knees! all of them!
2 get low. lower. that's my height
2 I'll jump. think light thoughts
2 be a step. I'll be a frog
2 you're tall. fold
2 one frog, coming over. no promises
2 we hop now. don't ask me why
2 be flat. I don't jump high
2 this is called leapfrog. I call it climbing
2 head down, please. both eyes too
2 I'm about to leave the ground. note it
2 small hop. big landing. stay low
2 you fold, I fly. sort of
2 let's do the frog thing
2 hold still. I'm aiming for over, not on
2 ribbit. that's all the warning you get
2 if I land on you, we stop
2 frogs make this look easy. they're thin
2 I'll go first. bravery, once a day
2 I've got short legs and big plans. duck
2 please be a small tall one
2 here goes my dignity
2 down. lower. now think of a puddle
@frog.turn
1 that's the edge! frogs can't fly!
1 we hopped through the whole room!
1 no more screen! hop back!
1 turn the frogs around!
1 bump! no more room! other way!
1 look how far we came! now back!
1 the pond ends here!
1 end of the line! all frogs turn!
1 the way back is downhill! I think!
1 u-turn! ribbit!
1 around we go! same frogs, new direction!
1 we ran out of floor! good job, us!
1 new rule: now we hop that way!
1 the world is too small for us!
1 back to the start! faster!
1 this way's full! that way's free!
1 hop, hop, wall! hop, hop, back!
1 turn on the spot! like a compass!
1 we crossed everything! again!
1 no wall can stop us! ok, this one!
1 hello, edge! goodbye, edge!
1 if only the screen had a door here!
2 the floor stops here. so do I. no? ok
2 here's the edge. very nice. back
2 we reached the end. is there a prize
2 turn. mind the wall
2 and the same thing again. great
2 no more pond
2 end of the road. turn the frogs
2 back the way we came. it was fine there
2 that's all the screen there is
2 one more hop and we're outside
2 I know this wall. hello
2 good. a wall. can we stop now
2 frogs don't read maps. turn around
2 we've run out of world
2 other way. my knees heard that
2 so that's where it ends. I always wondered
2 this side is finished. next side
2 my legs did the math. it's far back
2 turn. I'll do it slowly. on purpose
2 end of the floor. who ordered that
2 a corner. my favorite. no? we hop on?
2 the pond needs an extension
@frog.mid
1 five jumps! five more! go, frogs!
1 my legs are made of springs!
1 look at us hop! look!
1 a short stop! frogs drink water now!
1 I could jump over a house!
1 I think I'm part frog! the front part!
1 puff! hop! puff! this is great!
1 you're a very good bump, Squinty!
1 did I touch your head? sorry! a bit!
1 my tummy is still in the air!
1 who's counting? I'm counting! five!
1 hopping makes me happy! hoppy! hoppy!
1 wait! my heart is hopping too!
1 do frogs ever get tired? I do!
1 one sip of air and on we go!
1 we should wear green!
1 that last one was huge!
1 ten more! or two! let's see!
1 ribbit! that's frog for wow!
1 my landing is getting better! a bit!
1 I can see the pond from here! no? soon!
1 breathe in, frog! breathe out, frog!
2 five. that's five more than planned
2 frogs do this for free. think about that
2 my knees are writing a letter
2 pause. the frog is steaming
2 are we there yet. where's there
2 I've jumped enough for two frogs
2 let's be a slower animal
2 turtles don't have this problem
2 I'm not tired. I'm finished
2 how many legs do frogs use. all of them?
2 breathe in. breathe out. why
2 a frog would have snacks by now
2 my back is not a landing strip
2 my jump looked better from inside
2 give me a moment. my hop is loading
2 nobody told me frogs work this hard
2 if I turn green, call somebody
2 I'm hungry. are there frog snacks
2 good. everything hurts evenly
2 I hopped. it's on the record
2 the ground keeps coming back
2 somebody put lead in my jump
@frog.end
1 {n} hops! the pond is proud!
1 we did {n}! high five, frog!
1 {n} jumps! my feet are singing!
1 I've never been so frog!
1 {n}! that's a lot of flying!
1 phew! {n} jumps and both in one piece!
1 the frogs are done! applause for the frogs!
1 {n} jumps! put it on a poster!
1 what a hop! what a team!
1 {n}! a real frog does that before lunch!
1 my legs are boiled noodles now!
1 we're honorary frogs!
1 hop of fame! get it? hop of fame!
1 I want a lily pad to lie on!
1 {n}! we need a bigger room!
1 that's all, frogs!
1 my landing got better each time!
1 done! I'm still bouncing inside!
1 what should we be tomorrow? kangaroos?
1 {n} hops! that's almost a kangaroo!
1 nobody hops like us! nobody else wants to!
1 {n} times up and {n} times down!
2 {n}. my knees have the list
2 {n} jumps. I felt every single one
2 the frog in me is asleep now
2 {n}. frogs would laugh. let them
2 good hopping. I need a flat place
2 I'm a toad now. slow and wide
2 that's it. I'm a Clawd again
2 {n} jumps. nobody asked for one
2 well hopped. now let's never move
2 {n}. tell the frogs I tried
2 my legs are shorter now. if that's possible
2 {n} jumps. that deserves {n} cookies
2 we were frogs. now we're furniture
2 {n}. I stopped feeling them at three
2 a fly would be nice now. kidding
2 no more hopping. rolling is fine
2 {n} jumps. my stomach is still in the air
2 the pond is closed
2 good game. who's carrying me
2 {n}. somebody owes my feet an apology
2 I've seen the top of your head enough
2 {n} jumps and I'm still short
@tug.start
1 this end is mine! that end is yours!
1 here's a rope! let's see who's boss!
1 I've been eating well! beware!
1 grab on, Squinty! this will be epic!
1 two Clawds, one rope!
1 I pull, you fly!
1 dig your feet in! you'll need it!
1 no letting go! that's the only rule!
1 rope check! paws check! go!
1 I'm as strong as three of me!
1 ready to be pulled across the room?
1 a rope! and I know what to do with it!
1 hold on tight! I mean really tight!
1 it's pulling time!
1 whoever falls down loses!
1 my arms were made for this!
1 let's play the pulling game!
1 I trained with a very heavy cookie!
1 you pull there, I pull here, ha!
1 I hope your end is comfortable!
1 may the strongest feet win!
1 warm up your arms! mine are boiling!
2 I've got the rope. you've got a problem
2 I sit for a living. try moving me
2 take your end. lose your end
2 pulling is just sitting with a rope
2 I'm low and heavy. bad news for you
2 my weight is finally useful
2 hold on. I mean it. hold on
2 don't pull too early. or too well
2 a rope. how rustic
2 this is the one sport I'm built for
2 you're tall. tall things fall
2 I won't pull. I'll just not move
2 I'm as heavy as my thoughts
2 grab on. I had seconds at lunch
2 you bring muscles. I bring belly
2 tie yourself to something. a tip
2 ready. I'm a rock with a rope
2 pull me if you like. many tried
2 your end looks lighter already
2 I'm not strong. I'm stubborn. it's better
2 one rope, two ends, no mercy. small mercy
2 think of me as furniture. pull
@tug.pull
1 so heavy!
1 it's moving! it's moving!
1 nnnng! more!
1 come on, legs!
1 give me an inch!
1 my paws are slipping!
1 I can do this! I can!
1 hold! hold! hold!
1 how are you so heavy?!
1 one more pull!
1 heave! ho!
1 my face is pulling too!
1 this rope is long!
1 almost got you!
1 don't laugh! pull!
1 I'm winning! I think!
1 arms! don't give up!
1 stay on the floor, feet!
1 harder than it looks!
1 no, no, no! my side!
1 the rope is getting warm!
1 this way! this way!
2 I'm a tree
2 no
2 my end. my rope
2 mmpf. mine
2 pull all you want
2 you'll get tired first
2 not one step
2 is that all
2 heavy thoughts. heavy thoughts
2 my feet live here
2 ow. rope
2 I'm leaning. it's enough
2 come to me, little rope
2 this is my rope now
2 breathe. pull. breathe
2 give up. it's nicer
2 nobody moves me
2 let go. I dare you
2 I can do this lying down
2 arms. do something
2 slowly. slowly. mine
2 you're sweating. good
@tug.win
1 whee! and you slide!
1 the rope chose me!
1 did you fly? you flew!
1 pull power! that's what that was!
1 yes! feel my muscles!
1 and over he goes!
1 I pulled so hard I pulled my own face!
1 strong as a tractor!
1 my side! my rope! my point!
1 are you ok? good! I won!
1 one big pull! that's all it takes!
1 that's how you pull a rope!
1 that was pure muscle!
1 noodles! it's because I eat noodles!
1 ta-da! gravity helped!
1 you were great! I was greater!
1 look! I'm still standing!
1 the floor says hi!
1 whoa! I don't know my own strength!
1 I moved a Squinty! that's rare!
1 the rope is happy! look at it!
1 plop! that's how winning sounds!
2 you fell. I noticed
2 I just leaned back. that's all
2 my belly did that
2 sit. good. stay
2 heavy wins. always
2 that's the floor. you two know each other
2 I moved one inch. you moved a lot
2 the rock wins
2 sorry about your everything
2 never pull on a sleeping Clawd
2 and I wasn't even angry
2 strong and quiet. mostly strong
2 don't get up. stay comfortable
2 one for the heavy side
2 thank you, lunch
2 I felt a small tug. was that you
2 you weigh nothing. eat something
2 you're horizontal. I win
2 the rope likes me better
2 that went well. for me
2 what a soft landing. you're welcome
2 I should do this for a living
@tug.again
1 ow! again! my feet weren't glued on!
1 I was thinking about lunch!
1 you surprised me! with strength!
1 next time I'll use my back legs!
1 one round! that's nothing!
1 the floor is slippery on this side!
1 I've got more muscles! wait! here!
1 hey! that was my flying round!
1 up again! come on!
1 no fair! you're built like a potato!
1 I'm not down! I'm resting sideways!
1 wow! let me try that again!
1 I blinked! never blink!
1 now with both arms!
1 you won't get me twice!
1 my paws were asleep! now they're not!
1 that's it! now I'm serious! look!
1 pull number two! the big one!
1 I learned something: don't let go!
1 the floor and I had a quick chat!
1 I flew! did you see? again!
1 my muscles were still in the box!
2 I was distracted by falling
2 rude rope. again
2 you've been eating. fine. again
2 the rope was wet. and you were strong
2 my grip went for a walk
2 nobody tips me twice
2 one more. I know your trick now. pulling
2 give me the rope. and a minute
2 so you can pull. noted
2 that was a nap position anyway
2 I fell with style. again, please
2 my end was shorter
2 again. this time I'm staying
2 I blame the tall part of you
2 ow. my sitting side
2 wait until I'm really heavy
2 your turn to see the floor
2 I'm up. mostly. again
2 my feet voted against me
2 you're not funny. you're just strong
2 I have a score to settle. with the floor
2 that was my polite round
@tug.lose
1 you're a mountain, Squinty!
1 ok, ok! the rope is yours!
1 wow! how do you do that?
1 you could pull a truck!
1 champion of the rope! hug!
1 I'm not mad! I'm impressed!
1 what do you eat? I want some!
1 you win! my paws are hot!
1 next time I bring a friend! oh, that's you!
1 respect! real respect!
1 I slid more than I pulled!
1 good fight! help me up!
1 I'll do push-ups! starting tomorrow!
1 the better belly won!
1 you're my hero! a heavy hero!
1 fine! but I won the falling part!
1 beaten by a potato! a great potato!
1 I gave it all! the rope wanted more!
1 pull, pull, hooray for Squinty!
1 teach me how to be that heavy!
1 I surrender! come here, strong one!
1 you win! can I keep the knot?
2 you win. the rope was never my friend
2 fine. you have arms like a crane
2 I tried. the floor is my witness
2 good. now put the rope away
2 I lost. remind nobody
2 strong. for someone made of legs
2 well. that's what I get for standing up
2 you win. keep the rope. and the blister
2 I give up. it was warm anyway
2 ok, tall one. tall and strong. greedy
2 my arms need a week off
2 beaten. hungry. both fixable
2 it was close. it wasn't. say it was
2 you win. do I get a hug at least
2 I'm not lazy. I'm now also weak
2 next time we play tug of nap
2 enjoy it. I'll be here, on the floor
2 you won. I'm proud. quietly
2 this was a lesson. I've forgotten it already
2 one day I'll win. one day is far away
2 good pull. my arms say so too
2 the rope and you deserve each other
";
}
