// Clawd the desktop pet, the toy box: more about the big green thing with the red button (the first part and its rules:
// clawd_pet_nukelines.cs). Before it goes off nobody says what it is, nobody finds it dangerous, nobody is afraid of it.
static partial class Voice {
  const string NUKE2 = @"
@toy.nuke
1 it's green, it's huge, I'm keeping it!
1 I bet it floats! let's not try today
1 is this the thing for pumping up balloons?
1 it has teeth! no. does it? it could have teeth!
2 so that's what a pickle looks like up close
2 it's got more curves than me. fine
2 this is going to look great next to nothing
2 a big egg. somebody's going to be a mother
@nuke.name
1 I'm good at names. I named my feet
1 let me look at you. turn around. oh, you can't
2 everything heavy gets a name. house rule
2 you're too big to have no name
@nuke.name2
1 say hello to {x}, everybody!
1 it's written all over you: {x}!
2 {x}. there. now you're somebody
2 from today you're {x}. congratulations
@nuke.name3
1 should we bake it a birthday?
1 it smiled! did you see? it smiled!
2 now it's one of us. poor thing
2 good name. solid. like a bench
@nuke.sit
1 I'm the king of the green hill!
1 up here you can smell the taskbar
2 cool on the bottom. I like that in a chair
2 it holds my weight. a rare friend
@nuke.sit2
1 do you think it's hollow? I hope for candy
1 somebody painted it with so much love!
2 I've stopped asking. it's comfortable
2 maybe it's a sculpture. I'm the top part
@nuke.sit.name
1 {x} never says no to anything!
1 I told {x} everything. it can keep a secret
2 {x} is the only one who lets me sit
2 I think {x} is proud of me
@nuke.knock
1 room service! no? ok!
1 pizza for the big green one!
2 excuse me. is this seat taken?
2 I'm listening for the sea
@nuke.knock2
1 there's something ticking! maybe a clock shop!
1 it answered! it said dong!
2 it sounds full. lucky thing
2 good thick walls. I'd move in
@nuke.drum
1 ready? this is called tummy music!
1 left paw, right paw, both paws!
2 I only know the slow beat
2 dum. dum. dum. that's the whole song
2 every bench is a drum if you're bored
@nuke.drum2
1 you can feel it in your feet!
1 the neighbors must LOVE this!
2 not bad for an olive
2 it hums a bit after. nice
2 well played, me. well played, melon
@nuke.measure
1 one paw, two paws, where was I? one paw!
1 stand straight! it's for the newspaper!
2 for the records. somebody has to
2 let's see how much couch this makes
2 don't breathe in. that's cheating
@nuke.measure2
1 a new record! I don't know in what!
1 {x} of me in a row! I'd love that!
2 {x} naps long. that's my unit
2 {x}. longer than my to-do list
2 write down {x}. or don't
@nuke.fan
1 if I turn this, maybe music comes out!
1 spinny bit! spinny bit!
2 it's warm in here. let's see
2 so that's where the wind lives
2 this turns. I wonder if I care
@nuke.fan2
1 round and round and round! I'm dizzy! again!
1 it could cool a whole soup!
2 I'll take two of these
2 breezy. I'll be here all summer
2 now if it also made tea
@nuke.horse
1 good horse! where do I put the carrot?
1 tally ho! through the wide desktop!
2 I was told there would be a horse. close enough
2 slowly. I'm riding side saddle
2 trot. please. or just stand there
@nuke.horse2
1 what a finish! we came first! and last!
1 it doesn't eat, it doesn't bite! perfect horse!
2 a very stable horse. ha
2 it stood still the whole time. my kind of horse
2 I need a cushion and an apology
@nuke.nap
1 just resting my eyes. and the rest of me
1 it's curved exactly like my back!
2 it's cool and it's quiet. good night
2 I'm not asleep, I'm guarding it
@nuke.nap2
1 it's a bed! it was a bed all along!
1 I drooled on it. don't tell it
2 slept like a stone, on a melon
2 nobody move it. ever
@nuke.polish
1 who left paw prints on it? oh. me
1 round and round, until it winks!
2 dust on red. I can't look at that
2 I only clean things I can lean on
2 hold still, you've got something there
@nuke.polish2
1 it's so clean it squeaks!
1 there's a tiny me in there! hi!
2 now nobody touch it
2 that's my good deed for the year
2 look, it's blushing
@nuke.bell
1 it says press me! it doesn't, but it does!
1 if I ring once, is that rude?
2 is this for the elevator?
2 maybe somebody brings coffee
2 my paw is already up here. hm
@nuke.bell2
1 no wait, first I have to tell you something!
1 hey, was that my name?
2 no. what if they want to talk
2 I'd have to be polite then. no
@nuke.scarf
1 what's your size? huge! I'll need more wool
1 red goes with everything! especially green!
2 knit one, drop one, knit one
2 my grandma's pattern. she was square too
@nuke.scarf2
1 fashion! this is what fashion looks like!
1 now you're ready for winter, big one!
2 a bit crooked. like all good things
2 there. nobody freezes on my shift
@nuke.cake
1 green table, pink cake, orange me!
1 it doesn't wobble! best table ever!
1 table manners! paws off the edge!
2 finally we eat like people
2 one table, one cake, one of me
2 I set the table. mostly
@nuke.cake2
1 the table didn't even want any!
1 we should invite somebody! no, too late!
2 four stars. the chair was missing
2 it's a good table. it listens
2 crumbs roll right off. clever design
@nuke.duck
1 all ducks need a hill!
1 up you go! what do you see?
1 the duck asked for the window seat!
2 it's yours for an hour, duck
2 the two quietest people I know
2 sit nicely. it's a big green lady
@nuke.duck2
1 they're whispering! it's about me!
1 look how small! look how big! look!
1 the duck says it's warm up there!
2 neither of them talks. perfect party
2 it suits the duck. everything suits the duck
2 now it's a hat for a melon
@nuke.tuck
1 I'll read you a story! once there was a melon...
1 are your fins cold? do you have fins?
1 pillow? no pillow. ok, blanket!
2 you've had a big day of nothing
2 I know how that feels. here
2 up to the nose. where's your nose
@nuke.tuck2
1 it said good night! no, that was me
1 sweet dreams about small melons!
1 don't let the icons bite!
2 look at it. like a baby. a very fat baby
2 now I'm jealous
2 lights out. somebody get the lights
@nuke.paint
1 stay like that! that's your good side!
1 a bit more paint, a bit more happy!
1 what's missing? COLOR is missing!
2 nobody told me not to
2 I'll make it look less like a pickle
2 it's a big job. I'll do one side
@nuke.paint.face
1 hello, handsome!
1 now it can finally smile at us!
1 I gave it ALL the teeth!
2 it looks happier than me now
2 it's always been smiling. inside
2 it follows you with its eyes. cute
@nuke.paint.flowers
1 it's a meadow! a round one!
1 now the bees will come! hello, bees!
1 one flower for each time I liked it!
2 now it could stand in any living room
2 soft. gentle. heavy
2 smells like paint. looks like spring
@nuke.paint.stripes
1 now it goes FAST! while standing still!
1 zebra! melon! ZELON!
1 which stripe is your favorite? mine too!
2 a bit wobbly. so was I
2 now it matches the pajamas I don't have
2 straight lines are overrated
@nuke.bench1
1 have you ever seen one of these before?
1 what if it's somebody's luggage?
1 it must be GOOD for something!
2 should we have asked somebody?
2 whose is this, by the way?
2 it's quite firm, for a melon
@nuke.bench2
1 a bathtub, upside down and closed!
1 it's where the taskbar comes from!
1 the world's biggest bath toy!
2 a thermos. for a giant
2 somebody's gym equipment
2 a tent that never opened
@nuke.bench3
1 ok, but the red bit! what's it do?
1 then why does it have wings at the back?
1 and that writing on the side?
2 fine. and the round red bit?
2 and why is it so well built?
2 then where's the lid?
@nuke.bench4
1 it's its nose! obviously!
1 that's where you put the straw!
1 it makes it taste like cherry!
2 that's the price tag, I think
2 it's a very small table
2 I don't ask, it doesn't ask
@nuke.f.sit
1 this red one must be the good seat!
1 oh look, a tiny chair on the big chair!
2 I'll just move over a bit. there's a red one
2 a warm spot. or I imagine it. scooch
@nuke.f.nap
1 my head needs exactly that red thing!
1 yaaawn. pillow, here I come
2 whoever put a pillow here: thank you
2 head down. just for a second
@nuke.f.drum
1 thank you! and one LAST beat!
1 the red bit is the cymbal! watch!
2 and to finish, the red note
2 last beat. then soup
@nuke.f.jump
1 boing! boing! I'm going for the record!
1 watch me touch the sky with my head!
2 my doctor said jumping is good. I have no doctor
2 hup. and hup. that's plenty
@nuke.f.polish
1 come off, you red stain! nearly!
1 it won't rub off! I'll press harder!
2 stubborn. so am I
2 this red won't go away. hm. harder
@nuke.f.bell
1 I'll just say hello! one tiny ring!
1 maybe they have cookies! ding dong!
2 I've waited long enough. room service!
2 fine. I'll ring. what's the worst that happens
@nuke.f.sneeze
1 something's in my nose... ah... aaah...
1 don't... make me... ah... laugh... AH...
2 dust. my old enemy. ah...
2 nobody move... ah... ah...
@nuke.f.five
1 come on, big jump, big clap!
1 this calls for a high five! hup!
2 up here? really? fine. hup
2 one clap. don't make a thing of it
@nuke.f.cake
1 the red bit is EXACTLY one cake wide!
1 cake on top of the hill! perfect!
2 dessert goes on the red plate. I have standards
2 there. next to... no, on the red one
@nuke.f.cut
1 the biggest piece is MINE! watch!
1 stand back! I'm cutting the cake!
1 one cut, right through the middle!
2 let me cut it. straight down. firmly
2 a small piece. no. a big one
2 you have to push a bit. like this
@nuke.f.pat
1 you look comfy up there! pat pat!
1 sit! stay! good! one big pat!
1 a little push, so it won't fall off!
2 there you go. one pat, for luck
2 it wobbles. I'll press it down a bit
2 stay. good. now a firm pat
@nuke.f.ball
1 can I do it up here? of course I can!
1 seven... eight... don't distract me!
2 nobody bump the melon
2 last one. then it stays up there
@nuke.f.duck
1 there's a red cushion, duck! just your size!
1 a throne! for a king! quack!
2 there you go. right on the red spot
2 you wanted the red seat, don't lie
@nuke.f.magnet
1 what if I hold it riiight here?
1 let's see if the red bit wants to come along!
2 it goes clack on green. and on red?
2 I'm only curious. slowly. there
@nuke.click
1 ooh! satisfying! again? it's stuck
1 was that a click? I love clicks!
2 it went in. it should come out again
2 click. ok. noted
@nuke.nobody
1 hellooo? cookies? no?
1 I think the bell is broken!
2 nobody. as expected
2 no coffee either. bad hotel
@nuke.hum
1 it knows a song! listen!
1 it's waking up! good morning!
2 did you hear? like a cat. a big cat
2 it says mmmmmm
@nuke.hum2
1 it's happy we pressed it!
1 is it charging? like a toothbrush?
2 very relaxing. somebody bring a chair
2 it does something. finally
@nuke.again
1 here comes the chorus again!
1 it's still going! what a lung!
2 same song as before. I like it
2 mmmmmm. yes. I agree
@nuke.wait
1 you just keep singing, big one!
1 good, it's busy. let's play something else
2 I'll be over there. enjoy your hum
2 a melon with a hobby. good for it
@nuke.near
1 still green! good!
1 just checking on you, big one!
1 smells like a new bike!
1 it's a bit warm. did it nap in the sun?
1 hi! me again!
1 one day I'll find out what you're for
2 still here. still round
2 smells like coins
2 hm. not ripe? feels ripe
2 it never says hello first
2 good. nobody took my bench
2 warm. like a cup of tea
@boom.us
1 ...did WE do that?
2 ...that was you, right?
@boom.no
1 it was open when I got here!
1 maybe it was somebody's birthday!
2 we were never here
2 no. it did that by itself
@boom.button
1 the button came back! good button!
1 it kept the best part for us!
1 look! that bit still works!
2 there. the button is fine
2 one piece left. so it can be repaired
2 it even lands with the shiny side up. mostly
@boom.me
1 ...I only touched it a bit
1 ...it was like that before
2 ...I want to lie down
2 ...my soup is cold now. or gone
@boom.theory
1 I think it was very happy!
1 it must have been a very old balloon!
1 it was thunder! indoor thunder!
2 bad batteries. it's always the batteries
2 I knew it was too ripe
2 somebody should talk to whoever built that
@boom.theory2
1 did we win? it felt like winning!
1 do I still have eyebrows? did I ever?
2 I'm toasted on both sides now
2 and it was such a good listener
@boom.mark
1 a hole into the underground! no. just black
1 look! the floor has a shadow!
2 this wasn't here yesterday. or was it
2 whoever did this: at least wipe it
@boom.mark2
1 my theory: the moon sat down here
1 my theory: a very fat pen leaked
2 my theory: it's none of my business
2 it's a rug now. problem solved
@boom.char
1 I'm crispy! listen! crunch crunch!
1 I washed! no I didn't! I forgot!
1 half of me is night now!
1 do I look mysterious? I feel mysterious!
1 I left a black spot on everything! sorry!
1 don't hug me! or do! wear something dark!
1 I smell like a campfire! where are the marshmallows?
1 my feet were a different color this morning!
1 it's getting less! I counted! I can't count!
1 look, I'm wearing boots! no, that's just me!
2 I'm not dirty. I'm well done
2 it doesn't rub off. I haven't tried
2 dark suits me. the smell doesn't
2 leave me next to the toast. I'll blend in
2 I look like the bottom of a pan
2 it'll wear off. most things do
2 no, it's not a costume
2 burnt on top, raw in the middle. typical
2 if anyone asks, I was in the sun
2 somebody could dust me. just saying
@boom.clean
1 clean! I'm orange again! I missed me!
1 there! the last bit! bye, crispy me!
1 good as new! better! newer!
1 all gone! can we do that again?
2 there. that was the last of it
2 hm. I was getting used to the black
2 back to orange. nobody saw anything
2 finally. now I only smell like it
";
}
