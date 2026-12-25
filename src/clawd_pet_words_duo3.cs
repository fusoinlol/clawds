// Clawd the desktop pet: what the two of them say when they pass a ball, play hide and seek and give each other presents (the acts:
// clawd_pet_duo2.cs, the first lines of each group: clawd_pet_duolines.cs). How a line is written: top of clawd_pet_talk.cs.
// What one can see when it is said:
//   pass.rest = one keeps his foot on the ball and gets his breath back. pass.bonk = the ball has hit his head. pass.lost = it rolled
//   where nobody can reach it, that is the end. pass.end = {n} passes in all.
//   hide.start = he says it, then he closes his eyes and counts to five or more. hide.ready = eyes open. hide.no = he looks at a
//   place where nobody is. hide.found = he knocks at the little house. hide.how = the other one says it when he comes out of the house.
//   gift.here = a present held up over his head. gift.guess = the other one shakes it and holds his ear to it. gift.open = the giver,
//   after the last guess. gift.thanks = with the treasure in his paws, a hug comes next.
static partial class Voice {
  const string DUOW3 = @"
@pass.start
1 kick it here! I'm open!
1 no hands! only feet! ready?
1 let's see how many we can do!
1 one ball, two stars!
1 first rule: don't drop it! second rule: run!
1 pass, pass, pass! let's go!
1 don't let it sleep! keep it rolling!
1 you there, me here, ball in between!
1 my foot is ready! is yours?
1 warm-up time! gentle ones first!
1 here comes a ball! and here come I!
1 soccer! the one with the feet!
1 you pass to me, I pass to you, forever!
1 catch with your feet!
1 I want twenty in a row!
1 ready, Squinty? no big kicks! ok, some!
1 ball time! best time!
1 the ball goes where we want! mostly!
1 let's be a team! the whole team!
1 careful, I have a strong left!
1 one touch! like the pros!
1 to me, to you, to me, to you!
2 kick it to me. don't make me run
2 I'll stand here. the ball can travel
2 a ball game for people who like standing
2 pass it low. I'm low
2 soft kicks. it's a friend, not an enemy
2 I'll be the wall that kicks back
2 one foot is enough for this
2 you kick, I think, then I kick
2 nothing wild. I just ate
2 to me, please. exactly to me
2 let's roll a ball and say little
2 I pass once, you pass once. very fair
2 if it goes far, you get it
2 my foot is awake. the rest isn't
2 aim for my foot. it's the one waiting
2 no goals, no yelling. perfect sport
2 send it over. I've got time
2 back and forth. like a good argument
2 I kick like I talk. short
2 use your long legs for the far ones
2 ok. ball. me. go
2 I'll play. standing up is my warm-up
@pass.rest
1 hold the ball! I'm holding the ball!
1 break! the ball is hot!
1 one second! I need new air!
1 stop! foot on the ball! rest!
1 wait! my legs are laughing!
1 phew! passing is harder than running!
1 water break! pretend water!
1 pause! my kicking foot is hungry!
1 hold on! I'm counting in my head!
1 puff! the ball never gets tired!
1 time out! good ball! stay!
1 one moment! my leg is buzzing!
1 the ball wants a rest! I can tell!
1 breathe, Squinty! breathe!
1 nobody touch it! five seconds!
1 wow! I need a new leg!
1 I could go on forever! after this break!
1 just catching my breath! got it! no! got it!
1 stop the clock! is there a clock?
1 half a minute! then the wild ones!
1 sit, ball! sit! good boy!
1 we're so good I need a breather!
2 foot on the ball. everyone relax
2 stop. I need to remember how to breathe
2 wait. my foot wants to sit
2 pause. I was nearly having fun
2 the ball stays here until I'm ready
2 I've got the ball. and no plans
2 a short rest. define short
2 hold it. my leg is thinking
2 time for nothing. my favorite part
2 easy. nobody's paying us
2 one breath. two. let's say nine
2 I'm parking the ball
2 snack break. no snacks. sad break
2 my foot asked for a minute
2 we've earned this. I have
2 who put so much air in this game
2 quiet. I'm talking to my knee
2 wait. let me enjoy not running
2 the game is paused. so am I
2 the ball and I are having a moment
2 slow down. the ball has feelings. so do I
2 my kicking license ran out. one second
@pass.bonk
1 hey! my head isn't a goal!
1 ooh, stars! pretty!
1 bonk! that was on purpose! mine!
1 did you see that? with my face!
1 my brain says ding!
1 ow! good pass! wrong end!
1 the ball likes me!
1 wow! straight on the thinker!
1 one point for my forehead!
1 I caught it! with my head!
1 that's using your head! get it?
1 dong! like a bell!
1 ouch! but did it look cool?
1 careful! I'm full of ideas!
1 again! no! not again!
1 boing! and I'm awake!
1 I'll keep that ball in mind!
1 next time lower! much lower!
1 what day is it? fun day!
1 that woke up all my thoughts!
1 it bounced off! I'm made of rubber!
1 a bump! now I'm even taller!
2 ow. that's where I keep the recipes
2 lovely. my head was empty anyway
2 my face stopped it. you're welcome
2 I said low
2 well. the ball knows me now
2 who kicks like that. oh. you
2 bonk. I heard the sea
2 thank you. I was too comfortable
2 a pass to the brain. new
2 and this is why I hate sports
2 I saw it coming. I just didn't care
2 direct hit. put it in the report
2 my thoughts are in a new order now
2 is the ball hurt? good. I am
2 nice aim. if that was the aim
2 ow. now I'm hungry and flat
2 heads are for hats
2 the ball bounced. I didn't
2 next time shout. or kick better
2 I'm fine. who are you. kidding
2 that's one way to wake me
2 I should play this with a helmet
@pass.lost
1 it rolled away! bye, ball!
1 no! we were doing so well!
1 my leg isn't that long!
1 the ball ran away from home!
1 aw! it's over there now!
1 who kicked it so far? was it me?
1 stop, ball! stop! it doesn't listen!
1 and it's gone! good game though!
1 the ball wins today!
1 it has a mind of its own!
1 goodbye, round friend!
1 out! is that out? that's out!
1 well, that was one kick too many!
1 it's free! run, little ball, run!
1 nooo! our beautiful row!
1 I stretched! it wasn't enough!
1 even I can't catch that one!
1 oh well! balls roll! that's their job!
1 next time we tie a string to it!
1 it didn't say goodbye!
1 it just wanted to see the world!
1 I looked away for one second!
2 and there goes the ball. of course
2 I'm not going after it
2 it's over there. I'm over here. the end
2 the ball has had enough of us
2 too far. my legs and I discussed it
2 well. it was a good ball
2 gone. let's call it a draw
2 somebody kicked too hard. not naming you
2 that's what balls do. they leave
2 it rolled. I watched. game over
2 let it have its freedom
2 we had something. then it rolled away
2 if it wants to come back, it knows where
2 that's the ball's problem now
2 nice. I can stop pretending to run
2 it went where it's quiet. smart ball
2 no ball, no game, no complaints
2 gone. it was a good ball
2 and that's why I prefer cards
2 bye, ball. be good
2 we lost the ball. we still have us. hm
2 I stretched one leg. that was my best
@pass.end
1 {n} passes! sign my foot!
1 count with me! {n}! wow!
1 {n} passes and nobody used their hands!
1 a team of two! the best size!
1 that ball went {n} miles! nearly!
1 {n}! that's a lot of friendship!
1 good job, feet! all eight!
1 {n} passes! my foot wants a vacation!
1 we're magicians with that ball!
1 {n}! the ball is dizzy now!
1 next time we do a hundred!
1 {n}! I'd buy a ticket for us!
1 what a rally! is it called a rally?
1 the ball loves us! {n} times!
1 we never said sorry once! good passing!
1 {n} and still friends!
1 somebody put us on a cereal box!
1 {n}! beat that, everybody!
1 perfect feet! yours and mine!
1 smooth! like butter with a ball!
1 let's tell everyone it was a thousand!
1 {n}! my foot can count that far now!
2 {n} passes. nobody cried
2 {n}. I counted the ones I liked
2 good. the ball can rest. so can I
2 {n} times back and forth. like a swing
2 we make a good machine. a slow one
2 {n}. my foot has a story now
2 that's more exercise than I agreed to
2 {n} passes. zero speeches. perfect
2 you kick straight. I respect that
2 {n}. not a world record. but nice
2 my standing was excellent today
2 {n} passes. about one cookie each
2 the ball came back every time. loyal
2 {n}. that's enough teamwork for a week
2 well played. by the ball
2 I barely moved. that's real skill
2 {n} passes. I'd call that a friendship
2 good game. my knee wants to go home
2 I only complained twice
2 {n}. put the ball to bed
2 we're a good pair. of feet
2 {n} passes. that's a conversation for us
@hide.start
1 run, Squinty! I'm closing my eyes!
1 find a good place! I always win!
1 hide! I won't look! not even a bit!
1 I'm the seeker! shiver and shake!
1 go, go, go! I count to five!
1 hide well! I have big eyes!
1 my eyes are shut! super shut!
1 one of us disappears now! not me!
1 find the best spot in the world!
1 you're it! no, I'm it! hide!
1 I'll count slowly! ready? not yet! run!
1 hide and seek! the king of games!
1 off you go! tiptoes!
1 hide before I get to five!
1 I'll find you! I find everything!
1 close eyes! open ears! go!
1 be invisible! ready?
1 the great search is about to start!
1 quick, hide! I'm so curious already!
1 don't tell me where! don't!
1 no hiding behind me this time!
1 I'll sing the numbers so you hear me!
2 go hide. I'll close my eyes. finally
2 you hide, I rest my eyes. good deal
2 hide well. take an hour
2 I count to five. that's all the numbers I like
2 vanish, tall one
2 hide somewhere near. I don't walk far
2 find a corner and be quiet in it
2 my eyes are closing. it may take a while
2 hide. and no giggling. you giggle
2 go on. disappear. nicely
2 try to be smaller than you are
2 hide and seek. mostly seek. mostly me
2 I'll pretend I don't hear you walking
2 I'll look for you. probably
2 make it easy. I'm not ambitious
2 hide where there are snacks. a hint
2 eyes shut. don't wake me
2 you've got five seconds and long legs
2 go. the quieter, the better
2 if I fall asleep, you win
2 hide well. I'm in no hurry
2 off you go. I'll be here, not looking
@hide.ready
1 five! I'm coming to get you!
1 eyes open! here comes trouble!
1 where is he? where, where?
1 the hunt is on!
1 I'm looking now! be very quiet!
1 no more time! stay where you are!
1 detective Clawd is on the case!
1 somewhere here is a Squinty!
1 big eyes, do your job!
1 no more hiding! well, a bit more!
1 sniff, sniff! I'm on your trail!
1 I bet I know where you are!
1 one, two, I see... nothing! yet!
1 you can hide but you can't giggle!
1 search party of one! let's go!
1 wherever you are, I'm almost there!
1 let the looking begin!
1 I know all the good spots!
1 ok, little mouse! here comes the cat!
1 beep, beep! Clawd radar is on!
1 hold your breath! I'm starting!
1 oh, Squinty! where are youuu?
2 eyes open. sadly. where is he
2 five. that went fast
2 I had a nice rest. now, where are you
2 let's find something tall
2 I'm looking. don't get excited
2 fine. I'll go and search
2 it's quiet. he must be gone
2 ok. if I were loud, where would I be
2 head down. let's find him
2 time to walk around and sigh
2 here I come. at my own speed
2 I'm coming. bring out the snacks
2 I can hear somebody not breathing
2 so. the search for the tall one
2 he can't be far. he's never far
2 two eyes and no hurry
2 the seeker has risen
2 I'll look here first. because I'm here
2 somebody lost a tall one?
2 all right. who's missing. him
2 I'll find you by dinner
2 what a nice nap. oh. right. the game
@hide.no
1 empty! so very empty!
1 no Clawd! only floor!
1 nope! wrong corner!
1 hm! he's good at this!
1 not up there either!
1 just air! lots of air!
1 is that him? no, that's dust!
1 he was here! I can feel it! maybe!
1 come out, come out!
1 nothing! the mystery grows!
1 wrong again! I'm getting closer!
1 I looked twice! still nobody!
1 did he leave the country?
1 cold! brr! colder!
1 he's not behind me, is he? no!
1 hello? just me here!
1 no tracks! clever!
1 I'd hide here! he didn't! weird!
1 one place less to look!
1 not a Squinty in sight!
1 hmm, hmm, hmm! think, eyes!
1 this is the spot! no, it's not!
2 nothing. as expected
2 not here. lucky him
2 empty. like my stomach
2 I looked. it counts
2 no tall one. just quiet. I'll stay a second
2 wrong place. nice place, though
2 not here. could be anywhere. ugh
2 well, that was a guess
2 if I stop looking, will he come out
2 I found nothing. it was well hidden
2 he's good. or I'm slow
2 nobody. even the dust is bored
2 not up, not down. rude
2 this spot is free. I'll remember it
2 no. next
2 I checked. twice. no, once
2 it's very still here. suspicious
2 maybe he went home. smart
2 no luck. no snack either
2 where would I put a tall one
2 not even a shadow
2 too small a place for him. too far for me
@hide.found
1 aha! the house! I knew it!
1 knock, knock! the game is over!
1 there's a Squinty in this house!
1 come out! I can see your eyes!
1 open up! it's me, the winner!
1 I win! you can breathe again!
1 peekaboo! I see you!
1 surprise! I'm at the door!
1 ding dong! found you!
1 that's the best spot! but I'm better!
1 ha! this house is giggling!
1 you're in there! the house wobbled!
1 case closed! come out!
1 hello in there! game over!
1 I always look here last! why?
1 got you, little ghost!
1 my eyes win again!
1 out you come! tag!
1 the search is over! yay!
1 I smelled you! cookies!
1 who's in here? is it you? it's you!
1 tadaa! in the only house there is!
2 knock. you're found. come out
2 of course. the house
2 I see a tall shape. it's you
2 the house is breathing. found you
2 there. can I sit now
2 the door moved. so did I
2 come out. I've walked enough
2 hello, house. give me my friend back
2 found you. that took all my legs
2 your eyes are in the window
2 you're in there. I'm out here. swap?
2 you hide loudly
2 tap tap. game over
2 one tall one. found. slightly used
2 this is my victory knock
2 I'd find you anywhere. there's one house
2 aha. that's my whole aha
2 come out. I brought nothing
2 there you are. I was almost worried
2 got you. no running. please, no running
2 the tall one is in the small house. typical
2 I looked everywhere. twice. nearly
@hide.how
1 no way! how did you do that?
1 I didn't even giggle! once!
1 was it my eyes? it's always my eyes!
1 you're too good at this!
1 I was holding my breath! phew!
1 I was as quiet as a cookie!
1 best hiding place ever! until now!
1 but I was a ghost! a quiet one!
1 did the house tell you?
1 ok! next time I hide on the moon!
1 ha! I heard you walk around! so funny!
1 you looked everywhere else first! haha!
1 I almost sneezed! three times!
1 five more minutes and I'd live there!
1 found! aw! it was so cozy!
1 I could hear you thinking!
1 did I win a little bit?
1 you cheated! no? wow!
1 my heart was so loud! that's it!
1 I waited and waited! yay, you came!
1 again! I know an even better place!
1 I was quiet as a house! in a house!
2 found. good. I was getting comfortable
2 you could have let me sleep
2 I wasn't hiding. I was living
2 it was nice in there. nobody talked
2 was I too visible? in a closed house?
2 next time look slower
2 you found me. I'd hoped for dinner first
2 I picked it for the roof
2 I thought about my life. it's cozy
2 fine. but I won the sitting part
2 I heard you outside. very loud walking
2 did you miss me? be honest
2 too early. I was on my third nap
2 I breathed once. that must have been it
2 you know me too well. annoying
2 I would've come out by myself. in spring
2 well found. can I go back in
2 the perfect place. and you knocked on it
2 it's my house. where else would I be
2 I was one with the wall
2 busted. by you. great
2 I hid for the quiet. it worked, briefly
@gift.here
1 guess who has a present! me! for you!
1 happy you-day, Squinty!
1 here! careful! it's full of surprise!
1 I've been hiding this for days!
1 special! for a special Squinty!
1 close your eyes! no, open them! here!
1 it has a bow! and everything!
1 I picked it myself! with my eyes!
1 you're going to love this!
1 ta-da! a box! with something in it!
1 I couldn't wait any longer! here!
1 this box has your name on it!
1 heavy! but good! catch! no, don't catch!
1 a little something! well, medium something!
1 no reason! just because it's you!
1 it's wrapped! I used so much tape!
1 hold out your paws!
1 oh, what's this? a present? for you?
1 I saw it and thought of you!
1 delivery for my best friend!
1 it didn't fit in my pocket! here!
1 I can't keep a secret! so here it is!
2 for you. I was in a good mood
2 here. before I keep it myself
2 take it. it's heavy and it's yours
2 I don't do speeches. box
2 no reason. it's a box. it's yours
2 somebody left this. it was me
2 there's a bow. don't make a fuss
2 a thing. in paper. for you
2 open it when you're ready. so, now
2 you've been all right lately. here
2 it's the thought that counts. and the box
2 I saved this from myself
2 for the tall one. from the other one
2 I wrapped it in the dark. you'll see
2 hold this. forever. it's yours
2 it's something. I won't say more. box
2 don't thank me yet. look first
2 here. it was either this or nothing
2 I've carried this far enough. yours
2 I hate surprises. you don't. here
2 for you. it's better than it looks
2 it's not soup. I'm sorry
@gift.guess
1 it's a drum! or a very square cookie!
1 it goes clonk! is it a clonk?
1 a puppy? a tiny, quiet puppy?
1 ooh! is it a map?
1 it smells like paper! is it paper?
1 a cake! no? half a cake?
1 it's soft! no, it's hard! it's both!
1 it's a trumpet! please be a trumpet!
1 is it alive? blink twice!
1 a hundred marbles! or one big one!
1 a telescope! for looking at you!
1 is it bigger inside?
1 a jar of stars! is it? is it?
1 it's my size! is it me?
1 it rolled! did you hear? it rolled!
1 wait! I know! I don't know!
1 is it shiny? just say if it's shiny!
1 a kite! folded very small!
1 a sandwich from far away?
1 a second box! I love second boxes!
1 one shoe! no, who gives one shoe?
1 something for my collection?
2 it's light. so not a cake. shame
2 a brick. thank you. a brick
2 socks. it's always socks
2 it rattles. is it broken soup
2 a cheese. don't tell me if not
2 is it a nap in a box
2 something round. a ham?
2 it's a clock. no, clocks are rude
2 a pillow? a very hard pillow?
2 is it noodles. nobody ever gives noodles
2 it smells like you. is it a hug
2 did you wrap a potato
2 is it quiet? I'd like something quiet
2 my guess is a box in a box
2 too small for a couch. almost sad
2 a spoon. every house needs one more
2 I can't tell. my hopes are on pie
2 a book about me? short, then
2 it moved. is it a friend
2 if it's a jar of pickles, I'll cry
2 it's a hat for my other hat
2 I'm shaking it. it's shaking back
@gift.open
1 open it! open it! open it!
1 you'll never guess! open!
1 so cold! like the north pole! just open!
1 no more shaking! open!
1 nope! but I'd love one of those!
1 I'll give you a hint: it's in the box!
1 you're so close! no, you're not! open it!
1 I can't keep it secret! hurry!
1 wrong! wonderful, but wrong!
1 the paper is only the beginning!
1 stop asking! start ripping!
1 pull the bow! pull it!
1 aaah! the waiting! open it!
1 no, no, no! and a bit yes! open!
1 you're worse at this than me! open!
1 it's better than that! open it!
1 go on! it's getting bored in there!
1 one more guess and I'll tell you! no! open!
1 rip it! don't be neat!
1 the best way to find out: open!
1 I'm holding my mouth shut! mmmh!
1 it's yours! you're allowed to look!
2 no. also no. open it
2 you could look. that's the trick
2 the box won't answer you
2 colder. now open it
2 guessing is free. opening is better
2 nice idea. wrong, but nice
2 it has a lid. use it
2 I'm not saying. I'm yawning
2 not even close. go on
2 open. I'd like to see your face
2 if you shake it more, it's two things
2 less shaking, more opening
2 you've got paws. there's a bow. think
2 wrong. open it before I take a nap
2 no. and it's not soup either
2 I forgot what it is. open it
2 patience is over. paper off
2 warm. no. I'm just being nice
2 it's been in there long enough
2 I wrapped it badly so it opens fast
2 go on. nobody's timing you. I am
2 you talk to boxes. they don't talk back
@gift.thanks
1 wow! wow! wow! thank you!
1 how did you know? I never told you!
1 the best present in the whole box!
1 it's perfect! just like you!
1 I'm going to show it to everyone!
1 this goes in my treasure place!
1 you remembered what I like! all things!
1 my heart just grew a size!
1 thank you times a thousand!
1 I don't know what to say! thank you!
1 mine? really mine? yay!
1 nobody ever gave me one of these!
1 come here! thank you! thank you!
1 it's so pretty! look! look!
1 best day! best friend! best thing!
1 you shouldn't have! I'm glad you did!
1 I already love it!
1 this is going on my wall!
1 you're so good at presents!
1 I'll guard it day and night!
1 did you see my face? that's my happy face!
1 thank you, Squinty! you big softie!
2 well. now I have to be nice all week
2 you did that for me. hm
2 it's good. it's really good
2 I don't have words. that's normal. but still
2 this is mine now. forever. thanks
2 I'll pretend I'm not touched
2 thank you, tall one. come here
2 nobody move. I'm having a feeling
2 that's the nicest thing since lunch
2 I like it. it's quiet
2 you thought about me. on purpose
2 I'll put it next to my bed
2 somebody give me a second
2 thanks. you get the bigger cookie today
2 I wasn't ready for this. thank you
2 it's small and it's perfect. like me
2 how did you guess. I told nobody
2 I'd say something. it would be soft
2 I'm keeping the paper too
2 ok. you're my favorite. today
2 it's exactly my kind of thing
2 thank you. I'll be quiet about it. happily
";
}
