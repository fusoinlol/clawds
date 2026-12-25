// Clawd the desktop pet: lines with a name in them. 1 = Peepers (tall eyes) talks to Squinty, all joy; 2 = Squinty (>
// < eyes) talks to Peepers, dry and short.
// How often one of these may come: clawd_pet_names.cs. How a line is written: top of clawd_pet_talk.cs.
static partial class Voice {
  const string NAMES1 = @"
@click
1[intro]:proud Peepers, reporting for poke!
1[intro]:star hi! I'm Peepers!
2[intro]:nod Squinty. since you ask
2[intro]:sigh Squinty. with a q
@hi.day
1[intro] hello! I'm Peepers! these are my eyes!
2[intro] I'm Squinty. I'll be sitting
@hi.evening
1[intro] good evening! Peepers here!
2[intro] evening. Squinty. where's the soft bit?
@hi.morning
1[intro] good morning! Peepers is up!
2[intro] morning. it's Squinty. be gentle
@invite.call
1 Squinty! on foot! now!
1 Squinty! I saved you a pixel!
1 Squinty! come up, it's glowing up here!
2 Peepers. up here. bring nothing
2 Peepers. it's too quiet. fix it
2 Peepers. I'm not lonely. come anyway
@up.second
1 Squinty! I came as fast as I could!
1 surprise, Squinty! it's all of me!
2 Peepers. scoot
2 I'm here, Peepers. lower the volume
@see.off
1 bye, Squinty! wave to the grass!
1 careful, Squinty! the ground is down there!
2 mind the edge, Peepers. it's an edge
2 goodbye, Peepers. ah. silence
@bye.wave
1 see you, Squinty! I'll guard your spot!
1 sleep well down there, Squinty!
2 bye, Peepers. walk, don't bounce
2 there he goes. bye, Peepers
@did.sleep
1 shh! Squinty's out cold down there!
1 good night, Squinty! I'm whispering!
2 Peepers is asleep. write it down
@did.waves
1 Squinty waved! at me! did you see?
2 yes, Peepers. I see you. arm down
2 hello, Peepers. same as before
@did.dance
1 go, Squinty, go! he's got moves!
2 Peepers is dancing. nobody asked
@talk.hello
1 Squinty! news! well, almost news!
1 hello, Squinty! is this side taken?
2 Peepers. I came to sit near you. that's all
@talk.ask
1 Squinty? are you busy or just square?
2 Peepers. question. it's a short one
@talk.ok
1 for you, Squinty? always!
2 sit, Peepers. inside voice
@talk.back
1 so, Squinty, where was I? everywhere!
2 Peepers. you were saying. sadly
@talk.bye
1 good talk, Squinty! top three!
2 that's enough words, Peepers
@far.call
1 SQUINTY! can you hear me from here?
1 Squinty! wave if you're awake!
2 Peepers. too far to walk. shout
2 PEEPERS. that was my loud voice
@far.answer
1 I hear you, Squinty! every word! what?
2 what, Peepers
2 I'm right here, Peepers. unfortunately
@jealous
1[both]:tap Squinty's had nine! I counted!
1[both]:point Squinty again? ok! then me!
2[both]:sigh Peepers. of course it's Peepers
2[both]:look sure. Peepers. as always
@throws.lots
1 Squinty says I count as weather now!
2 throw Peepers. he likes it
@hug.ask
1 Squinty! hold still! this is a hug!
2 Peepers. arms. three seconds
@hug.after
1 Squinty, you're a pillow with feet!
2 thank you, Peepers. tell nobody
@hi5.ask
1 Squinty! paw! up! now!
2 Peepers. paw. once
@hi5.miss
1 Squinty, that was my eye!
2 you missed, Peepers. how
@dance2.break
1 don't stop, Squinty! the feet were winning!
2 Peepers. my knees. I don't have knees
@snow.start
1 Squinty! this one has your name on it!
2 Peepers. no
2 put it down, Peepers. put it down
@snow.hit
1 Squinty! right in the giggle!
2 Peepers. that went inside me
@snow.miss
1 ha! too slow, Squinty!
2 you throw like you walk, Peepers
@race.lose
1 Squinty won! Squinty can run?!
2 fine, Peepers. you may have the finish line
@race.win
1 come on, Squinty, you were nearly here!
2 look behind you, Peepers. no. in front
@frog.start
1 make yourself flat, Squinty! flatter!
2 stay down, Peepers. I only jump once
@tug.pull
1 you're strong, Squinty! were you always?
2 let go, Peepers. let go
@tug.win
1 sorry, Squinty! are you flat?
2 down you go, Peepers
@piggy.ask
1 Squinty! may I be tall for a minute?
2 Peepers. kneel. taxi
@piggy.go
1 hold on, Squinty! this is the fast bit!
2 slower, Peepers. slower than that
@carry.ask
1 Squinty, you be the horse!
2 carry me home, Peepers. I'm done
@carry.ok
1 climb on, Squinty! last stop, grass!
2 up, Peepers. no kicking
@hide.found
1 found you, Squinty! your eyes stick out! no, wait!
2 I see you, Peepers. everyone sees you
@hide.no
1 Squinty? are you a wall now?
2 Peepers. it's been an hour. I assume
@gift.here
1 Squinty! close your eyes! oh. they are!
2 Peepers. here. don't make a thing of it
@gift.thanks
1 Squinty! you do like me!
2 it's nice, Peepers. put that on record
@pass.lost
1 you get it, Squinty! you're rounder!
2 go fetch, Peepers
@pass.good
1 Squinty! that was beautiful!
2 not bad, Peepers. don't smile at me
@idle
1[both]:point Squinty's doing his face again
1[otherasleep]:whisper Squinty's dreaming of soup. look
1[late,both]:whisper Squinty, are you up? me too!
2[both]:sigh Peepers is thinking. I can hear it
2[both]:roll Peepers hasn't blinked since lunch
2[otherasleep]:whisper Peepers sleeps with his arms up. of course
2[late,both]:whisper Peepers. bed. it's a number with an A
2[alone]:look it's quiet without Peepers. hm. too quiet
1[alone]:think Squinty would hate this! I miss him
@@names1[both,intro]
1:wave I'm Peepers, he's Squinty!
2:nod he tells everyone
1:laugh because it's TRUE!
@@names2[both,intro]
2:look the loud one is Peepers
1:star and he's the soft one!
2:sigh I'm not soft
1:whisper he's so soft
@@names3[both,intro]
1:tilt who picked Peepers for me?
2:look it's the eyes
1:proud and yours?
2:nod also the eyes
@@names4[both]
1:star Squinty! what are you looking at?
2:nod nobody knows
@@names5[both]
2 Peepers
1:star yes?!
2:nod nothing. checking
@@names6[both,late]
1:whisper Squinty! are you asleep?
2:whisper yes
1:whisper ok! good night!
";
}
