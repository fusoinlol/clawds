// What the two of them say to themselves, or to the owner, while nothing much is going on. How to read and write these lists: top of
// clawd_pet_talk.cs. Up to eight words. These come without any reason, so each has to make sense all by itself: who, about what?
static partial class Voice {
  const string IDLE1 = @"
@idle
1:look the arrow never blinks. respect
1:point everything up here is rectangles
1:think what's under the desktop? more desktop?
1:freeze if I stand still, I'm wallpaper
1:wiggle every one of my pixels is busy
1:flex I tried to lift a window once
1:shrug windows are just doors that gave up
1:shiver close buttons make me nervous
1:think theory: naps are time travel
1:nod theory: chairs are hugs with legs
1:look theory: every cable leads to snacks
1:think theory: fish are shy birds
1:look theory: socks escape
1:laugh theory: keys click because they're ticklish
1:whisper theory: Squinty is part potato
1:count I counted the stairs. there are none
1:tap my legs are short but many
1:star I could be a great lamp
1:proud I'd be good at chess. the standing part
1[!win]:stretch one day I'll touch the top edge
1:proud I'm practicing looking busy
1:think in a past life I was a cube
1:look my shadow copies everything I do
1:back do I have a back? can't check
1:nod I grew up on a button
1:think I forgot what I came up for
1:salute I'm on guard. nothing yet
1:point left side: all clear
1:think I'm thinking big. well, medium
1:wave if you need me, I'm here
1:count my favorite number is many
1:wiggle don't mind me, just existing
1:tilt want company? too late
1:doubt somewhere a printer is plotting
1:nod I've never met a bad scroll bar
1:think do clouds know they're clouds?
1:belly if I had pockets, they'd be full
1:hop I can do a cartwheel. ask me later
1:write my autograph is just an orange smudge
1:flex today I'm brave. tomorrow also
1:point that corner is called Dave. long story
1:tilt what if the arrow is lonely?
1:stretch nobody told me how tall I am
1:proud I'm not short. the screen is tall
1:tap one of my feet is asleep. guess which
1:star I like the look of the next minute
1:flex if a window falls, I'm ready
1:shrug my sword is at the cleaners
1:look I keep hearing a hum. it's me
1:think do you think the desktop has a basement?
1:look I bet I could outstare an icon
1:doubt the icons never move. suspicious
1:proud I've decided to be excellent today
1:point this pixel here is my favorite
1:doubt I'd be a pirate, but parrots judge
1:count my plan has three parts. I know one
1:think I do my best thinking in orange
1:nod gravity's been very reliable lately
1:tilt how do birds know when to stop?
1:think somebody should invent square wheels. for me
1:whisper I'm saving my loudest yell for later
1:salute I respect the recycle bin
1:love all my friends are rectangles
1:nod if you sneeze, I'll say bless you
1:look I wonder who painted me orange
1:bounce I've got a hop saved up
1:proud this is my thinking face. fancy, right?
1:tilt can a square roll? asking for me
1:freeze my standing still record: eleven seconds
1:whisper never trust a stair you can't see
1:whisper I bet the keyboard has stories
1:stretch I'm exactly one Clawd tall
1:think what's the opposite of orange? sad
1:tap left foot, right foot, the other two
1:tilt I could hold the door. which door?
1:think I've got a theory about theories
1:proud my calendar says: be brave, then lunch
1:flex I could outrun the arrow. on Sundays
1:look somewhere there's a button with my face
1:proud I polished all four corners
1:tilt are we there yet? oh, we live here
1:knock my knees predict weather. badly
1:whisper if I whisper, the pixels lean in
1:proud a very small parade just passed. me
1:poke my secret handshake needs a second person
1:shy you can't hear it, but I'm whistling
1:count inventory: four legs, two arms, one me
1:star one day I'll ride the arrow
1:proud I'm the tallest thing at this height
1:freeze watch this! did you see it?
1:star today's adventure: right here
1:proud I saved the day. it's in a jar
1:think what does the escape key escape from?
1:nod caps lock is shouting with a light on
1:flex the space bar gets all the exercise
1:tilt does the letter Q get lonely?
1:whisper nobody uses Scroll Lock. I visit it
1:sleepy I'd like a refresh button for mornings
1:bow employee of the month: still me
1:doubt a normal day. suspiciously normal
1:wave this is a great place to be found
1:hop the trick to hopping is leaving the floor
1:yawn I could nap. no! heroes! maybe
1:salute nothing to report. loudly
1:think if I'm orange, what's an orange?
1:tap if you hear a click, that's my knee
1:tilt do windows get bored of us?
1:star my left front leg is the leader
1:think where does the arrow go at night?
1:count I know three jokes. two are knock knock
1:proud on the inside I'm very aerodynamic
1:point someday, a statue of me. right there
1:bounce I bounce when I think. sorry. thinking
1:look I've read this screen twice. good plot
1:write note to self: more hopping
1:shy I practiced my wave. nobody came
1:doubt folders know more than they say
1:laugh I just remembered something funny. cheese
1:think does a corner know it's a corner?
1:flex I'm stronger than a paper clip
1:tilt who tells the clock what time it is?
1:gasp I almost sneezed. that was close
1:nod I give today a solid seven
1:look the desktop is bigger when you're small
1:star I'd be a good emoji
1:proud I can count to a lot
1:wiggle my wiggle needs oil
1:tap I'm waiting for my theme song
1:think how many hops to the moon? many
% here
1:bounce I'm cheering for you. quietly
1:nod you're doing great, probably
1:look water break? I'll watch your stuff
1:look tell me if I'm in the way
1:nod did you drink some water today?
1:look shoulders down, #me. and breathe
1:nod blink, #me. screens are dry
1:flex whatever it is, we'll figure it out
1:love proud of you. no reason
1[sit]:nod you've got this. I've got sitting
1[floor]:salute I've got your back. and the bottom edge
% floor
1:sigh the bottom edge is my beach
1:write I drew a map of here. one line
1:proud every hero starts at the bottom edge
1:tilt need anything from the bottom shelf?
1[corner]:nod corners are the best part of a room
% sit
1:nod that was a good sit
1:shrug sitting is standing, but folded
1:tap I'm sitting bravely. can you tell?
% win
1:nod this window has good edges
1:star I can see my whole kingdom from here
1:nod thanks for leaving this window here
1:whisper I live upstairs now
1[legs]:wiggle my feet have a great view
% spot
1:proud this is my spot. I picked it
1:nod I know every pixel of this spot
1:love my spot missed me. you can tell
1:nod I know a good spot when I sit
1:salute home base. all quiet
% alone
1:look I wonder what Squinty's doing
1:nod Squinty would like it here. he'd sit
1:tilt should I call Squinty? he'd bring crumbs
1:shrug it's just me. I'm a good crowd
% both
1:nod Squinty and I are a set
1:whisper Squinty's thinking about gravy. I can tell
1:proud I'm the fast one. he's the soft one
1[otherasleep]:whisper shh, Squinty's asleep
1[otherasleep]:whisper Squinty snores in small letters
1[otherasleep]:doubt I could draw on him. I won't
% morning
1:star the day is still in its box
1:stretch it's {hour}. everything is possible
1:bounce mornings are just big hellos
% afternoon
1:sleepy the afternoon is shaped like a nap
1[noon]:star it's noon somewhere. here, actually
% evening
1:sigh the day's getting soft at the edges
1:bow evening. good work, everybody
% night
1:look the moon is a night light
1:star stars are somebody else's pixels
1:tilt who holds the wallpaper up at night?
1:stretch it's dark out. I glow a little
1[late]:nod it's {hour}. even the icons sleep
1[late]:whisper {hour} is a secret hour
1[late,here]:yawn I'm up if you're up
%
1[monday]:flex it's Monday. slow and brave
1[tuesday]:tilt is it me, or is it Tuesday?
1[wednesday]:nod Wednesday. halfway up the hill
1[thursday]:tap Thursday is Friday's waiting room
1[friday]:star it's Friday! I polished my feet
1[saturday]:proud nobody's the boss of Saturday
1[sunday]:stretch I'm bigger on Sundays
1[weekend]:sigh weekend. even the icons look relaxed
1[rain]:look it's raining. good thing I'm inside
1[rain]:think somebody's watering the whole town
1[storm]:hide theory: thunder is furniture
1[storm]:flex I'm not scared of thunder. you?
1[snow]:star it's snowing. nobody move, it's perfect
1[windy]:look windy out. hold on to your hat
1[fog]:peek somebody erased the outside
1[sunny]:nod sunny out there. I checked
1[cloudy]:look the sky's wearing its gray sweater
1[cold]:shiver {temp} out. I'm wearing all my pixels
1[hot]:sigh {temp} out. even my shadow's hiding
1[working]:nod Claude's busy. I'm sending good thoughts
1[working]:armsup go Claude, go!
1[working]:tilt I can almost hear Claude thinking
1[still]:whisper the arrow's out cold
1[still]:salute the arrow's resting. I'll guard it
1[nearmouse]:wave hi, arrow
1[nearmouse]:look the arrow's looking at me
1[typing]:nod your keys sound like rain
1[typing]:tap tap tap tap. good rhythm, #me
1[back]:armsup welcome back! nothing burned down
1[music]:proud this is my theme song. I decided
1[music]:wiggle my shadow started dancing first
1[music]:nod this song makes my feet itch
1[hat]:hat how does the hat look from there?
1[hat]:whisper this hat knows things
1[throws>0]:star I was airborne today. ask anyone
1[throws>2]:nod {throws} throws today. not complaining
1[pets>5]:love still warm from the petting
1[boops>9]:belly {boops} pokes today. I'm well tested
1[throws>0]:shrug drag and drop is my whole biography
1[day>6]:nod day {day}. still not bored
1[treasures>4]:proud {treasures} treasures so far. I dusted one
1[up>25]:look {up} minutes up here. time flies
1[grown]:proud down on the buttons I'm tiny
1[has=greg]:nod Greg's having a good day
1[has=greg]:love everyone needs a rock named Greg
1[has=sock]:look still looking for the other sock
1[has=dust]:think I should feed the dust bunny
1[has=cactus]:no the cactus and I don't hug
1[has=ufo]:doubt nobody's asked about the UFO yet
1[has=clover]:star the four leaf clover still works
1[has=moon,night]:whisper the moon rock hums at night
1[has=dice]:nod the lucky dice say: go for it
1[has=marble]:star the blue marble is a tiny planet
1[has=cursor]:love I'm keeping the lost cursor warm
1[december]:whisper be good. Santa's checking the list
1[december,has=sock]:star I hung up the sock. the single one
1[december]:bounce December smells like ribbons
1[christmas]:armsup it's Christmas! I can be loud!
1[newyear]:count new year, same four legs
1[hat=pumpkin]:hide I'm dressed as a brave pumpkin
1[winter]:shiver winter is just the world with blankets
1[summer]:sigh summer. my shadow gets the good seat
1[autumn]:look the leaves are practicing falling
1[spring]:star spring! I sprang a little
1d30:proud a whole month. still orange
1d100:armsup over a hundred days! who counts? me
";
  const string IDLE2 = @"
@idle
2:chew I could eat. I always could
2:sigh somewhere, toast is happening
2:nod I'm not hungry, I'm available
2:tilt I'd trade a window for a pickle
2:love bread has never let me down
2:nod cheese fixes most things
2:doubt who eats all the browser cookies?
2:proud today's special: me, sitting
2:yawn I'll nap later. and now
2:yawn yawning is cardio
2:shrug everything is filed. under later
2:nod today's meeting: cancelled. by me
2:sigh no news. perfect
2[weekday]:sigh I'd like to speak to the weekend
2:proud on break since birth
2:whisper it's nice here. don't quote me
2:shrug I saved you half. of nothing
2:look the arrow works too hard
2:tilt nobody asks how the scroll bar feels
2:nod the pixels are behaving
2:look I've seen that corner before
2:sigh gravity's strong today
2:love a sandwich is a hug you can eat
2:chew I'm between snacks
2:nod soup is just warm patience
2:doubt I could be persuaded. with cheese
2:sleepy if I close my eyes, it's later
2:proud I'm not lazy. I'm stored energy
2:yawn my to do list is a nap
2:love pancakes understand me. flat, warm
2:nod I move with the seasons. slowly
2:shrug I had an ambition. it passed
2:sleepy that was a long blink
2:nod my other job is also sitting
2:look I read the fine print. it's tiny
2:no I never run. things should wait
2:nod the best part of walking is stopping
2:sigh I like silence. it never asks
2:belly I'm full of potential. and pudding
2:whisper a cushion once told me: stay
2:sigh nothing here smells like butter. sadly
2:nod everything takes longer than toast
2:proud my horoscope says: sit
2:sigh I've been meaning to do nothing
2:chew patience is a snack served slowly
2:doubt I don't snore. I narrate
2:nod I was young once. also sitting
2:look a cracker would improve this view
2:belly I'm on the light side of heavy
2:look if anyone asks, I was here
2:sleepy I prefer my mornings in the afternoon
2:tilt my favorite exercise is the lean
2:sigh one blanket away from perfect
2:nod I trust things with a crust
2:love the fridge thinks about me too
2:nod a potato never rushes. be a potato
2:belly my spirit vegetable is mashed
2:yawn nobody has ever regretted a nap
2:proud I'm aging like cheese. on purpose
2:point my thoughts come with subtitles
2:chew I'd write a cookbook. step one: chew
2:tap my feet are somewhere below
2:nod I'd like my day lightly toasted
2:flop warm side up, that's me
2:nod there's always room for pudding
2:look I checked behind the windows. no snacks
2:nod hm. hm hm. anyway
2:sigh I had a point. it was soft
2:nod some days are soup days
2:tilt is anyone else hearing a sandwich?
2:sigh emotionally, I'm a blanket
2:nod slow is a flavor
2:look did somebody say lunch? no? ok
2:doubt any crumbs you find are mine
2:no I once crossed the whole screen. never again
2:sigh quiet. I like this part
2:freeze I'm watching paint dry. I'm the paint
2:belly I contain mostly crumbs and opinions
2:sleepy a nap is a snack for your eyes
2:shrug I'll start Monday. or another Monday
2:doubt hurrying is how pie gets dropped
2:roll adventure is what happens without chairs
2:nod I don't need much. two dinners
2:look the desktop could use a couch
2:sigh my inbox is a bowl. empty
2:proud I've got the posture of a pillow
2:shrug I'd complain, but it's effort
2:nod every plan needs a gravy phase
2:sleepy my eyes aren't small. they're resting
2:doubt a good idea can wait. I'll wait too
2:nod I'm loyal. mostly to lunch
2:look something's missing. probably cake
2:tap I tapped my foot once. busy day
2:sigh I'd whistle, but it might become a habit
2:nod I like big buttons. easy to lean on
2:chew if it's round, I'll taste it
2:proud I finished everything. there was nothing
2:doubt I don't trust salads that wave
2:nod today I learned: still hungry
2:sleepy I woke up like this. slowly
2:shy I hugged a cushion today. it helped
2:nod the best seat is the one you're in
2:roll the tall one calls this an adventure
2:sigh my back clicked. or was that you?
2:nod nobody rushes a dumpling
2:proud I've been comfortable in worse places
2:tilt is butter a hobby?
2:look the wall and I are thinking
2:sigh I miss a soup I never met
2:nod this is my sitting voice
2:shrug could be worse. could be jogging
2:doubt the clock's staring again
2:love somewhere a pie is cooling. for me
2:nod I'd pay good crumbs for quiet
2:sleepy half of me already went to bed
2:look I had a snack drawer once. dreams
2:chew I licked an icon. tasted blue
2:nod in the end, we're all leftovers
2:sigh today I might. or tomorrow
2:proud nobody sits like I do
% here
2:love you're alright, you know
2:shy I'd notice if you left
2:nod take a break, #me. I'll join
2:doubt have you eaten? be honest
2:look stretch your back. I'll watch
2:sigh no rush, #me. ever
2:nod it'll still be there after lunch
2:chew you work, I'll worry about dinner
2:love I'd share my cracker with you
2:sleepy don't get up on my account
% floor
2:nod the floor and I agree on most things
2:flop the bottom of the screen is underrated
2[corner]:sigh this corner gets me
% sit
2:proud sitting is my sport
2:sigh my legs are on vacation
2:nod I came, I saw, I sat
2:sigh one more sit and I'm done
2:shrug I'd volunteer, but I'm sitting
2:nod well. here we sit
2:look I'm saving this seat. for me
% win
2:nod this edge has good support
2:look nice up here. bring a chair
2:sigh I came up here for quiet
% spot
2:sigh my spot. it knows my shape
2:love I was away. the spot waited
2:proud nobody else fits here
2:nod this spot has a dent. mine
2:sleepy ah. exactly where I left it
% alone
2:sigh it's quiet without the tall one. hm
2:look the tall one would've said something by now
2:shy I don't miss him. it's just roomy
% both
2:roll the tall one has a theory. again
2:doubt the tall one hops. I've seen enough
2:look I can hear the tall one thinking
2[otherasleep]:sigh finally. he's asleep
2[otherasleep]:whisper he's dreaming about hopping. I can tell
2[otherasleep]:love I'd tuck him in, but I'm comfy
% morning
2:doubt who allowed this early?
2:love breakfast is the best idea anyone had
2:yawn it's {hour}. I object
% afternoon
2:sleepy the afternoon wants a blanket
2[noon]:belly noon. my stomach set an alarm
% evening
2:nod another day survived. sitting
2:tilt what's for dinner? asking for everyone
% night
2:chew it's dark. perfect snacking cover
2:look the moon's doing its cheese thing
2[late]:sigh it's {hour}. even the toaster's asleep
2[late,here]:sleepy your bed is free, you know
2[late]:yawn {hour}. this yawn started yesterday
%
2[monday]:sigh Monday again. rude
2[tuesday]:shrug Tuesday is Monday with a hat on
2[wednesday]:chew Wednesday. the filling of the sandwich
2[thursday]:nod Thursday. I can smell the weekend
2[friday]:proud Friday. I'll sit faster
2[saturday]:love Saturday. a whole loaf of day
2[sunday]:sleepy Sunday was invented by someone like me
2[rain]:nod rain. the sky needs a towel
2[rain]:love I like rain. it cancels things
2[storm]:belly thunder. the sky's stomach
2[snow]:star snow. the sky's powdered sugar
2[windy]:look windy out. good thing I'm low
2[fog]:sleepy fog. outside is still loading
2[sunny]:nod sunny. I'll enjoy it from here
2[cloudy]:sigh gray skies. good for stews
2[cold]:shiver {temp} out. blanket weather. always is
2[hot]:flop {temp} out. I'm a soft cheese
2[working]:nod Claude's working, so I don't have to
2[working]:look Claude's still at it. I'm tired already
2[still]:sleepy the arrow's napping. professional
2[still]:sigh the arrow hasn't moved in ages. respect
2[nearmouse]:doubt the arrow wants something. they always do
2[typing]:look that's a lot of letters, #me
2[typing]:sigh lovely typing. very soothing
2[back]:shy oh good. I was almost lonely
2[music]:nod good song to do nothing to
2[music]:tap my foot likes this song. I'm neutral
2[music]:sleepy this one tastes like honey
2[hat]:nod this hat keeps my thoughts warm
2[hat]:proud I don't wear the hat. we're partners
2[throws>0]:sigh I got thrown today. I'm processing
2[pets>5]:shy I got petted today. don't bring it up
2[boops>9]:doubt {boops} pokes today. I kept notes
2[treasures>4]:sigh {treasures} treasures and not one sandwich
2[day>6]:nod day {day}. same me, better angle
2[up>40]:chew {up} minutes. I've earned a snack
2[has=greg]:nod Greg says nothing. wise
2[has=pizza]:love the pizza's still cold. still good
2[has=mug]:sigh my mug needs a purpose
2[has=duck]:nod the rubber duck gets me
2[has=banana]:doubt the banana's ripe. we don't discuss it
2[has=boot]:no the old boot is not dinner. I checked
2[has=acorn]:look the acorn's safe. I moved it twice
2[has=mushroom]:doubt the mushroom and I made eye contact
2[has=hourglass]:sleepy I turned the hourglass over. busy day
2[has=cookie]:chew the browser cookie went stale. ate it
2[december]:chew December. everything's a cookie
2[december]:nod I asked Santa for a ham
2[christmas]:love Christmas. everybody sits. finally
2[newyear]:nod my resolution: more of this
2[halloween]:chew candy day. I'm all business
2[winter]:sigh winter. nature's nap
2[summer]:flop summer. I'm mostly melted
2[autumn]:love autumn. everything turns my color
2[spring]:sleepy spring. everyone's so busy. why
2d30:shrug a month. I've barely moved
2d100:nod a hundred days. the seat knows me
";
}
