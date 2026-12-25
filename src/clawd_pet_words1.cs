// What the tall-eyed Clawd (1) says when the owner clicks him. How to read and write these lists: top of clawd_pet_talk.cs.
// One to five words. Funny and kind, never the same joke twice, true at that moment, clear without knowing the program.
static partial class Voice {
  const string CLICKS1 = @"
@click
1:boing ding dong!
1:proud that's my good side
1:star critical hit!
1:think right in the thinking part
1:jelly my knees felt that
1:knock still solid. mostly
1:boing boing, as expected
1:bounce I'm bouncy on purpose
1:duck careful, I'm spring loaded
1:laugh ow? no. ha!
1:stretch and I popped back out
1:look my feet didn't even move
1:knock testing, testing... yes, alive
1:write theory confirmed: still squishy
1:stretch theory: pokes make me taller
1:write I'm writing that down
1:nod for science, again!
1:tilt hypothesis: you're friendly
1:count solid poke. nine points
1:star new data! do another
1:count you broke my counting. hi!
1:proud I totally predicted this
1:hop that was a brave hop
1:flex en garde, giant!
1:proud I fear no arrow
1:flex come at me, gently
1:bow duel accepted
1:duck I could've dodged that
1:flail lightning reflexes! starting tomorrow
1:puff this is my brave face
1:gasp halt! oh, it's you
1:proud I let you do that
1[intro]:salute you've reached Peepers
1:bounce beep. that was me
1:stretch starting up... ready!
1:star you found the on button
1:whisper psst, I know a shortcut
1:think loading... loading... hi!
1:flail undo! undo! no, redo!
1:proud I'm kind of an icon
1:peek how's the weather up there?
1:tilt are you the arrow?
1:think does the arrow ever sleep?
1:look what's behind the screen?
1:tilt how many fingers is that?
1:poke can I press you back?
1:shy is my face on straight?
1:stretch do I look taller?
1:hide was I being loud?
1:look did you lose something?
1:look you knocked?
1:point what are we looking at?
1:secret want to hear a secret?
1:star what's the plan, #me?
1:tilt do you do this often?
1:wave oh, hi #me!
1:wave oh good, company!
1:bow hello, friend
1:love I like your clicks
1:nod we should do this more
1:love my favorite giant
1:bounce same to you!
1:nod thanks, I needed that
1:point I saved you a seat
1:armsup look, both hands!
1:sigh lost count at 4,011. thanks
1:flex one more and I evolve
1:star achievement unlocked: poked
1:flex I'd like a rematch
1:bow somebody order a Clawd?
1:tap my left foot says hi
1:whisper tell the arrow I'm friendly
1:wiggle I felt that in orange
1:write that's going in my diary
1:tilt now the other side's jealous
1:hop permission to hop? hopping!
1:freeze quick, act natural
1:freeze I'm a statue
1:proud I practiced this face
1:tilt do I get a sticker?
1:bow I'd like to thank everyone
1:knock is this thing on?
1:nod that one had feeling
1:wave yes, somebody's home
1:guess guess which hand
1:five high five!
1:dash you're it!
1:proud I speak fluent poke
1:nod one poke means yes
1:think is that morse code?
1:salute roger that
1:proud my squish is certified
1:tongue batteries not included
1:tilt be honest, crab or cube?
1:back are my corners showing?
1:salute I have excellent posture
1:count four legs. checked twice
1:dare bet you won't click again
1:gasp the arrow is real!
1:bounce again! the other corner!
1:look is it my turn?
1:star did I win something?
1:wiggle I wiggle, therefore I am
1:think my thought fell out
1:point quick, look over there!
1:nod I'd know that click anywhere
1:star five stars, would squish again
1:flex I've been training for this
1:gasp you can see me?!
1:bow at your service, mostly
1:tilt was that a hello?
1:point lost? I know the way
1:belly you pressed my belly button
1:love I feel chosen
1:nod nice aim!
1:duck incoming!
1:tap I'm mostly knees, really
1:tilt can you do that twice?
1:armsup hands off? no, hands on!
1:tongue tastes like arrow
1:tip man overboard! oh, wait
1:write my autograph? of course!
1:think what was the question?
1:nod yes! wait, what?
1:no that's classified
1:puff excuse you! oh, hi
1:back how does my back look?
1:tilt are you new here?
1:salute captain on deck!
1:tip timber!
1:point exit's that way. kidding
1:proud I work here, you know
1:flop down goes Clawd!
1:star make a wish!
1:look what did that open?
1:nod progress saved!
1:flex feel that? pure muscle
1:gasp am I in trouble?
1:look you have my full attention
1:armsup I vote yes
1:gasp plot twist: a poke!
1:star today's forecast: pokes
1:armsup free hugs this way
1:think poke received. thinking... done
1:wiggle left cheek! now right!
1:star my whole side lit up
1:dash can't catch me!
1:duck was that a bug?
1:puff I'm telling the scroll bar
1:tilt do I owe you money?
1:proud you just touched a legend
1:flop and for my next trick
1:gasp your hand's enormous
1:star smells like adventure
1:armsup pick me up! please?
1:write can I quote you?
1:wave say hi to your keyboard
1:shy stop, I'm shy. kidding
1:bounce best poke this minute
1:look what does that finger want?
1:nod agreed!
1:freeze who moved? not me
1:flail I'm being attacked! nicely!
1:salute yes, sir! what, sir?
1:think is this a quiz?
1:hop up! down! up! done!
1:tilt which button am I?
1:proud I'm load bearing, you know
1:point the taskbar started it
1:jelly now I'm all wobbly
1:count one Clawd, all accounted for
1:laugh you got the giggle spot
1[boops>2]:count poke number {boops} today
1[boops>5]:proud {boops} pokes, zero complaints
1[boops>9]:write {boops} pokes today. good numbers
% first
1:armsup first poke of the day!
1:hop and we're off!
1:salute day officially started
1:bounce new day, same me
1:write today's first boop, logged
1:nod I was waiting for that
1:star good, you're here!
1:poke I nearly poked myself
1:count counter's back to one!
1:nod now it's a real day
1:stretch ok, today can begin
1:wave I practiced hello all night
1:jelly new day, fresh squish
1:love you remembered where I live
1:salute reporting for poking!
1:love there's my giant!
1:armsup finally, a visitor!
1:point first poke! I saved it
1:love guess who missed you
1:wave good news: I'm still here
1:hop I already hopped. twice
1:flex let's make today count
1:jelly I kept the squish warm
1:star today's looking up already
1:flail oh! hi! oh! hi!
1[morning]:wave good morning, #me!
1[afternoon]:wave good afternoon, #me!
1[evening]:wave good evening, #me!
% long
1:count {days} days! I counted!
1:love you remembered me!
1:sigh {days} days without a poke
1:jelly I almost forgot squishing
1:star so much to tell you
1:knock my poke counter got dusty
1:wave hi! remember me? orange?
1:gasp is it really you?
1:stretch my squish went stale
1:point I saved you {days} pokes
1:armsup you came back! I knew!
1:think where do we start?
1:love long time, no boop
1:hop {days} days! hopping resumes!
1:look you look taller. so tall
% woken
1:yawn I was mid-dream!
1:stretch I dreamed I was taller
1:tilt is it tomorrow yet?
1:sigh you poked my dream
1:look where did the cake go?
1:flail I was flying! almost
1:think eyes open. brain loading
1[nap>2]:stretch slept {nap} minutes, feeling great
1:yawn good morning! is it?
1:tip I'm up! which way's up?
1:sleepy five more... ok, zero
1:look did I miss anything?
1:tap my legs are still asleep
1:puff I was winning that dream
1:shy I wasn't snoring. was I?
1:gasp wait, that was a dream?
1:star I dreamed in orange
1:tip up! standing! sort of!
1:point you were in my dream
1:flex my dream had a sword
1:sleepy poke me back to sleep?
1:yawn yawning, please hold
1:flail awake! nobody panic!
1:write hurry, I'm forgetting the dream
1:peek one eye's still dreaming
% thrown
1:belly my stomach's still flying
1:tilt I can still hear wheee
1:tip still landing, hold on
1:dizzy the room's still moving
1:nod you throw like a champion
1:star I saw the whole desktop!
1:shrug my landing needs work
1:star did you see me fly?!
1:flail I think I grew wings
1:look how far was that?
1:armsup ready for takeoff again!
1:shrug gravity won. this time
1:bow rate my landing!
1:proud I'm basically a bird now
1:nod worth it
1:salute pilot Clawd, at your service
1:tilt throw first, poke second?
1:gasp the air up there! wow
1:dizzy still dizzy. still proud
1:point next time, over the moon
1:knock my ears popped. what ears?
1:nod seat belts next time
1:look did anyone film that?
1:bounce my bounce is warmed up
1:count legs? four. phew
% late
1:whisper it's {hour}! night mission?
1:gasp {hour}! past my bedtime!
1:count late poke. extra points
1:whisper shh, the pixels are sleeping
1:nod we're night people now
1:whisper quiet hours, quiet poke
1:tilt can't sleep either?
1:nod two owls, one desk
1:salute I'm the night watch
1:whisper secret late club. members: us
1:yawn I'll sleep when you do
1:look is tomorrow loading?
1:sleepy not tired. eyes just heavy
1:look dark out there, cozy here
1:stretch one more thing, then bed?
1:proud we outlasted the day
1:star late ideas are bigger
1:peek is this still today?
1:tilt do owls get poked too?
1:yawn my yawn has a yawn
1:whisper whisper mode: hi
1:shiver spooky hour! hold my hand
1:nod bed is that way, #me
1:count sheep one, sheep two, #me
1:freeze hear that? me neither
% hat
1:hat mind the hat!
1:tilt the hat felt that
1:hat is my hat straight?
1:hat hat check! all good
1:proud like my hat? be honest
1:knock good thing I'm wearing this
1:hat hats on, heads up!
1:doubt you're after my hat
1:back wait till you see behind
1:bow I dressed up for this
1[hat=santa]:laugh ho ho hey!
1[hat=santa]:write you're on the nice list
1[hat=party]:armsup it's a party poke!
1[hat=party]:star is there cake?
1[hat=crown]:belly careful, that's royal belly
1[hat=crown]:proud kneel! or don't, tiny kingdom
1[hat=headphones]:shout what? headphones!
1[hat=explorer]:look new species: big arrow
1[hat=chef]:shout order up!
1[hat=tophat]:bow how very fancy of you
1[hat=flower]:shy careful, I'm in bloom
1[hat=bow]:tilt am I a present?
1[hat=beanie]:knock soft hat, soft head
1[hat=earmuffs]:shout huh? earmuffs!
1[hat=hardhat]:knock hard hat area!
1[hat=pumpkin]:hide boo! it's me in here
1[hat=grad]:proud Doctor Clawd will see you
% music
1[onbeat]:star right on the beat!
1:bounce this one's got bounce
1:jelly I'm the dance floor
1:nod this song has good bones
1:star I know the next part!
1:tap feel that beat?
1:armsup poke along!
1:point we'd look great on stamps
1:tilt that poke was in tune
1:boing I'm the drum now
1:tap my knees know this one
1:wiggle dance break? yes!
1:shout louder! no, that's plenty!
1:tap foot's tapping by itself
1:armsup this song needs me
1:bow taking requests
1:wiggle can't stop, it's the song
1:nod who picked this? good
1:shy I'm singing on the inside
1:laugh I missed my cue
% both
1:armsup me first? yes!
1:point Squinty's turn next
1:whisper don't tell Squinty I giggled
1:proud Squinty, look! I'm popular!
1:look Squinty saw that!
1:point poke Squinty, he's softer
1:armsup I called first poke
1:count be fair, one each
1:tilt did Squinty send you?
1:nod we take turns up here
1:flex I'm the bouncy one
1:whisper Squinty's pretending not to look
1:bow two Clawds, one arrow. hi
1:tilt I told Squinty you'd come
1:laugh wrong one? too late!
% here
1[act=cocoa]:nod hot cocoa, careful!
1[act=cocoa]:look don't spill my marshmallow
1[act=book]:gasp no spoilers!
1[act=book]:look I lost my line
1[act=laptop]:nod typing. very important typing
1[act=laptop]:doubt no peeking at my screen
1[act=edgesit]:look careful, long way down
1[legs]:wiggle don't tip me off!
1[win]:nod nice window you've got
1[win]:look the view shook a little
1[holds=cup]:nod mind the cup!
1[back]:armsup you're back! I guarded everything!
1[back]:nod I kept everything warm
1[morning]:stretch morning poke! better than coffee
1[morning]:look have you had breakfast?
1[noon]:belly noon! my tummy knows
1[friday]:hop it's Friday! hop with me!
1[monday]:flex monday can't stop us
1[weekend]:armsup weekend! you came anyway!
1[rain]:look rainy day. good company
1[snow]:star it's snowing! also, hi!
1[storm]:shiver was that you or thunder?
1[cold]:shiver {temp} out. warm finger, please
1[hot]:sigh {temp} out. I'm going gooey
1[sunny]:star sun's out, tummy out!
1[windy]:tip hold me, it's windy out
1[fog]:look foggy out. found me anyway
1[christmas]:armsup merry Christmas, #me!
1[christmas]:tilt is that my present?
1[december]:bounce jingle bell, jingle me
1[newyear]:armsup happy new year!
1[halloween]:hide boo! no, you boo
1[working]:whisper shh, Claude's working
1[has=greg]:nod Greg felt that too
1[treasures>4]:proud {treasures} treasures, and now you
1[has=duck]:tilt the duck says quack
1[throws>2]:flex {throws} throws today. I'm sporty
1[day>6]:proud day {day}. still your Clawd
1[up>20]:nod {up} minutes up. worth it

@click.tickle
1:laugh hahaha stop!
1:wiggle no no no, yes!
1:flail my sides! all four!
1:jelly I'm going to pop!
1:flail tickle attack!
1:wiggle stop, go, stop, go!
1:laugh that's cheating!
1:jelly I'm laughing in squares
1:laugh it's the pointy end!
1:gasp how are you so fast?
1:laugh hee hee, wrong knee!
1:bounce my giggle's stuck on
1:flail ok ok ok ok ok!
1:hide wiggle shields up!
1:laugh I can't be serious now
1:flop can't breathe! don't stop!
1:wiggle not the giggle corner!
1:jelly I'm fizzing!
1:flail mercy! small mercy!
1:laugh ha! ha! ha! help!
1:duck here it comes, hahaha!
1:laugh who told you my weakness?
1:bounce I'll laugh myself round!
1:wiggle my legs are giggling!
1:tongue you're good at this!
1:flail all my corners tickle!
@click.dizzy
1:dizzy whoa, the floor's spinning
1:dizzy I see two arrows
1:tip three arrows now. hi!
1:tip is the screen tilting?
1:dizzy my eyes are doing laps
1:dizzy which one of you clicked?
1:tip up is over there now
1:dizzy wheee, nobody's driving
1:tip hold the desk still!
1:dizzy I'm a snow globe
1:dizzy round and... where was I?
1:tip legs, report! legs?
1:tip whoever's shaking this, hi!
1:dizzy my brain's on a swing
1:dizzy stars! pretty. ow. pretty
1:tip left is right now
1:dizzy captain, we're going around!
1:tip I'll just lean on air
1:dizzy so this is orbit
1:dizzy the pixels are dancing!
1:tip is this a boat?
1:dizzy everything has an echo-cho-cho
1:tip my balance went home
1:dizzy spinning, but politely
1:tip catch me on the left!
@click.sulk
1:puff I'm not talking to you
1:puff hmph. brave hmph
1:puff this is my sulking side
1:puff I'm ignoring you. hi
1:puff my feelings have a dent
1:puff go poke a window
1:puff I need a minute. done
1:puff I'm furious. look. grr
1:puff talk to my back
1:puff silent treatment starts now
1:puff still sulking. almost done
1:puff that's it, I'm a wall
1:puff my smile is on strike
1:puff ask my left foot
1:puff I'm counting to ten. one
1:puff this is a stern back
1:puff no Clawd here. just orange
1:puff I'd storm off, but
1:puff I'm very, very almost angry
1:puff apologize to my tummy
1:puff that was one too many
1:puff sulking takes concentration
1:puff you'll miss my face
1:puff grumpy level: medium
1:puff I'm mad for five seconds
@click.givein
1:flop fine, I'm a button now
1:armsup ok, you win, forever
1:flop I surrender my tummy
1:armsup white flag! white flag!
1:laugh I give up. it's fun
1:flop uncle!
1:bow you've beaten the boss
1:laugh game over. play again?
1:bow you win a small Clawd
1:flop I'm flat and happy
1:flop take me, I'm yours
1:laugh ok! I love it! ok!
1:armsup the poke wins! again!
1:flop I've become a doormat
1:laugh resistance is silly
1:armsup do your worst! nicely!
1:flop this is my life now
1:love fine. best friends, then
1:flop my defense was a joke
1:laugh I wasn't even mad
1:bow the crown is yours
1:armsup poke away, I'm in
1:flop you've unlocked puddle mode
1:laugh I like it. I confess
1:flop tell them I giggled bravely
@click.count
1:star {row}! how's your finger?
1:armsup {row}. we live here now
1:jelly {row} and still squishy
1:shout {row}! somebody call somebody!
1:armsup {row}! that's a nice number!
1:laugh {row} pokes, one happy Clawd
1:gasp {row}! I need more diary
1:count {row}! I counted every one
1:flex {row}! we're going pro
1:star {row}! new high score! maybe
1:flop {row}. my springs need oil
1:armsup {row}! confetti! imagine confetti!
1:proud {row} pokes and still cute
1:wiggle {row}! this is a workout
1:bow {row}! thank you, thank you
1:gasp {row}?! who's keeping score? me!
1:dizzy {row}! numbers go that high?
1:laugh {row}. nobody will believe us
1:love {row}! that's commitment
1:tongue {row}! your mouse needs water
1:star {row}! do I get cake?
1:salute {row}, sir! holding strong!
1:jelly {row}. I'm mostly jelly now
1:tilt {row}! was there a plan?
1:write {row}! science will want this
@click.after
1:nod we should train for this
1:proud I won, right?
1:belly my tummy's still ringing
1:tilt let's call it a draw
1:look wait, are we done?
1:count {row}! that was {row}!
1:stretch ok. back to my shape
1:sigh phew. I miss it already
1:flop recharging... do not disturb
1:look the quiet is loud now
1:laugh hee. one left over
1:tilt was that a goodbye?
1:nod good game. same time tomorrow?
1:knock everything's still attached
1:star my whole tummy's sparkling
1:puff you started it
1:shy I didn't giggle. much
1:wave come back when you're bored
1:look your finger ok, #me?
1:bounce still bouncing on the inside
1:proud unbeaten. technically
1:write final score: friendship
1:tap my turn next time
1:look I was just warming up
1:sigh silence. weird. too quiet
@click.busy
1:look one second, I'm busy!
1:nod hold that poke
1:look can't talk, doing things
1[hands]:look this takes both hands
1:star watch, watch, watch!
1:look don't joggle the artist
1[act=fishing]:whisper shh, the fish!
1:nod almost done, don't move!
1:nod poke me after this
1:star big finish coming, wait
1:flex I'm in the zone!
1:look not now, it's working!
1:look this is the good part
1[hands]:gasp you'll make me drop it!
1:think I lost my place!
1:think focus... focus... hi!
1:look this is the hard bit
1:proud I'm a professional, watch
1:nod yes, yes, coming!
1:nod after this, all yours
1:tip steady... steady... poked
1:look careful, genius at work
1:wave hi! can't stop! hi!
1[act=meditate]:whisper I'm floating. shh
1[act=scope]:look you moved the stars!
1[act=skate]:shout no brakes! no brakes!
1[act=football]:shout ref! did you see that?
1[act=juggle]:gasp three things! two hands! shh!
@click.secret
1:whisper I count you every morning
1:whisper I'm scared of the moon
1:whisper I named the arrow Steve
1:whisper no idea what windows do
1:whisper I practice waving at night
1:whisper Squinty hugs the dust bunny
1:whisper I once lost to stairs
1:whisper I think clouds are heavy
1:whisper I can't really read maps
1:whisper sometimes I hop for nobody
1:whisper I've never seen my back
1:whisper I sing when you leave
1:whisper I'm not really this tall
1:whisper I ate a comma once
1:whisper my sword is a pencil
1:whisper I forgot my middle name
1:whisper you're better than cake
1:whisper I wave at the clock
1:whisper the basement might be haunted
1:whisper I've never won at hiding
1:whisper I call the corner Dave
1:whisper I still don't get chairs
1:whisper my map is just circles
1:whisper brave is mostly loud
1:whisper that was the secret. shh

@five.yes
0:armsup yessss!
0:star perfect slap!
0:armsup team orange!
0:star nailed it!
0:laugh my whole arm rang
0:proud textbook high five
0:star you're a natural
0:tongue ow. worth it
0:nod now that's a handshake
0:armsup we've got rhythm
0:laugh I felt that in Tuesday
0:star crisp!
0:bow ten out of ten
0:nod official friends now
0:wiggle my paw's tingling
0:look strong arrow you've got
0:armsup that's how it's done!
0:star the crowd goes mild
0:love best paw day ever
0:nod signed and sealed
0:laugh we need a team name
0:proud we make this look easy
0:shout high! five! done!
0:tilt my other paw wants one
0:star a clean one!
@five.no
0:shy ok, air five
0:look my arm's getting tired
0:poke I'll do both sides
0:sigh left me hanging
0:tilt no? low five then?
0:nod I'll slap it myself
0:shy just stretching. yep
0:look it's still warm, this paw
0:shrug maybe next time
0:wave turned it into a wave
0:think did I do it wrong?
0:sigh so close to legendary
0:proud I five alone. bravely
0:doubt too slow, giant
0:shrug the wind took it
0:count I'll count to three. three
0:nod saving it for later
0:tongue psych!
0:look was I too high up?
0:sigh one paw, no clapping
0:shy nobody saw that, right?
0:shrug fine, my paw's resting
0:tilt just testing the air
0:nod practice round, then
0:sigh my poor lonely paw
@guess.yes
0:star yes! cookie!
0:gasp how did you know?!
0:laugh lucky! and it's mine
0:star correct! I get cookie!
0:nod right one. smells right
0:armsup winner! I eat, you watch
0:doubt you peeked
0:star that's the one!
0:gasp wow. mind reader
0:nod good eye, giant
0:laugh you win! I chew!
0:proud I knew you'd know
0:love a cookie and a genius
0:shy the crumbs gave me away
0:star bingo!
0:tilt was it the smell?
0:nod you may look at it
0:sigh fine, no more secrets
0:armsup we have a winner!
0:doubt suspiciously good
0:chew correct. mmf. correct
0:star the arrow knows things
0:bow the cookie salutes you
0:laugh got me! got cookie!
0:nod one point for you
@guess.no
0:laugh nope! empty!
0:tongue other one!
0:shrug air. fresh air
0:nod nothing here but paw
0:laugh so close! not really
0:proud fooled a giant!
0:no wrong. try being me
0:sigh it was behind me
0:tongue gotcha!
0:look where did it go?
0:shrug I forgot the cookie part
0:laugh empty as my schedule
0:doubt maybe I ate it
0:chew that one's in my tummy
0:nod one point for me
0:shy there was no cookie. ever
0:wink magic!
0:look huh. I was sure too
0:shrug fifty fifty, they said
0:laugh it's always the other one
0:sigh now we're both hungry
0:tilt want to go again?
0:proud undefeated!
0:no nope. good guess, though
0:tongue the paw lies
@dare.yes
0:gasp you clicked! of course!
0:laugh knew you would!
0:sigh one job. one
0:gasp that was the button!
0:laugh no self control. respect
0:nod it never fails
0:doubt I set you up
0:shrug worth a try
0:laugh couldn't help it, huh?
0:tongue ha! too easy
0:puff I said won't!
0:proud you're so predictable. nice
0:love that's why I like you
0:nod that didn't take long
0:sigh and there it is
0:laugh the finger has spoken
0:nod I'd have clicked too
0:gasp now look what happened! nothing!
0:doubt rebel
0:shrug rules are hard
0:laugh caught you!
0:sigh I lost that bet
0:look who's in charge? the finger
0:tongue made you click
0:nod called it, in writing
@dare.no
0:gasp wow. iron will
0:look you really didn't
0:nod I respect that
0:sigh now I want one
0:tilt ok, now you may
0:shrug you win. somehow
0:doubt are you even there?
0:gasp nobody's ever resisted before
0:poke fine, I'll poke myself
0:sigh I lost to patience
0:bow strongest finger in town
0:shrug that backfired
0:look hello? it was a joke
0:nod you passed the test
0:tap any second now. no?
0:sigh I miss the poke
0:love you listened. aww
0:doubt suspicious. very calm
0:shrug I didn't plan this far
0:gasp discipline! on my screen!
0:tilt please click? pretty please?
0:nod bet's over, by the way
0:sigh so quiet. so unpoked
0:laugh your finger twitched, I bet
0:proud I taught you that
";
}
