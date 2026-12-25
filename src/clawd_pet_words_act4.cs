// Clawd the desktop pet: what he says with his toys and on his little hunts (the acts: clawd_pet_play.cs, the first lines of each
// group: clawd_pet_actlines.cs). What one can see when it is said:
//   photo.start = the camera is in his paw. photo.cheese = he turns to the owner, who was at the PC a moment ago. photo.look = he holds
//   the finished picture.   balloon.up = it carries him up. balloon.fun = he floats about up there. balloon.pop = it has burst and he
//   is on the floor again.   ball.lost = the ball lies where he cannot get at it. ball.shot = before the last big shot. ball.goal =
//   after it.   plane = a paper plane.   bug = a real little beetle runs across the floor; {n} = how many he has caught so far (two
//   or more). bug.free = he lets it go again.   find.look = he walks about and looks at the floor. find.see = something glitters.
static partial class Voice {
  const string ACTW4 = @"
@photo.start
1 today I'm a photographer! where's the bird?
1 the light is perfect! don't touch the sun!
1 I press here and the world stays still!
1 first a wide one, then a wider one!
1 I'm taking pictures so I don't forget today!
1 no flash photography! except mine!
1 this camera is heavier than it looks! so am I!
1 I love it when it goes click!
1 somebody has to do the family album!
1 left side, right side, best side!
1 is the cap off? the cap is off!
1 say nothing, desktop, just look natural!
1 I'm looking for the perfect shot! it's everywhere!
1 art! I'm making art! everybody quiet!
1 three pictures! that's all the film I've got!
1 pose, window! you're gorgeous!
1 I see something beautiful! it's a corner!
1 which button is it? the one that goes click!
1 every pixel, please smile!
1 I can fit all of this in there! watch!
1 professional photographer, coming through!
1 one eye shut, one eye open, tongue out! ready!
2 a memory with a frame. let's make one
2 I collect moments. they take less room than spoons
2 everybody act normal. you too, floor
2 I'm better behind the camera. ask anybody
2 old camera. it only takes nice ones
2 some light, some dark, one crooked horizon
2 I take three. two will be of my paw
2 this is for later, when we're all somewhere else
2 don't pose. it's worse when you pose
2 let me find my good eye
2 I need a picture for my wall at home
2 it's a quiet day. they photograph well
2 the best pictures are of nothing much
2 one for me, one for grandma, one for the drawer
2 I look through this and the mess looks planned
2 it was a nice day for it. somewhere
2 I don't do selfies. too much Clawd in them
2 ready. nobody blink, nobody breathe
2 the pixels are looking good today
2 I like my friends flat and on paper
2 one good picture beats ten okay ones
2 click now, understand later
@photo.cheese
1 your turn! look at the tiny crab!
1 show me your best face! or that one!
1 yes, you there! look at you! beautiful!
1 the best one for last! that's you!
1 chin up! eyes here! perfect!
1 you look like a movie star! hold it!
1 you don't have a bad side! don't move!
1 say Clawd! that makes you smile!
1 a picture of my human! finally!
1 I need one of you for my wall!
1 one, two, cheese! or pizza! pizza works too!
1 oh, you're photogenic! I knew it!
1 I got the desktop, now I get the boss!
1 you're so big! I hope you fit in!
1 eyebrows up! I'd do it too if I had any!
1 this one goes in the good frame!
1 a little to the left! no, your other left!
1 stay just like that! that's exactly you!
1 think of a crab with a hat! there's the smile!
1 here comes the flash! pretend you didn't know!
1 three, two, one, you!
1 for the album, page one: you!
2 now something interesting. you
2 I need proof that you exist. smile
2 stay like that. no, like before
2 look busy. perfect. you're a natural
2 you have the better face for this
2 one for the wall above my bed
2 don't fix anything. it's fine the way it is
2 I only photograph people I like. so, one
2 this is the picture I actually wanted
2 sit up. or don't. I don't either
2 hold still. you're my only model
2 think of the weekend. there it is
2 you're blurry. no, that's my eye
2 good light on you. where do you get it
2 I'll take you as you are. click
2 it's a small camera. it likes big faces
2 a serious one. for your passport to my house
2 no cheese? then just look at me like that
2 you needn't smile. I know when you do
2 last one on the roll. it's yours
2 try to look like you know I'm here
2 hold still. this one goes under my pillow
@photo.look
1 everybody in it looks so surprised!
1 that's going on the fridge! I need a fridge!
1 I shook it! that's how you make it faster!
1 it's a bit crooked! so was I!
1 click, and it's here forever!
1 I can see the whole day in this one!
1 look at the colors! I did that!
1 best picture I ever took! today!
1 there's a ghost in it! no, that's my breath!
1 I'd give this one a gold frame and a guard!
1 wow, it's exactly like it was! but smaller!
1 I'm famous! well, the picture is!
1 it's still warm! like bread!
1 I'll take it out when it rains!
1 half of it is thumb! I have no thumbs! mystery!
1 this one smells like today!
1 I need a longer wall!
1 I only cut off one head! progress!
1 if I hold it like this, it looks even better!
1 that's the face! that's the one I wanted!
1 this one gets a name! it's called Tuesday!
1 I'll show it to everybody! both of them!
2 there. today can't get away now
2 it's better than I remember. and it was just now
2 the light was kind to us
2 slightly out of focus. so was I
2 I'll look at it when I'm old. tomorrow, maybe
2 good. nobody blinked. except me
2 that's a keeper. they're all keepers
2 a bit dark. moody. I'll say it was on purpose
2 one picture, no words. finally somebody understands me
2 I took it with love. don't tell the camera
2 it goes behind the clock with the others
2 you can hardly see the crooked part. there
2 my best work. my only roll
2 the corner is smudged. that's where I was happy
2 I'd frame it, but the frame costs more than me
2 you can almost hear how quiet it was
2 not perfect. I don't trust the perfect ones
2 this one gets the good tape
2 ah, five seconds ago. those were the days
2 I'll keep it in the dark. like me
2 every album needs a blurry one
2 I'll hide it now and find it in a year
@balloon.start
1 it's pink, it's round, and it wants up!
1 it's pulling my arm! where are we going?
1 I found the sky's leash!
1 hello, balloon! I'm Clawd! don't let go!
1 is it stronger than me? let's find out!
1 I only have to hold on! that's the whole job!
1 my feet are getting ideas!
1 it looks like a cherry that forgot to stop!
1 whoa, it tugs! down, boy! no, up!
1 one balloon, one crab, no plan!
1 a birthday for no reason!
1 it weighs less than nothing! how?
1 I bet I'm lighter than I look!
1 today I'm checking the ceiling!
1 the string says up! I say yes!
1 ready for takeoff! please put your table away!
1 my arm is up already! the rest comes next!
1 hop! nearly! hop!
1 the wind is my taxi!
1 I packed nothing! that's how light I travel!
1 who needs wings? this has a string!
1 hold tight, paw! this is what you trained for!
2 it's happy. that worries me
2 I'll hold it, but I won't enjoy it
2 a bag of air with ambitions
2 it's only tied to me. good luck to it
2 I weigh more than I thought. good. stay down
2 a balloon. somebody thinks I need cheering up
2 I don't trust anything that goes up by itself
2 no, no, I have things to do down here
2 easy. I'm not dressed for heights
2 it's a nice color. it's a bad idea
2 my left foot just left. come back
2 I'll let go. any second. now. no
2 it pulls like a dog that saw a bird
2 one gust and I'm a kite
2 I should have eaten the big cookie. for weight
2 a gift with a catch. the catch is me
2 it wants to show me something. I've seen things
2 hold on, they said. they never say to what
2 I feel light. I didn't order that
2 a short string. not short enough
2 it's all fun until the floor gets smaller
2 fine. but not higher than my courage
@balloon.up
1 the ground is getting cute!
1 up, up, and I can't stop!
1 I can see over the whole taskbar!
1 don't look down! I looked! wow!
1 higher! higher! ok, that's high!
1 nobody told me it goes this far up!
1 I'm the tallest I've ever been!
1 my legs are dangling! all four! wheee!
1 my shadow stayed downstairs!
1 up here the air tastes like balloon!
1 goodbye, gravity! write to me!
1 look, Clawd is a bird! a square bird!
1 is that my spot down there? it's so tiny!
1 the string is humming! or is that me?
1 I'm above everything I know!
1 so this is where the clouds live! move over!
1 captain to ground: it's great up here!
1 I didn't bring a map for this part!
1 this elevator has no buttons!
1 what if it never stops? what if it NEVER stops?
1 one paw holds, three legs wave!
1 I've gone up in the world!
2 the floor said nothing. it just let me go
2 I'd like to speak to whoever is steering
2 I can see my seat. I miss my seat
2 this is how it ends. with a view
2 it's holding. the string is thin. I'm not
2 so that's what the top of things looks like. dusty
2 my stomach voted to stay down there
2 I'm not scared. my legs are just cold. and shaking
2 there's nothing under me. I checked. twice
2 no hurry, balloon. no higher, balloon
2 I take back what I said about floors
2 up is fine. it's the later part
2 one string between me and a bad day
2 if I close my eyes, I'm still up here
2 this wasn't on my list for today
2 tell the couch I loved it
2 I hope it knows the way back
2 I came for a balloon. I got a journey
2 don't sneeze. whatever you do, don't sneeze
2 I had three lunches and it still lifts me
2 it's quiet up here. that's what worries me
2 birds do this all day. what's wrong with birds
@balloon.fun
1 no hands! ok, one hand! ONE HAND!
1 I'm swinging! left! right! left!
1 this is the view the mouse has!
1 I'm the captain of a very small airship!
1 slow and high and lovely!
1 I wave at everybody! everybody's so little!
1 I could live up here! where's the kitchen?
1 I'm floating like a thought!
1 that's the whole world! or the whole screen!
1 it rocks like a boat with no water!
1 next stop: over there! then: over there!
1 the wind does the walking!
1 if anybody asks, I'm at work! up here!
1 I sing up here and nobody can say shh!
1 a bird would be so jealous!
1 my best idea ever had a string on it!
1 I'm going to tell this story for a year!
1 it's like swimming, but dry!
1 hold on, I'm having the best time!
1 look, no floor! who needs one!
1 hi, icons! you look like candy from here!
1 light as a feather, brave as a crab!
2 all right. I admit it. it's lovely
2 it sways. like a hammock with a grudge
2 nobody can ask me for anything up here
2 I stopped screaming. I'm glad we did this
2 the breeze is free. the panic was extra
2 from here it all looks tidy
2 a slow ride and no luggage. first class
2 I might be a sky person after all
2 up here my problems are the size of icons
2 nobody rush the balloon. it's doing fine
2 it's like bed, but with a landscape
2 if it stays like this, I'll forgive it
2 quiet, warm, no stairs. who knew
2 I could nap here. one eye open. ok, none
2 I see everything and I'm part of nothing. bliss
2 so this is what clouds are so smug about
2 gently now. that's it. you're a good balloon
2 my legs have stopped kicking. they like it too
2 I'd wave, but I need that paw for living
2 a bit lower, please. no? fine
2 if we never land, that's fine. no it isn't
2 the best seats are the ones that move by themselves
@balloon.pop
1 oh no! my ride! it said pop!
1 I flew! I fell! what a day!
1 the sky gave me back!
1 I landed on my feet! all of them!
1 bye, balloon! you were the best of us!
1 that last part was much faster!
1 up takes ages, down takes one second!
1 it popped on its own! I didn't squeeze! much!
1 I still have the string! no? ok, no string!
1 from pilot to crab in one bang!
1 somebody get me another one! a stronger one!
1 that bang was louder than me!
1 wow, the floor came up so fast!
1 the best trips end with a bang!
1 I was so high! did you see how high?
1 it was the balloon's time! brave balloon!
1 next time I bring two! one for the way down!
1 I kept my eyes open the whole way! nearly!
1 legs? four! good! let's go again!
1 that's the loudest goodbye I ever got!
1 I touched the sky! it was mostly air!
1 I need a parachute! I'll ask the umbrella!
2 there it is. the part I was waiting for
2 I got used to it and it popped. of course
2 solid ground. I could kiss it. I won't
2 it held as long as it liked me
2 floor. hard. honest. never leaves me
2 it's always the good ones that burst
2 I'm down. nobody has to know about the screaming
2 one moment you're a cloud, then you're a thud
2 all of me is here. I counted. twice
2 I've aged. it was a nice view, though
2 rest in pieces, balloon
2 that's the last time I hold something for a second
2 I fell slowly in my mind. quickly in life
2 I'll stay down now. for good. until Tuesday
2 it carried me and then it didn't. relationships
2 ow. gravity remembered me
2 no more trips without a railing
2 the landing was free. the bruise too
2 let's never speak of the middle part. I liked it
2 what goes up comes down on me
2 it didn't even say goodbye. it said bang
2 I need to sit down on something that stays
@ball.play
1 it fell from the sky! a gift!
1 round! bouncy! mine! let's go!
1 my left foot is the good one! I have two!
1 I play in every position! at once!
1 who wants to play? me! I want to play!
1 warm up done! was that the warm up? yes!
1 a crab with four legs! that's an unfair team!
1 here, ball! good ball!
1 no hands! I'm good at no hands!
1 it's match day! every day is match day!
1 the crowd is quiet! they're nervous!
1 first the feet, then the thinking!
1 I kick it, I chase it, I'm happy! simple!
1 where's the goal? everywhere! even better!
1 big game today! me against the ball!
1 I've got moves! let me find them!
1 pass to me! ok! thanks, me!
1 soccer or football? it's a ball! kick!
1 I'll go easy on you, ball!
1 the ball wants to play too! I can tell!
1 captain, keeper, mascot, all in one box!
1 lace up! ok, no laces! even faster!
2 a ball fell on my plans
2 fine, I'll run. but only toward it
2 it came to me. I didn't look for this
2 I'm more of a bench player. a good bench
2 a light jog with a goal. literally
2 kick it, watch it, walk after it. my tactic
2 I was good once. the ball was square then
2 four feet and none of them agree
2 I play defense. mostly against effort
2 let's keep it civil. no headers
2 it looks at me. fine. one game
2 I'll score early, then I can sit
2 the doctor said move. I found a ball. happy now
2 round, fast and stubborn. we'll get along
2 I represent the over the hill team
2 quick game. my nap kicks off soon
2 no offside, no referee, no rush
2 I kick like I cook. with confidence
2 my knees have their own opinions about sports
2 it bounces. I don't. let's see who wins
2 it's exercise in disguise. I see through it
2 one ball, one Clawd, no witnesses
@ball.lost
1 it's stuck! it's playing hide and seek!
1 I can see it but I can't reach it!
1 it rolled where my legs don't go!
1 hey! that's not where the game is!
1 ball! ball? baaall!
1 game over! the ball resigned!
1 I kicked it out of my life!
1 timeout! the ball needs a minute!
1 next time I tie a string to it!
1 I could wait here until it comes back! no!
1 oh well! it had fun too!
1 who's got long arms? not me!
1 it's in the land of no crabs!
1 I'll get another ball! someday! from the sky!
1 that was my fault! no, the ball's fault! no, mine!
1 the ball scored! on me!
1 I'm not sad, I'm only out of ball!
1 come on, roll a little! a tiny bit! no?
1 so close and so stuck!
1 it's looking at me! it's laughing!
1 a brave kick! a bad direction!
1 the corner wins! the corner always wins!
2 it found a place where I'm not. smart
2 well. that solves the running part
2 good. I was looking for a reason to stop
2 it's gone to where all my socks are
2 I'd get it, but then I'd have to get it
2 the ball needed space. I respect that
2 out of reach. like most of my goals
2 a draw, then. we both stop
2 let somebody younger fetch it
2 stuck. it can think about what it did
2 there are other balls. rounder ones, even
2 I stretched. I sighed. that's all I have
2 the match is suspended due to furniture
2 it's not lost. I know exactly where I can't go
2 that's where the ball lives now
2 my best shot, and it moved out
2 I'm not chasing it. I have some pride. not much
2 I blame the floor. it's slightly floor
2 it left me in the second half
2 good game, ball. you win by hiding
2 I came, I kicked, it left
2 that's a job for a crab with ladders
@ball.shot
1 everybody quiet! this one goes to the moon!
1 I put all four legs into this one!
1 last minute! one kick! no pressure! so much pressure!
1 I see the corner! the corner sees me!
1 three steps back! deep breath! boom soon!
1 this is for the whole team! hi, me!
1 I dreamed about this shot!
1 stand clear! big kick coming!
1 my foot is a cannon! boom foot!
1 for the cup! for the cookies! for glory!
1 a hush falls over the desktop!
1 last one! the best one! here it comes!
1 watch the ball! no, watch me! no, the ball!
1 curve or straight? both! let's see!
1 the keeper is scared! there's no keeper!
1 okay, foot, make me proud!
1 it all comes down to this! again!
1 here comes the kick from every highlight ever!
1 slow motion on! run! kick!
1 I've got one shot! I've also got more, but still!
1 ball, meet foot! foot, meet history!
1 if this goes in, cookies for everybody!
2 one good kick. I saved it all game
2 this is where legends stand. I'd rather sit
2 the ball knows. look at it sweat
2 I aim at the left. so expect the right
2 slow run, hard kick, quick rest
2 everything I have. it's one leg
2 if I miss, nobody was here
2 no talking during my big moment
2 my foot is thinking. give it a second
2 let's finish this. my cocoa's getting cold
2 I close one eye. the other one closes too
2 calm. calm. violence
2 it's not strength. it's holding a grudge
2 one kick and I'm retired. again
2 I've seen this in movies. they usually fall
2 all right, ball. nothing personal
2 a step back. a sigh. here goes
2 the wind is with me. there's no wind. fine
2 history is watching. so is the mouse
2 let me hit this one like a Monday
2 final kick. then it's officially a nap
2 aim, breathe, regret, kick
@ball.goal
1 GOAL! right in the everything!
1 YES! did you hear the net? there's no net!
1 what a kick! WHAT A KICK!
1 GOAL! I'm running in circles inside!
1 one nil! one nil! one nil for crabs!
1 it's in! where? IN!
1 that's the winner! I'm the winner!
1 goooooooal!
1 what a player! who is he? me!
1 stop the clock! frame that ball!
1 BOOM! right where I looked!
1 I scored! somebody lift me up!
1 it went exactly there! I pointed! exactly there!
1 the fans are crying! I'm crying! I'm the fans!
1 that's how champions kick! four at a time!
1 GOAL! dance! dance! dance!
1 yeees! the ball said wow!
1 world champion! of this floor!
1 put that on a stamp!
1 from way out here! did you see how far?
1 I dedicate this goal to snacks!
1 a perfect shot! nobody move the ball! ever!
2 GOAL. yes. thank you. sit down
2 in. just like I told nobody
2 ha. the old leg still works
2 and that's the match. shake hands, ball
2 goal! my knees did not consent, but goal!
2 YES. ahem. well played, me
2 that went in? that went in!
2 one shot. one goal. one long nap
2 the crowd rises. I'd like to sit
2 GOAL. somebody write a song about it
2 look at that. talent. where was it hiding
2 it's in. nobody's more shocked than the ball
2 ha! retire the number! I have no number
2 a goal for the quiet ones
2 beautiful. I'd like it on a plate
2 game over. I win. I always say that
2 and he scores. he's tired. he scores
2 that's the most I've moved for one point
2 and now nobody tell me to run again
2 what a finish. what an ankle
2 I shouted. inside. it was very loud
2 goal. the statue can go right here
@plane.fold
1 wings! every good thing needs wings!
1 this corner goes to that corner! they're friends now!
1 it's a letter that wants to travel!
1 sharp nose, brave heart! like me!
1 I press the fold with my whole belly!
1 I've got no engine, but I've got a throw!
1 fold, turn, fold! hands off, wind!
1 a pointy nose makes it faster! I think!
1 paper today, airline tomorrow!
1 I need a pilot! he has to be very flat!
1 the secret is in the tail!
1 it was homework paper! now it's a plane!
1 I can fold these with my eyes closed! nearly!
1 six folds and a wish!
1 every plane I make flies a bit further!
1 left wing, right wing! same size! nearly!
1 I'm good at triangles!
1 ooh, it already looks fast!
1 cabin crew, get ready for folding!
1 it weighs one thought!
1 a boat? no! a hat? no! a plane!
1 smooth, smooth, smooth! there!
2 fold it like you mean it
2 one sheet of paper with a future
2 that wing is longer. it'll fly in circles. like me
2 I was going to write on this. this is better
2 patience. a crooked nose never flew far
2 it starts as a bill and ends as a bird
2 a very light airline. no legroom
2 I press the edge. it remembers. unlike me
2 no glue, no engine, no refunds
2 my grandfather folded planes. or napkins
2 slow hands make good wings
2 careful. one wrong fold and it's a hat
2 it's half a plane now. the hopeful half
2 I like work you can throw away afterwards
2 paper wants to be something. I just help
2 another fold. it's more fold than paper now
2 this is as technical as I get
2 the instructions said easy. for who
2 aerodynamics. I say it, I don't know it
2 a gentle crease. there. first class
2 it's ready when it stops looking like mail
2 folded twice, regretted once. good ratio
@plane.fly
1 look at it! I made that and it FLIES!
1 fly, my little one! see the world!
1 it's higher than me already!
1 straight as an arrow! a wobbly arrow!
1 flight number one, no delays!
1 go over there! no, there! anywhere!
1 I threw it with my heart!
1 wheee! I wish I were in it!
1 it's turning! I didn't tell it to turn! clever plane!
1 no fuel! no noise! no problem!
1 watch the wings! those are my wings!
1 ladies and gentlemen, we are flying!
1 write when you land!
1 it caught the wind! there is a wind!
1 it's so elegant! where did it learn that?
1 come on, come on, a bit further!
1 I'm the tower! you're clear, little plane!
1 fly like you're not made of paper!
1 bye! don't talk to birds!
1 smooth! smooth! ooh, a loop! nearly!
1 the best thing I ever let go of!
1 to the end of the screen! and beyond!
2 there it goes. and I'll have to pick it up
2 go on. you know the way. no you don't
2 up. good. now stay. it never stays
2 a quiet flight. nobody clapped at takeoff
2 one paper, no passengers, all heart
2 it has more ambition than me
2 glide. that's it. no sudden decisions
2 look at that. my bad fold is the good one
2 I threw it left. it has its own ideas
2 gone. for as long as the floor allows
2 bon voyage. it's a very short voyage
2 out of my paws now. as they say
2 not bad for a piece of paper
2 turn. turn. good plane
2 I never get to fly. well. once, by accident
2 that's the calmest thing I've thrown all day
2 catch the breeze. use it. good
2 it looked back. no, it's a plane
2 nice arc. I'd sign that
2 don't come back without a story
2 a calm flight. light winds. no meals
2 there goes my best piece of paper
@plane.end
1 what a landing! ten out of ten! ouch!
1 it's a bit bent! it's a hero now!
1 welcome home, little plane!
1 longest flight of my whole career!
1 you were so brave up there!
1 no crash! that was a style landing!
1 I'll fix your nose! good as new!
1 my paper bird is tired!
1 it flew! nobody can take that away from it!
1 one day I'll make one I can sit in!
1 plane, parked! engine, still none!
1 all flights done for today! thank you for flying Clawd!
1 it has a dent and a story!
1 good night, plane! sleep in the hangar! it's behind me!
1 it only needed me and some air!
1 I'm so proud of that piece of paper!
1 flew far, fell soft! like me!
1 no lost luggage! no luggage!
1 the wings are still on! top quality!
1 and that's how you use a letter!
1 it came all this way to lie down!
1 my plane says thanks for watching!
2 it had a good flight and a short temper
2 every trip ends on the floor. fine by me
2 a bit crumpled. it's called experience
2 grounded. with honors
2 it landed. nobody clapped. I did, inside
2 it flew further than I'd walk
2 let it lie for a moment. it's thinking
2 good. paper back on earth
2 it went up, it looked around, it came home
2 retired. it's a bookmark now
2 the crew thanks you. there's no crew
2 smoother than I expected. from both of us
2 I'll iron the wings later. I won't
2 it landed like I get out of bed. sideways
2 that was four seconds of freedom
2 the nose is flat. gives it character
2 I'd fly with it. if I were a stamp
2 there. everybody's down. everybody's safe
2 a small plane, a long day
2 back to being paper. with stories
2 folded, flown, forgiven for the wobble
2 it didn't hit anybody. best airline I know
@bug.see
1 little legs! so many! it's running!
1 something's crawling! something's crawling!
1 a beetle! he's shiny! hey, you!
1 alarm! tiny visitor on the floor!
1 he didn't pay for a ticket!
1 there! there! no, there! he's quick!
1 I saw it first! it's mine to catch!
1 who's that? he's smaller than me! finally!
1 hello! are you lost or are you sneaky?
1 bug on deck! where's my net?
1 stop right there, small one!
1 he's got six legs! I've got four! this'll be close!
1 ooh, a chase! I love a chase!
1 it blinked! do they blink? it blinked!
1 a real live bug! in the wild!
1 don't be scared! it's just me and my net!
1 I hear tiny footsteps!
1 a wild bug appears!
1 stay calm, everybody! I'll handle this!
1 it's heading for the corner! they always do!
1 he's cute! he's fast! he's in trouble!
1 excuse me, sir, this is a clean desktop!
2 you. small one. we need to talk
2 I just sat down. of course there's a bug
2 six legs and no manners
2 that's not a crumb. crumbs don't run
2 hey. this floor is taken
2 a bug. and I just sat down
2 a visitor. nobody told me to tidy up
2 where there's one, there's a family
2 it's looking at my snacks. now it's personal
2 oh, look. work, with legs
2 I get the net, it gets away. as always
2 something small is being very confident
2 it didn't even knock
2 stop. halt. it doesn't speak clear Clawd
2 I hate running. it knows
2 a beetle in a hurry. never a good sign
2 who are you and who sent you
2 I saw that. you saw me see that
2 out. there's the door. I'll make a door
2 it's cute. that's how they get you
2 one bug. I'll pretend I didn't. no, I'll get it
2 well, somebody has more energy than me
@bug.miss
1 whoosh! only air!
1 he zigged! I zagged!
1 so quick! what do you eat?
1 I caught the floor! again!
1 come back! I'm nice!
1 aha! no! aha! no!
1 I had him! I had his shadow!
1 left! no, my left! no!
1 he's laughing with his little feelers!
1 good jump, bug! very good jump!
1 net's empty! full of nothing!
1 one more! I know your tricks now!
1 he knows my tricks now!
1 you can run, but, ok, you can run!
1 wow, six legs are cheating!
1 that was a warning! a very slow warning!
1 I'm getting closer! he's getting further!
1 almost! by this much! that's a lot!
1 my net was early! or he was late!
1 this is my cardio!
1 did he teleport? he teleported!
1 swish! nothing! swish! still nothing!
2 I hit exactly where it was
2 it dodged. I would've dodged too
2 fast. for something with no plan
2 my net has a hole. it's called the opening
2 no. I'm not mad. I'm out of breath
2 it waited until I swung. clever little pest
2 you again. over there. of course
2 I swing, it dodges. we could do this for years
2 somebody hold it for me
2 I'm built for sitting, bug. have mercy
2 missed by a leg. it has spares
2 it's playing with me. I don't play
2 the floor didn't deserve that
2 wait. wait. no. gone
2 I scared it. that's half the job
2 another swing for nothing. story of my arm
2 it must be exhausting to be you
2 good reflexes. I had those. as a kid
2 let's agree that I nearly got you
2 I can hear it giggle. bugs giggle
2 slow down. I'm trying to be nice about it
2 it ran between all four of my legs. rude
@bug.lost
1 gone! like a tiny magician!
1 he won! fair and square! well done, bug!
1 see you next time, quick feet!
1 I'll be ready! tomorrow! with a bigger net!
1 the great escape! by a beetle!
1 he's telling his friends about me right now!
1 I need to sit down! he needs a medal!
1 I let him go! by not catching him!
1 out of sight! he knows a secret door!
1 that was the fastest thing I ever chased!
1 you're a legend, little guy!
1 no bug! but I got lots of exercise!
1 my net is so empty, it echoes!
1 he left without saying goodbye!
1 if you see him, tell him I said wow!
1 I'll find you! no, I won't! have a nice life!
1 poof! where did he go? I love him!
1 lost him at the corner! it's always the corner!
1 back to training! I need more legs!
1 I'll put up a poster! wanted: bug!
1 he's under something! everything is under something!
1 ok! round one goes to the bug!
2 well. it lives here now. fine
2 it got away and I got a cramp
2 it can keep the corner. I keep the rest
2 I'll catch it when it's older. and slower
2 a clean escape. I respect good work
2 good riddance. my legs agree
2 I tried. put that in the report
2 it went where bugs go. nobody knows
2 we'll call it a draw. it wasn't
2 let it run. somebody should
2 the net goes back. the shame stays
2 so much running for something so small
2 I hope it's happy. it looked happy
2 outrun by a raisin with legs
2 it knows the building better than I do
2 gone. I only wanted to say hello
2 I wasn't really trying. I was. it hurts
2 fine. but I'm not leaving any crumbs
2 I'm not chasing it into the wall. I have limits
2 gone. somewhere it's bowing
2 it won. tell nobody
2 it was too small to be that good
@bug.got
1 in the net! {n} of them so far!
1 gotcha! you're my number {n}!
1 bug catcher, level {n}!
1 {n}! I need a bigger list!
1 hello, number {n}! you ran so well!
1 HA! {n} bugs! I'm unstoppable!
1 {n} caught! I'm writing it down!
1 that makes {n}! they should make me sheriff!
1 {n}! and this one was the fastest!
1 got him! look at his little face! number {n}!
1 number {n}! come on, wave to everybody!
1 {n} bugs and I still love it!
1 the net works! {n} times now!
1 you're number {n}! that's a good number!
1 {n} times brave! {n} times quick!
1 caught you! that's {n} for the crab!
1 {n}! I'm the best at this in my whole house!
1 ta-da! bug {n}, alive and grumpy!
1 {n} bugs, zero bites!
1 number {n} has very pretty legs!
1 {n} so far! where do you all come from?
1 up high, everybody! this is bug {n}!
2 there. number {n}. now hold still
2 {n}. I count them so I don't count sheep
2 ha. got you. you're number {n}
2 {n} bugs. not one said thank you
2 number {n}. you were quick. I was patient
2 that's {n}. this place needs a screen door
2 {n}. my arm knows the way by now
2 caught. {n} in my career. it's a long career
2 bug {n}. I'm sure we've met before
2 {n} down. some more to go. probably all
2 you fought well, number {n}
2 yes. {n}. I'd frame it, but it wiggles
2 number {n}, and still no pay
2 {n}. they keep sending smaller ones
2 I'm slow, but I'm right on time. {n}
2 there we are. {n}. a round of silence, please
2 {n} bugs. I've earned a chair with a view
2 got it. {n}. I'll tell the others you were huge
2 {n}. somebody should fix the hole they come from
2 bug {n}. ugly. I like it
2 that's number {n}, and I stayed calm
2 the net and I have been busy. {n}
@bug.free
1 there you go! straight ahead, then left!
1 free! go do bug things!
1 tell your mom I was nice!
1 run, little legs, run!
1 no hard feelings! come visit! not too often!
1 you're too pretty for a net!
1 off you go! watch out for the mouse!
1 same time next week?
1 go on! the world is that way!
1 I only wanted to say hello! hello! bye!
1 back to nature! it's over there somewhere!
1 fly! you can't fly? ok, walk!
1 you were a great opponent!
1 bye, buddy! eat your leaves!
1 I don't keep them! I just like to win!
1 one small step for a bug!
1 watch out for Squinty! he naps anywhere!
1 thanks for playing!
1 there he goes! he looked back! did he look back?
1 I'll remember you! you have great legs!
1 catch and release! that's fair play!
1 see? I'm a nice giant!
2 go. before I get attached
2 you're free. tell nobody how easy I am
2 there's the exit. it's everywhere
2 I don't eat bugs. today
2 off with you. somebody must be waiting
2 shoo, shoo. slowly. no need to rush now
2 you can go. your friends stay out, though
2 back to wherever you leak in from
2 live long. live elsewhere
2 one free bug. no returns
2 go on, you've got more legs than time
2 I hold no grudges. I'm too tired
2 that's it. walk away. nice and dignified
2 don't look at me like that. go
2 next time, knock
2 it's a big floor. pick another part of it
2 out you go. stay away from my cookies
2 I'd say be careful, but you clearly are
2 goodbye. you were the most exciting part of my day
2 take care of the family. all nine hundred
2 let's not do this again. see you soon
2 there. everybody gets to be small and free
@find.look
1 there's always something under something!
1 my left foot says left! let's go left!
1 I once found a button here! best day!
1 I bet somebody lost something great!
1 clues! I need clues!
1[floor] this floor has secrets! I can tell!
1[floor] let's go shopping on the floor!
1 one crab's trash is my trophy!
1 finders keepers! first I need a find!
1[floor] is that something? no, that's floor!
1 pirates always hide stuff in flat places!
1 eyes down! shiny things only!
1 slow steps, big eyes!
1 I'll check here! and here! and then here again!
1 my treasure sense is tickling!
1 what did the day drop today?
1 I'm a detective! the case of the missing anything!
1 if I were a gold coin, where would I roll?
1[floor] nobody ever looks down here! that's why I do!
1 X marks the spot! where's the X?
1[corner] I've got a good feeling about this corner!
1 look for the glitter, follow the glitter!
2 I'm not cleaning. I'm looking. big difference
2[floor] the floor takes everything. sometimes it gives back
2 let me see what fell out of the day
2 somebody loses it, I find it, nobody asks
2 dust. dust. a very round dust
2 I had a sock once. it could be anywhere
2 slow walk, low eyes. it's a hobby
2 good things lie around. I should know
2 I'm looking for nothing in particular. it's here somewhere
2 if it's shiny, it's mine. if it's sticky, it's yours
2 hm. no. hm. no. hm
2 my eyes are half shut and still better than most
2 I'll recognize it when I step on it
2 no hurry. treasure can't run
2[floor] I'm just checking if the floor has news
2 maybe there's a snack that got lonely
2 I found hope once. it was a bottle cap
2[corner] one more corner. then I sit, treasure or not
2 I'm listening for the sound of something expensive
2 there's a story under every crumb
2 you'd be surprised what people drop. mostly crumbs
2 I look down a lot. it finally pays
@find.see
1 stop! back! what was that?
1 it winked at me! something winked!
1 a sparkle! nobody else saw it! I saw it!
1 is it gold? is it a spoon? I love spoons!
1 that's not dust! dust doesn't do that!
1 over there! run before it changes its mind!
1 jackpot! maybe! let's see!
1 my treasure sense was right!
1 whoa! glitter at two o'clock!
1 ooh ooh ooh! what is it? what is it?
1 it's calling me! it says shiny!
1 don't move, sparkle, I'm coming!
1 I knew it! I knew the floor was hiding something!
1 it's small and it shines! my favorite kind!
1 there's a tiny sun lying on the floor!
1 somebody lost a twinkle!
1 look look look! over there! look!
1 this is it! this is the big one!
1 I saw it first! nobody touch it!
1 a flash! in the wild!
1 please be a treasure, please be a treasure!
1 finally! something that's not floor!
2 hold on. that's not a crumb
2 something over there is trying to get noticed
2 a glint. I've been wrong before. let's see
2 well, hello, shiny
2 that's new. the floor is usually just floor
2 somebody lost it. I found it. works for me
2 it glitters. it could be foil. I love foil
2 my eye caught something. I'll let the rest catch up
2 a light where no light should be. suspicious. nice
2 oh? oh. OH
2 if that's a bottle cap again, I'm still happy
2 something's shining, and it isn't me
2 don't get excited. I'm getting excited
2 it's either treasure or a very proud screw
2 I'd run, but it isn't going anywhere. ok, I'll run
2 there. I said I'd know it when I see it
2 a sparkle. at my age
2 it twinkled. on purpose, I think
2 I wasn't looking. that's when you find things
2 that's worth getting up for. I'm up. good
2 finders keepers. I'm about to be both
2 now what are you doing all the way out here
";
}
