// Clawd the desktop pet: the words that belong to the message box of the Claude app, when he is up on it.
// How a line is written: top of clawd_pet_talk.cs. Every one is said at the moment it is true.
//   bar.up       he has just climbed onto it                       bar.sit      he sits on it and looks down into it
//   bar.sent     the owner wrote in it and Claude has started to work  bar.wait     he drums on it while Claude works
//   bar.grows    the box got taller under him                      bar.drops    it got smaller again, he dropped with it
//   bar.knock    he knocks on it          bar.knock2   nobody answered          bar.balance  he walks along the edge
//   bar.bonk     he jumped against it from below
static partial class Voice {
  const string BAR = @"
@bar.up
1 made it onto your chat bar!
1 hi, I'm on your chat bar
1 look how wide it is up here
1 this box is a great bench
1 I climbed your message box!
1 nobody told me about this shelf
1 ta-da, on the message box
1 solid as a rock, this box
1 can I stay up here a bit?
1 so round at the corners!
1 this is where the words go in
1 I found the best bench on this page
1d10 my bench!
1d30 I missed this shelf
1 hello from the top of your chat!
1 I'm up! nobody helped me!
1 best seat for watching you think!
1 excuse me, is this box taken?
1 wow! words live right below me!
1 top floor! chat box! everybody out!
1 one jump and I'm in the front row!
1 this box and me, we belong together!
1 I'm the star on top of the box!
1 I checked! this box can carry a crab!
1 up here I'm almost a giant!
1 reserved for crabs! I just decided that!
1 look, #me! a crab on a box!
2 a proper shelf, finally
2 this one is mine
2 don't mind me, just visiting
2 good, it holds me
2 well built, this box
2 a little narrow, but I like it
2 I'll keep your chat box company
2 you have a nice message box
2 quite a view over the page
2 one small climb for a crab
2 no splinters, very good
2 rounded corners, how fancy
2d10 my shelf is still here
2d30 back in the office
2 shelf, sweet shelf
2 I was told there'd be snacks up here
2 not bad. I'd give it four stars
2 first row, no ticket. nice
2 up here at last. my legs complained
2 nice and quiet up here. perfect
2 this edge and I understand each other
2 I'll stay until someone objects
2 is this the waiting room for Claude?
2 smooth surface. somebody cares
2 I just came for the view
2 oh good, nobody took my place
2 box inspected. box approved
@bar.sit
1 what are we asking today?
1 can I ask something too?
1 ask it about crabs
1 my feet are dangling over your box
1 this is a good seat
1 I won't press any buttons
1 do you think it likes crabs?
1 tell Claude I said hi
1 so this is where you talk to Claude
1 is Claude in there?
1 what should we build next?
1 I'm just your crab on the shelf
1 ask it how old crabs get
1 ask it if it can see me!
1 I dangle, you type! good team!
1 when you type down there, it tickles!
1 can Claude do a handstand? ask it!
1 you write, I guard the box! deal?
1 what's the longest word you know? try it!
1 my legs are in your chat! sorry!
1 I'd ask it for a hat! a big one!
1 if I fell in, would Claude find me?
1 ask it who's cuter! no, wait! don't!
1 this box smells like ideas!
1 I want to write something too! one letter!
1 you ask good questions! I can tell!
2 type softly, please
2 you could ask for a recipe
2 I'm not reading, just looking
2 say hello to Claude from me
2 a good place to think
2 no rush, I have time
2 my legs fit here nicely
2 best behavior, I promise
2 this edge is just my size
2 I'd ask for cookies
2 take your time, I'm comfy
2 ask it something hard
2 I'll sit right here, very quietly
2 the cozy end of the internet
2 I could watch this box for hours
2 don't hurry. the box isn't going anywhere
2 one of us types. one of us dangles
2 think of me as a paperweight
2 if you're stuck, ask about naps
2 I keep the edge warm for you
2 a crab on a box. very official
2 ask it where all the socks go
2 you think. I'll swing my legs
2 I'd help, but my paws are short
2 whatever you ask, say it nicely
2 it's warmer near the good questions
@bar.sent
1 sent!
1 off it goes!
1 now it's thinking
1 run, little message!
1 whoosh, gone!
1 Claude is on it!
1 it left right under my feet
1 and now we wait, right?
1 good luck in there, Claude
1 message launched! ten out of ten!
1 fly, words, fly!
1 zoom! straight to Claude!
1 and it's off! what a start!
1 special delivery for Claude!
1 that one had speed!
1 oh! I felt that one leave!
1 good question! I think! I didn't look!
1 Claude caught it! I'm sure!
1 there it went! I waved! did you wave?
1 mail's gone! now the fun part!
1 ready, set, think!
1 wow, that was a fast one!
1 next stop: Claude!
1 you pressed it! it's happening!
1 another one for the big brain!
2 there it goes
2 did you say please?
2 now we wait
2 good, it's working
2 Claude has it now
2 off to work, Claude
2 message away
2 let it think
2 I'll watch the box, you rest
2 delivered. no stamp needed
2 and so it begins
2 well asked, I'm sure
2 gone. can't take it back now
2 it's in good hands. well, no hands
2 Claude is reading. quiet, please
2 let's see what it makes of that
2 that should keep it busy
2 wheels are turning down there
2 you did your part. now sit back
2 another hour, another message
2 it went through. I felt a draft
2 one message closer to dinner
2 I'd send a cookie with it
2 it has the question. we have time
2 received, says the box
@bar.wait
1 come on, Claude
1 it's thinking, I can tell
1 is it done yet?
1 da dum, da dum, da dum
1 any second now, I feel it
1 it thinks longer than I do
1 here's some waiting music
1 I'm drumming for Claude
1 is it thinking or making lunch?
1 I've drummed three songs already!
1 slow and good! like soup!
1 nearly! probably! maybe!
1 I'm GREAT at waiting! look at me wait!
1 it's building something big, I can feel it!
1 if I drum faster, does it think faster?
1 hey Claude! no pressure! but hey!
1 waiting is just sitting with a reason!
1 let's guess what it says! I say yes!
1 shh! genius at work! and me!
1 my paws know this song by heart!
1 I'd help it, but where's the door?
1 it's thinking so hard, the box is warm!
1 one more drum solo and it's done!
1 the longer it takes, the better it gets!
1 do you think it takes naps in there?
2 take your time, Claude
2 we're waiting
2 still thinking
2 no hurry, I have rhythm
2 good work needs a while
2 a drum roll for Claude
2 patience, patience
2 it's busy, so am I
2 a good answer is never early
2 I've grown old up here
2 it's reading the question twice. sensible
2 let it cook
2 my paws are bored. I'm not
2 I've waited longer for worse
2 tap, tap, tap. nothing yet
2 someone down there works harder than me
2 no rush. I brought no plans
2 thinking takes as long as it takes
2 you rest. I'll keep the rhythm
2 this is the quiet before the answer
2 I drum, therefore I wait
2 it must be a good question
2 slow is another word for careful
2 waiting suits me. I'm built for it
2 if it needs me, I'm up here
@bar.grows
1 going up!
1 whoa, an elevator!
1 keep going, I like the view
1 up we go, box and all!
1 higher and higher!
1 the box is growing!
1 hey, it lifts me up!
1 is there a roof up there?
1 whoa! new floor! who ordered that?
1 you write and I RISE!
1 look, #me! I'm taller than before!
1 more words! I want to touch the top!
1 I'm being delivered upstairs!
1 every line, one step higher! I love it!
1 free ride! don't stop writing!
1 the ground is moving! the good way!
1 what a long message! what a great view!
1 I didn't even have to climb!
1 is that a novel? keep going!
1 up, up and up! thank you, words!
1 this box eats letters and grows!
1 lift off! three, two, one! too late!
1 next floor: hats and snacks!
1 wheee, the words are pushing me!
1 bigger box, bigger crab!
2 there's a lot in there now
2 careful, crab on top
2 hey, I'm going up
2 oh, another floor
2 a smooth ride, thank you
2 up it goes, me included
2 tall box, good view
2 nobody asked me about this
2 mind the crab while you type
2 I see. we're building upward
2 that's one long thought you have there
2 slower, please. I get dizzy
2 a message with an upper floor
2 going up. I only wanted to sit
2 so many words. I feel supported
2 another line, another inch
2 I've been promoted
2 you have a lot to say. good
2 at this rate I'll need a sweater
2 the floor is rising. I stay calm
2 your words carry me. really
2 keep it short. or don't, I'm comfy
2 this is how mountains start
2 I'll wave when I reach the top
2 oh. a view. how nice of you
@bar.drops
1 back down we go!
1 and down again
1 that was a bumpy landing
1 hey, where did my tower go?
1 who let the air out?
1 my tummy stayed up there
1 that was a short trip
1 that tickled my tummy
1 whoops! who took the stairs away?
1 down! down! and stop!
1 that's my floor! thank you!
1 where did all the words go?
1 my tower! it was such a nice tower!
1 wheee! can we do that again?
1 I was tall! for one minute!
1 the box lost some air!
1 a soft landing! almost!
1 back to normal! that was quick!
1 elevator going down! with me on it!
1 hey! I was using that height!
1 it shrunk! did you wash it too hot?
1 that was a very small roller coaster!
1 I blinked and the floor was gone!
1 down again! my legs are still up there!
1 okay! flat is nice too!
2 my stomach, please
2 oof, shorter again
2 less is more, I suppose
2 ground floor again
2 some warning would be nice
2 what goes up comes down
2 small box again
2 I had just settled in
2 easy. there's a crab on this
2 and down. nobody asked me
2 the penthouse didn't last
2 well. it was nice up there
2 shorter box, same crab
2 I've been put back in my place
2 next time ring a bell first
2 a short fall. I've had longer ones
2 the words have left. I stayed
2 gravity. always on time
2 back to sea level
2 lower is cozier anyway
2 I was about to plant a flag
2 so much for my career
2 it let me down. gently
2 all that height, for nothing
2 everything I sit on gets smaller
@bar.knock
1 anyone home in this box?
1 Claude? are you home?
1 knock knock, it's me!
1 hello in there!
1 can you hear me, box?
1 knock knock! is this a good moment?
1 open up! it's your favorite crab!
1 Claude! can you come out and play?
1 three knocks! that means it's ME!
1 is somebody in there? blink twice!
1 pizza delivery! okay, no pizza! just me!
1 Claude! I have a question! a tiny one!
1 testing, testing! is this box on?
1 hey Claude, do you have a window?
1 let me in! or come out! both work!
1 guess who! it has four legs!
1 housekeeping!
1 Claude, can I borrow some thinking?
1 echo! echo! echo!
1 anybody? somebody? a very small robot?
1 I'm not selling anything! promise!
1 I just want to see what's inside!
1 sorry to bother you! are you busy?
1 knock knock! now you ask who's there!
1 wake up, box! it's crab o'clock!
2 knock knock
2 Claude? one cookie, please
2 excuse me, is Claude in?
2 it's me, about the cookies
2 just checking if it's hollow
2 hello. I'm the one upstairs
2 pardon me. do you give autographs?
2 I'll only take a minute of your time
2 room service
2 Claude, your crab is here
2 is this the right door?
2 anyone in? I can come back
2 delivery. one crab, slightly used
2 I hear you know things. where are my cookies
2 I'm your neighbor from the top floor
2 open up. or don't. no pressure
2 a quick survey about naps
2 I knocked politely. three times
2 knock knock. it's not a joke this time
2 is it warm in there? asking for later
2 don't get up. I just wanted to knock
2 solid sound. good walls
2 I'd like to speak to whoever's thinking
2 do you need anything from outside?
2 shh. I'm listening for thoughts
@bar.knock2
1 no answer
1 it must be thinking
1 maybe it's shy
1 I'll knock louder next time
1 it only talks to you
1 nobody! or somebody very, very quiet!
1 Claude's out! or hiding! or both!
1 okay! I'll come back with cookies!
1 no answer is also an answer! is it?
1 maybe it's wearing headphones!
1 I heard something! no, that was my tummy!
1 it didn't open! maybe it's a window!
1 rude! or busy! let's say busy!
1 I'd leave a note, but I can't write!
1 did you hear a yes? me neither!
1 it's empty! or it's shy!
1 hm! should I try the other side?
1 wrong box? there's only one box!
1 silence! the box wins this round!
1 I'll try again when it's less quiet!
1 next time I'll ring! is there a bell?
1 maybe it only opens for typing!
1 nobody home, but the lights are on!
1 knocking doesn't work! writing does! unfair!
1 well! I still like this box!
1 come on! not even a tiny beep?
2 nobody home
2 I'll try again later
2 not even an echo
2 probably at lunch
2 fine, I'll write a letter
2 no answer. I respect that
2 out. or pretending. I do that too
2 they never answer. still polite to ask
2 thinking too hard to hear me
2 I'll put it down as a maybe
2 quiet in there. I'm almost jealous
2 no one. more cookies for me
2 the doorbell must be broken
2 I didn't want anything anyway
2 busy. I'll knock softer next time
2 that's the sound of deep thought
2 I've been ignored by better boxes
2 no reply. very professional
2 perhaps I knocked in crab
2 fine. I'll talk to myself. good listener
2 a closed box keeps its secrets
2 it heard me. I can tell
2 well, I tried. back to sitting
2 maybe it's asleep. lucky box
2 no one opens for crabs anymore
2 the silent type. I like that
@bar.balance
1 look, no wobble!
1 ta-da, no hands!
1 one foot, then the other
1 I'm a tightrope crab!
1 arms out, eyes ahead
1 don't look down! okay, I looked!
1 is somebody filming this?
1 left, right, don't sneeze!
1 the circus called! I said maybe!
1 one crab, one edge, a little fear!
1 I'm doing it! I'm really doing it!
1 is there music? there should be music!
1 the trick is to think of cheese!
1 nobody cough now!
1 whoa! no! fine! still up!
1 four feet on one line! that's talent!
1 my arms are my wings! sort of!
1 look! like a cat! but better!
1 straight ahead! like a real acrobat!
1 halfway! I think! I'm not looking!
1 this edge is thinner than my plan!
1 if I fall, it was on purpose!
1 quiet! the artist is walking!
1 careful! careful! this is SO exciting!
1 somebody clap when I reach the end!
2 steady, steady
2 this is higher than it looks
2 slow is safe
2 a crab goes sideways, watch
2 one wrong step and I'm downstairs
2 one foot at a time. no rush
2 I wouldn't call it brave. just slow
2 the floor looks far. it always does
2 balance is mostly not falling
2 please don't breathe near me
2 I'm a crab of many talents. two, maybe
2 so far, so good. so narrow
2 don't talk to me. I'm concentrating
2 like a cat. a wide, careful cat
2 the middle is the exciting part
2 arms out. dignity in
2 just a short walk along the abyss
2 if you hear a thud, that's me
2 I'd wave, but I need both arms
2 every step is a small decision
2 no net, no rush, no problem
2 I practiced on the floor. it was easier
2 wobbling is part of the plan
2 a straight line. harder than it sounds
2 easy does it. easy always does it
@bar.bonk
1 ow! who put that there?
1 ouch, low ceiling!
1 my head found the box
1 I meant to go around it
1 bonk! who puts a box up here?
1 ow! that box came out of nowhere!
1 my head says hello to your chat!
1 hey! the sky is solid here!
1 I found the underside! with my face!
1 that was the box! it won!
1 ouch! somebody should paint that yellow!
1 up is closed! who closed up?
1 I jumped! the box said no!
1 ow ow ow! but I'm fine! but ow!
1 note to me: look up, THEN jump!
1 one more bump for my collection!
1 was that a knock? no! that was me!
1 box one, crab zero!
1 I see stars! and a chat box!
1 it didn't move at all! unfair!
1 I thought I'd fit! I didn't fit!
1 this is not the way up!
1 that's one hard box! ouch!
1 okay! new plan! go AROUND the box!
1 did the box feel that? I did!
2 ow, my head
2 that box is solid
2 I forgot about the box
2 next time I use the stairs
2 ow. a box. of course
2 I've found the wrong side of it
2 bonk. thank you, box
2 it wasn't in my head. now it is
2 from below it's much harder
2 low ceilings. this neighborhood has changed
2 I should wear a helmet. always
2 that's a bump with a message
2 ouch. good quality, that box
2 straight up isn't always the answer
2 I meant to say hello. I said bonk
2 solid work, whoever made this
2 the box is fine. thanks for asking
2 I aimed for above. I got below
2 noted. boxes have bottoms
2 that's one way to check a ceiling
2 every jump teaches me something. ow
2 I just lost a fight with a box
2 ask before you build above a crab
2 let's never speak of this. ow
2 I'll be down here for a while, then
";
}
