// Little chats between the two when both are up: two to six short lines, from where they sit. How to read and write these lists:
// top of clawd_pet_talk.cs. 1 = the tall-eyed one, 2 = the squinty one. The first one named starts. In the checks "2.sit" = the
// squinty one sits; without a number it is about the room or about both.
static partial class Voice {
  const string CHATS = @"
@@fish
1:think do fish get thirsty?
2:nod they live in soup
1:star lucky
@@legs
1:count I counted my legs
2:roll and?
1:proud four again
2:nod stay strong
@@idea
1:star I have an idea
2:no put it back
@@sitting[2.sit]
2:sigh I'm sitting
1:tilt for how long?
2:nod yes
@@race
1:bounce race you to the corner?
2:shrug I'm there in spirit
@@whichsoup
1:tilt if I were a soup, which one?
2:think tomato
1:love that's the nicest thing you've said
@@afraid
1:flex I'm not afraid of anything
2:doubt the close button?
1:hide except that
@@middlename
1:star do I have a middle name?
2:nod Loud
@@taller
1:stretch I'm taller than you
2:belly I'm wider. it evens out
@@secret
1:whisper can you keep a secret?
2:no no
1:nod me neither
@@hiding
1:whisper quick, let's hide
2:look we're orange
@@reading
1:look can #me hear us?
2:nod no, but he can read
1:gasp then he read all of it!
1:wave hi #me! it's us!
@@allday
1:tilt what do you do all day?
2:sigh this
1:nod you're very good at it
@@gravity
1:think what if gravity stops?
2:belly my lunch floats
1:look and you?
2:sigh I'd like that
@@knee
2:tap my knee hurts
1:tilt which one?
2:sigh every last one
@@window
1:think I dreamed I was a window
2:tilt were you open?
1:sigh minimized
2:nod sorry to hear that
@@knock
1:knock knock knock
2:no no
1:shrug fair enough
@@plan
1:tilt what's the plan today?
2:nod step one, sit
1:look and step two?
2:doubt don't rush me
@@crumb
2:look is that a crumb?
1:look that's a pixel
2:chew I'll take it
@@whyorange
1:think why are we orange?
2:nod so nobody loses us
@@book
1:write I'm writing a book
2:look what's it about?
1:proud page one
@@lift
1:flex I bet I could lift a window
2:chew I bet I could eat one
1:armsup together we could do both!
@@compliment
2:sigh say something nice to me
1:think you're standing very well
2:shy I practiced
@@sorry
1:shy sorry
2:doubt what did you do?
1:whisper you'll see
@@still
2:doubt bet you can't sit still
1:freeze watch me
2:nod wow
1:flail was that a minute?
2:no that was one second
@@animals
1:tilt name three animals
2:count dog. soup. me
@@inventor
1:star I invented something you stand on
2:nod that's the floor
1:gasp somebody told you!
@@cursors
1:think where do lost cursors go?
2:shrug same place as the socks
@@shh
2:whisper shh
1:gasp did you hear something?
2:sigh nothing. isn't it nice?
@@bestfood
1:tilt what's the best food?
2:chew the next one
@@time
1:look what time is it?
2:nod {hour}
1:gasp already?!
2:shrug it does that
@@sandwich
2:love I named my sandwich
1:star aww, what's it called?
2:chew gone
@@tenjumps
1:bounce I'm going to do ten jumps
2:sigh I'll count
1:hop one!
2:nod ten. well done
@@nextyear
1:think where will we be in a year?
2:nod here
1:star me too! neighbors!
@@experiment
1:whisper I'm running an experiment
2:doubt what kind?
1:write how long until you ask
2:sigh of course
@@taxes
1:tilt do we pay taxes?
2:no what are taxes?
1:nod good answer
@@dontlook
1:whisper don't look now
2:look at what?
1:flail I said don't look!
@@windowcloser
1:think who closes all the windows?
2:nod the big hand
1:hide is it angry?
2:no no, just tidy
@@favorite
1:tilt does #me have a favorite?
2:nod the enter key
1:sigh lucky enter key
@@later
2:point I'm saving this for later
1:look there's nothing there
2:nod exactly. nobody will steal it
@@onefear
1:whisper I'm scared of one thing
2:tilt which thing?
1:shiver the last cracker
2:doubt it should be scared of me
@@lessloud
2:sigh could you be less loud today?
1:shout THANK YOU
@@quietminute
1:proud I got you a minute of quiet
2:sigh I already used it
@@vote
1:armsup I vote we hop
2:no I vote we don't
1:gasp it's a tie!
2:nod ties mean sitting
@@horse
1:star if I had a horse, I'd ride at dawn
2:sleepy I'd ride at lunch
1:tilt what would you call it?
2:chew Lunch
@@heroes
1:proud every hero needs a helper
2:nod I'll guard your snacks
@@invisible
1:freeze I'm invisible. can you see me?
2:doubt no
1:gasp it really works!
@@bet
1:bounce heads or tails?
2:chew sandwich
1:look it landed on sandwich!
@@staring
1:look staring contest. go!
2:nod I win
1:tilt how? your eyes are closed!
2:shrug nobody saw me blink
@@moonvisit
1:star one day I'll visit the moon
2:chew bring crackers
1:nod for the trip?
2:no for the moon. it's cheese
@@whatsthat
1:gasp what was that noise?
2:belly breakfast, saying goodbye
@@heavy
1:flex I could carry you
2:doubt how far?
1:sigh emotionally, very far
@@advice
1:tilt any advice for me?
2:nod chew first
@@button
1:think what if we press the big button?
2:look which big button?
1:shrug there's always one
@@luckynumber
1:count what's your lucky number?
2:chew second helping
@@speech
1:proud I wrote a speech
2:sigh is it long?
1:write it's only thank you
2:nod best speech yet
@@twins
1:tilt are we twins?
2:look you're tall and loud
1:nod so, yes?
2:shrug so, yes
@@mirror
1:think what do I look like from there?
2:nod like you, but further away
@@job
1:tilt what's your job here?
2:nod quality sitting
1:proud I'm in charge of hops
2:nod somebody has to
@@smell
2:look do you smell that?
1:tilt smell what?
2:sigh exactly. no pizza
@@brave
1:flex I was very brave today
2:tilt what happened?
1:proud I got up
2:nod that is brave
@@song
1:star I wrote us a song
2:sigh how does it go?
1:shout CLAWD!
2:nod catchy
@@cloud
1:look that cloud looks like you
2:doubt we're indoors
1:nod still
@@polite
1:bow after you
2:bow no, after you
1:tilt after me to where?
2:sigh nowhere. after you
@@wisdom
1:tilt say something wise
2:think never argue with soup
1:write writing that down
@@surprise
1:hide guess who!
2:sigh you
1:look close! it was me
@@museum[has=sock]
1:star we should open a museum
2:tilt what would we show?
1:proud the sock
2:nod five stars
@@greg[has=greg]
1:whisper Greg's very quiet today
2:look Greg's a rock
1:sigh he's going through something
@@pizza[has=pizza]
1:gasp the pizza's gone!
2:doubt who took it?
1:look sources say you
2:chew sources are right
@@duck[has=duck]
1:tilt what does the rubber duck do?
2:nod listens
1:nod more than you do
2:look hm?
@@cactus[has=cactus]
1:shiver I hugged the cactus
2:sigh why?
1:love it looked lonely
@@ufo[has=ufo]
1:whisper what if they want their UFO back?
2:shrug they should've parked better
@@greghat[has=greg,1.hat]
1:hat should Greg have a hat too?
2:nod a small one. he's shy
@@rain[rain]
1:look it's raining
2:sigh good. I didn't want to go out
@@storm[storm]
1:hide was that thunder?
2:belly that one was me
1:gasp and that one?
2:nod thunder
@@snow[snow]
1:star it's snowing! what do we do?
2:sleepy watch it. lying down
@@cold[cold]
1:shiver it's {temp} outside
2:nod then outside can stay there
@@hot[hot]
1:sigh {temp} outside. I'm dripping
2:flop don't drip on me
@@moonlight[night]
1:look is the moon awake?
2:nod somebody left it on
@@stars[night]
1:count how many stars are there?
2:think at least four
1:gasp I was thinking nine!
@@stomach[night]
1:gasp did you hear that?
2:belly it was my stomach
1:shiver it said my name
@@bedtime[late]
1:look it's {hour}. are you tired?
2:sleepy since Tuesday
1:nod same
@@friday[friday]
1:armsup it's Friday!
2:tilt what changes?
1:shout I say it louder
@@monday[monday]
2:sigh it's Monday
1:star brand new week!
2:flop that's what's wrong with it
@@weekend[weekend]
1:bounce it's the weekend. what do we do?
2:nod same, but slower
@@morning[morning]
1:stretch good morning! slept well?
2:sleepy I'll tell you when I'm done
@@coldfeet[winter]
2:shiver my feet are cold
1:point you have extras
@@christmaswish[december]
1:star what do you want for Christmas?
2:chew leftovers
@@santa[december]
1:whisper do you think we're on the nice list?
2:doubt who ate his cookies?
1:hide oh no
@@present[christmas]
1:armsup merry Christmas! I got you nothing!
2:love finally, my size
@@music[music]
1:wiggle do you like this song?
2:tap my foot does
1:tilt and the rest of you?
2:nod it's thinking about it
@@working[working]
1:whisper Claude's working really hard
2:nod I'm sitting really hard
1:nod we all do our part
@@typing[typing]
1:look #me is typing
2:nod sounds important
1:whisper should we be quiet?
2:sigh you should
@@arrowsleep[still]
1:whisper the arrow fell asleep
2:sleepy don't wake it. learn from it
@@up[1.win,2.win]
1:look nice up here, isn't it?
2:sigh it's like down there, but higher
@@onawindow[1.win,2.win]
1:look we're sitting on a window
2:nod I try not to think about it
1:tilt what if somebody closes it?
2:hide I said I TRY NOT TO
@@airborne[1.throws>0]
1:star I was thrown today!
2:sigh how was it?
1:bounce up, then down
2:nod classic
@@petted[1.pets>3]
1:love I got petted today
2:doubt how many?
1:proud every single one
@@treasures[treasures>5]
1:proud we have {treasures} treasures
2:tilt any edible?
1:nod one, if you're brave
@@day[day>9]
1:write it's day {day} up here
2:nod how are we doing?
1:proud still orange
2:nod good. good
@@far1[far]
1:shout HEY!
2:shout WHAT?
1:shout NOTHING!
@@far2[far]
1:shout CAN YOU HEAR ME?
2:shout NO
1:nod ok!
@@far3[far]
2:shout ANY SNACKS OVER THERE?
1:shout NO!
2:sigh then why are you over there?
@@far4[far]
1:wave I'M WAVING AT YOU!
2:nod I KNOW. I'M NODDING
@@near1[beside]
2:look you're sitting very close
1:love you're warm
2:shy fine
@@near2[beside]
1:whisper psst
2:sigh I'm right here
1:nod I know. it's more fun
";
}
