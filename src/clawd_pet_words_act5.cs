// Clawd the desktop pet: what he says about the weather, at the edge of the screen, while he fishes, at home and when Claude is done
// (the acts: clawd_pet_play.cs, the first lines of each group: clawd_pet_actlines.cs), and more phone calls. What one can see:
//   rain = it really rains outside; he walks with an umbrella, rain.splash = both feet in a puddle, rain.end = he shook himself dry.
//   cold.start and hot.start = {n} is the real temperature outside (below 45, above 91). hot.shades = he has just put sunglasses on.
//   flake = he tries to catch a snowflake with his tongue.   deck.hello = he leans over the edge of the screen and waves down to where
//   deck, where the other Clawd is. deck.wait = he lies there and looks.   peek.boo = he jumps out from behind the edge.
//   fish = he sits on the edge of a window with a rod. fish.nibble = the line twitches. fish.bite = he pulls something up.
//   sweep = he sweeps in front of his house. home.in = he looks out of its window. home.move = it bumps inside.
//   cheer = Claude has finished something a moment ago and he throws a party.
static partial class Voice {
  const string ACTW5 = @"
@rain.start
1 drops! I felt a drop! umbrella out!
1 it's pouring outside! let's go for a walk!
1 the sky is leaking! somebody tell the sky!
1 rain means puddles! puddles mean me!
1 you hear that? it's the roof clapping!
1 the clouds are doing the laundry!
1 I've been waiting to use this umbrella!
1 wet outside! brave inside!
1 good day for ducks and me!
1 the whole world gets a shower today!
1 rain rain, come and play!
1 every drop came all the way down to see us!
1 my umbrella is bigger than my house! nearly!
1 the plants are having a party out there!
1 hold on, sky, I'm not ready! ok, ready!
1 it's raining! I smell adventure and wet socks!
1 look, I have a roof on a stick!
1 I'm not made of sugar! am I made of sugar?
1 gray sky, bright crab!
1 it's raining sideways out there! or I'm standing sideways!
1 one umbrella, four feet, let's go!
1 weather! real weather! come on!
2 rain. everybody stays in. so I go out
2 the sky is in a mood. I respect it
2 rain. the world's way of saying stay home
2 I like rain. nobody expects anything
2 there it comes. umbrella, do your one job
2 rain. the plants will be pleased. I'm not
2 I'm the only one who dressed for this
2 the best sound there is. free, too
2 it's coming down out there. I'll have a look
2 water from above. we should start charging
2 a short walk. a wet one. a good one
2 gray, wet and slow. my kind of weather
2 the garden's happy. the shoes aren't
2 if the sky can cry, I can take a walk
2 it's that kind of afternoon. whatever time it is
2 everybody runs from rain. it only wants to talk
2 umbrella up. mood up. slightly
2 the sky is leaking. nobody is fixing it
2 it rains, I walk, we don't discuss it
2 good. nobody can ask me to the beach now
2 I packed a roof. just in case. here's the case
2 one lap in the rain. it's good for the thoughts
@rain.splash
1 SPLASH! that one went up to my eyes!
1 I jumped in the middle! exactly the middle!
1 the puddle tried to hide! I found it!
1 the water jumped higher than me!
1 a direct hit! nothing left of it!
1 again! no! ok, maybe! again!
1 all four feet! at the same time! record!
1 my legs are taking a bath!
1 I made my own rain! from below!
1 puddle: gone! Clawd: soaked! worth it!
1 sploosh! that's the real word for it!
1 it was deeper than it looked! wheee!
1 every puddle has to be tested! it's my job!
1 the sky dropped it, I popped it!
1 good thing I don't wear shoes!
1 I'm a very small tsunami!
1 did it splash you? sorry! no, not sorry!
1 the fish weren't home!
1 plish! plash! PLOSH!
1 now there are ten small puddles! you're welcome!
1 I cleaned the floor! with a jump!
1 mom said no! mom isn't here!
2 there was a puddle. now there's a memory
2 I'm an adult. I just also like this
2 oh, that's cold. oh, that's good
2 splash. dignity can dry later
2 I saw it, I walked around it. no I didn't
2 my feet have been washed. that's this month done
2 it was in my way. it isn't now
2 the umbrella was for the top half
2 I felt seven years old for a second
2 wet up to the belly. it's all belly
2 don't tell the serious me
2 the puddle and I met in the middle
2 I weigh more than that puddle expected
2 somebody had to do it
2 splash. and now back to being gloomy
2 it looked so smooth. I couldn't leave it alone
2 for short legs that's a lake
2 I regret it in the toes. nowhere else
2 that's the noise I came for
2 one jump. ok, that was the one
2 I've had baths with less water
2 oops. on purpose
@rain.end
1 umbrella closed! hero home!
1 I shook it all off! did it hit you?
1 I'm dry! my feet aren't! mostly dry!
1 the rain and I are friends now!
1 forty drops hit the umbrella! zero hit me!
1 fresh air! wet air! same thing!
1 I'm so clean now! from the knees down!
1 that's how a walk should smell!
1 shake, shake, shake! like a dog! done!
1 now something warm and a story!
1 I gave three puddles a good day!
1 what a walk! everybody else missed it!
1 I squeak when I walk! listen!
1 back inside! the weather can have the rest!
1 good umbrella! go dry off!
1 I could hear every drop think!
1 the best shower with a roof!
1 I met no ducks! they were busy!
1 I brought some rain with me! it's on the floor!
1 soaked and happy, in that order!
1 it's still wet out there and I'm in here! ha!
1 I like the sky better when it's doing something!
2 I'm damp. in a good way
2 inside again. the rain can finish alone
2 that did me good. I'll deny it
2 shaken, not dried
2 my legs dripped the whole way back
2 the umbrella worked. somebody finally did their job
2 now a blanket, and that sound on the roof
2 I was only grumpy before. now I'm wet too
2 cold feet, clear head. fair trade
2 a dry spot. I'll never leave you again
2 the walk was wet. the thinking was good
2 rain's nice when you can stop it by going in
2 I left the mud outside. most of it
2 it still smells like rain. good. leave it
2 well, that's my outdoors for the season
2 I'm drying. please don't disturb the process
2 the clouds gave it their all
2 back where the weather can't find me
2 no puddle left unvisited. by accident
2 a small towel would fix everything now
2 folded up the roof. put away the sky
2 wet weather, dry humor. I'm home
@cold.start
1 it's {n} out there! somebody knit me a house!
1 {n} degrees! even the snowmen went inside!
1 {n}! I need a sweater for each leg!
1 brrr! {n} degrees! my shadow is shivering!
1 {n} degrees outside! penguin weather!
1 it's {n}! quick, everybody into one blanket!
1 {n}! I'm wearing everything I own! it's this!
1 {n} degrees! that's for ice cream, not for me!
1 it's only {n}! somebody close the outside!
1 {n}! even my blinks are frozen!
1 {n} degrees! I ran inside and I was already inside!
1 brrr! {n}! cocoa, I need you!
1 {n} degrees out there! brave, but brrr!
1 {n}! who left the fridge open? the whole sky?
1 {n} degrees! hop, hop, hop! keeps you warm!
1 it's {n}! my legs are four icicles!
1 {n} outside! today I hug the radiator!
1 {n} degrees! I'm shaking like a jelly!
1 only {n}! the outside is a fridge!
1 {n}! I put a scarf on my scarf!
1 {n} degrees! perfect weather! for soup!
1 it's {n}! I'm freezing in advance!
2 {n} degrees. I knew leaving bed was wrong
2 it's {n} out there. I'm in here. good system
2 {n}. that's not a temperature, that's an insult
2 {n} degrees. my blanket was right about everything
2 {n}. the cold has started without asking me
2 {n} outside. even my thoughts have goosebumps
2 it's {n}. I'll be a pile of scarves until spring
2 {n} degrees. nobody open anything
2 {n}. I don't shiver. I vibrate with dislike
2 {n} out there. this is why houses were invented
2 {n} degrees. and people jog in that
2 it's {n}. I'm canceling the outside
2 {n}. my left side is winter already
2 {n} degrees. I'd complain, but my mouth is frozen
2 only {n}. somebody warm that up, please
2 {n}. the weather needs a hug. not from me
2 {n} degrees. even my cocoa shivers
2 {n} outside. I looked at the number and got cold
2 {n}. bears sleep through this. smart animals
2 {n} degrees. time for the serious scarf
2 it's {n}. every window is now a wall to me
2 {n}. I want a hot drink and an apology
@hot.start
1 {n}! I could fry an egg on my head!
1 {n} degrees! my legs are sticking to the floor!
1 it's {n} out there! the sun is showing off!
1 {n}! I'm a melted crab! a puddle with eyes!
1 {n} degrees! even the ice cream went inside!
1 wow, {n}! that's not weather, that's an oven!
1 {n}! somebody fan me! ok, I'll fan me!
1 {n} degrees! all four feet are cooking!
1 it's {n}! the birds are walking!
1 {n}! I need a pool! a bucket! a wet spoon!
1 {n} degrees! my shadow is looking for shade!
1 {n} outside! hello, desert!
1 {n}! I'm not lazy! I'm slow cooking!
1 {n} degrees! don't hug me! ok, quickly!
1 it's {n}! who turned the planet up?
1 {n}! my brain is a warm pudding!
1 {n} degrees! lemonade! LEMONADE!
1 {n} out there! cactus weather!
1 {n}! that's a lot of degrees! we only need half!
1 phew, {n}! and I can't take my coat off!
1 {n} degrees! I hear the sidewalk sizzling!
1 it's {n}! today I walk only in shadows!
2 {n}. I'm not moving until October
2 {n} degrees. I'm becoming one with the floor. literally
2 it's {n} out there. no wonder nobody waves
2 {n}. my personality is evaporating
2 {n} degrees. lay me down in the vegetable drawer
2 {n}. too hot for opinions
2 {n} outside. the sun should mind its own business
2 it's {n}. I'd sigh, but it's warm air
2 {n} degrees. I didn't sign up to be baked
2 {n}. I'm a slow roast with a bad mood
2 {n} degrees. the only good place is under something
2 {n} out there. I'll go when it's a normal number
2 {n}. even my jokes are dry
2 {n} degrees. wake me when there's a breeze
2 {n}. soon I'm a puddle with eyes
2 {n}. whoever likes this is a lizard
2 {n} degrees. I'm sweating and I'm sitting
2 {n}. ice cubes. in a bowl. me in the bowl
2 {n} outside. I've seen soups with less heat
2 {n} degrees. let's all lie down and say nothing
2 {n}. my cocoa days are on hold
2 it's {n}. I'm a candle and I've been lit
@hot.shades
1 oh yes! now the sun has to look at me!
1 I look like a movie star on vacation!
1 the world is dark and I am cool!
1 deal with it! that's what they say, right?
1 now nobody can see where I'm looking! at snacks!
1 too bright? not anymore!
1 sunglasses on, problems off!
1 I'm a secret agent! at the beach!
1 everything looks like evening! cool evening!
1 agent Clawd, ready for the pool!
1 how do I look? don't answer! I know!
1 my eyes are in the shade! the rest will follow!
1 coolest crab in the whole heat!
1 I should have done this ten degrees ago!
1 somebody play a guitar! slowly!
1 they make me two feet taller! inside!
1 I'm so cool now, I'm nearly cold!
1 where's my tiny umbrella drink?
1 shades! the hat for eyes!
1 now I can nap and nobody knows!
1 the sun saw me and got shy!
1 yeah! summer can start now! I'm dressed!
2 there. now I'm mysterious and warm
2 dark glasses. I can close my eyes in public
2 it's still hot, but now it's stylish
2 finally, an evening I can wear
2 I can't see much. I like it
2 no pictures. ok, one
2 this is what I look like to the sun. unimpressed
2 I'm on vacation. from here to here
2 nobody can read my eyes now. they say nap
2 much better. the heat can talk to the glasses
2 I look expensive. don't check
2 the brightness is somebody else's problem now
2 all I need now is a wall to lean on
2 less light, less talk, more shade
2 cool on top. melted below
2 the older I get, the bigger the glasses
2 they hide my worst mornings, too
2 I'm not grumpy. I'm famous
2 everything has a nice tea color now
2 two small windows with the curtains closed
2 now I only squint for fun
2 don't wake me. I mean, don't bother me
@flake.start
1 here comes one! tongue ready!
1 free ice from the sky! small portions!
1 I'll get you, little star!
1 one flake, one crab, one tongue!
1 aaaa! I'm talking with my mouth open!
1 watch the pro! step one: open!
1 every flake is different! I want to taste them all!
1 I need the one with the most points!
1 hold still, sky! I'm aiming!
1 a snack that comes to you! finally!
1 I trained for this all summer! with raindrops!
1 which one is it? that one! no, that one!
1 closer! closer! a bit to the right!
1 the trick is to look like a chimney!
1 I'm a flower! a snow flower!
1 mouth: open! eyes: up! feet: excited!
1 fluffy one at the top! that's mine!
1 snowflakes have no calories! they have six arms!
1 come to Clawd!
1 first one of the day tastes the best!
1 it's falling so slowly! this will be easy!
1 I call it winter popcorn!
2 I'm not catching a cold. I'm catching a flake
2 one small cold thing, please. to go
2 let it come to me. most things do, in time
2 it's falling anyway. I might as well be under it
2 nobody look. my tongue's out
2 free food. slow, cold, free food
2 a flake has no idea what's waiting for it
2 mouth open. just like at the dentist
2 I'm waiting for a big one. no rush
2 light lunch. very light
2 the sky is serving. I'm seated. well, standing
2 patience, tongue. it's drifting
2 winter owes me something. a flake will do
2 I've eaten worse things that fell down
2 no two alike, they say. I'll check
2 a bit left. a bit more. it's a dance
2 I pretend to yawn. then I strike
2 this looks silly. it is. continue
2 snow should come with syrup
2 my mouth is a runway now
2 fine dining. dress warm
2 it only takes one good one
@flake.miss
1 it went around me! it steered!
1 nooo! it landed on my eye!
1 my tongue was two seconds late!
1 that one had wings!
1 it's on my head! that doesn't count!
1 sneaky! very sneaky, snowflake!
1 I ate air! cold air!
1 it said no thank you!
1 I was looking at another one! rookie mistake!
1 the wind helped it! that's cheating!
1 ok! more tongue! wider! again!
1 bye, flake! you'd have been delicious!
1 it tickled my cheek and left!
1 my mouth was in the wrong place! again!
1 it went left! they never go left!
1 too soft! too quick! too small!
1 the next one is mine! I've told it!
1 I need a longer tongue for this!
1 it saw my face and chose the floor!
1 one point for winter!
1 ah! I closed my mouth too early!
1 slippery little star!
2 it chose the floor. I'd have done the same
2 so close I could taste it. I couldn't
2 my tongue is cold for nothing
2 that one had other plans
2 it looked at me and drifted. I know that feeling
2 missed. my mouth was too polite
2 the flake wins. it weighs nothing and it wins
2 it fell past me. like a good idea
2 no. fine. there are more where that came from
2 I moved. it moved. nobody ate
2 a waste of a perfectly good open mouth
2 it landed on my foot. my foot didn't care
2 I'll stand still. let them come
2 that was dessert, and it walked away
2 I'm too slow for snow. that's slow
2 the smallest thing in the world said no to me
2 wrong flake anyway. too pointy
2 I blinked. winter used it
2 it's harder than it looks, eating weather
2 I've been looking up so long, I forgot down
2 it went the scenic route. around my face
2 next. the kitchen is still open
@flake.got
1 YES! right on the tongue!
1 it melted before I could say hello!
1 crunch! no crunch! just gone! but I had it!
1 my tongue is a tiny ice rink!
1 mmm! it tastes like up there!
1 I caught the sky! a small piece!
1 it was a fancy one! with stars on the ends!
1 one down! a million to go!
1 it fizzed! it really fizzed!
1 brrr! yum! brrr!
1 I ate a snowflake! I'm part snowman now!
1 tastes like cold and a little bit like cloud!
1 champion of the tongue!
1 got you! fair and square and round and pointy!
1 it went pling! on my tongue! pling!
1 the smallest ice cream in the world!
1 I didn't even chew!
1 so THAT'S what winter tastes like! water!
1 five stars! six points!
1 somebody write it down: caught one!
1 it's gone already! did that happen? it did!
1 I made a wish on it and ate it!
2 there. winter, in one bite
2 mm. notes of cloud. a hint of nothing
2 caught it. it didn't fight much
2 a full meal, for somebody tiny
2 it's water with ambitions. good, though
2 cold, quick, gone. my favorite kind of guest
2 worth the stiff neck. nearly
2 my tongue feels rich
2 I'd order it again. smaller plate
2 delicate. unlike me
2 it was unique. now it's lunch
2 it melted. so did I, a little
2 got one. don't clap. they're shy
2 the chef up there knows what he's doing
2 a snack that cleans up after itself
2 light, fresh and free. three out of three
2 that one was meant for me. it said so
2 it tasted like being six
2 I'll have the rest delivered
2 crisp. with a soft finish
2 and now something hot, to be polite to my tongue
2 I ate one. a million left for you
@deck.hello
1 hi, Squinty! it's me! up here!
1 yoohoo! look up! further up!
1 is it good down there? it's great up here!
1 hello, buttons! hello, Squinty!
1 I'm so high up, you look like a cookie!
1 hey! come to the edge! wave!
1 can you hear me down there?
1 hi hi hi! I miss you a tiny bit!
1 greetings from the big screen!
1 how's the weather down there?
1 I see you, Squinty! stop pretending to sleep!
1 I walked all the way here to say hi!
1 ahoy, down there!
1 guess who! it's me! I couldn't wait!
1 you still have my blanket, right?
1 hey! save me a warm button!
1 I'd throw you a cookie, but I ate it!
1 come up! there's so much room!
1 echo! echo! no? just hello, then!
1 look how tall I am from there!
1 Squinty! it's bigger than we thought up here!
1 I'm only checking! everything ok? ok!
2 hey, tall one. still tall?
2 I'm only looking. I didn't miss you. much
2 don't get up. I'm just checking you're there
2 hello down there. it's quiet without you
2 are you keeping my spot warm? good
2 so that's where the noise went. good
2 psst. you left your side a mess
2 wave if you're bored. I'll wave too
2 hey. it's fine up here. a bit big
2 I said hello. I expect one back by dinner
2 you look small. it suits you
2 don't touch my snacks down there. I counted
2 hello, old box. hello, tall one
2 I'd come down, but it's a whole thing
2 evening. or morning. I can't tell from here
2 how's downstairs? still flat?
2 I'm leaning over the edge for you. appreciate that
2 no news. just hello. that's the news
2 you there? of course you're there. ok
2 your head is dusty from up here
2 a wave. that's all you get. fine, two
2 come up some time. bring food
@deck.wait
1 he's down there and I'm up here! so strange!
1 I could drop a crumb on you! I won't!
1 one of those buttons goes ping! I remember!
1 it's like looking at my old school!
1 I used to think that was the whole world!
1 I see Squinty! he's doing nothing! typical!
1 it's a long way down! good thing I'm brave!
1 if I drop something, he has to bring it up!
1 it glows down there like a tiny city!
1 I wonder if he's looking up right now!
1 I know every button by its first name!
1 so that's what we look like from up here!
1 the best view in the house! of the other house!
1 I'll tell him about it later! all of it!
1 hey, that shelf is new! or I never noticed!
1 you can see two worlds from this edge!
1 he pretends he's not waiting for me! he is!
1 it's so neat down there!
1 from up here I could count us! one! and one!
1 maybe he'd like it up here too!
1 all those lights and one sleepy crab!
1 I can hear it humming! it's saying hi!
2 so many little windows. one has him in it
2 it looks cozy. I won't say it out loud. oh
2 funny. I complained the whole time I lived there
2 he's down there making plans. I can feel it
2 nice buttons. no draft. I had it good
2 I could go back any time. any time. not now
2 the tall one is probably counting something
2 it's a small place. it was enough
2 I lie here. I look down. that's the program
2 so that's where all the clicking comes from
2 he's busy down there. or he's napping. same
2 it's warm down there. electric warm
2 everybody down there has a job. poor things
2 I like looking at it. living there is different
2 you don't see how small home is until you're out
2 my old corner is still free. good to know
2 he waves too much. I like it. a normal amount
2 from here it all looks like it's sleeping
2 he's down there. somebody has to stay up here
2 a few inches down. it feels like another country
2 it blinks. it always blinks. good night, basement
2 I'll go home some day. it's right there. no rush
@peek.boo
1 BOO! I was here the whole time!
1 boo! did you jump? a little?
1 BOO! scariest crab in town!
1 guess who! it was me! again!
1 ta-daaa! I'm back from behind!
1 BOO! did your heart do a hop?
1 peekaboo! I see everything!
1 I snuck up on you! from the side!
1 RAAAH! I'm a monster! no, it's Clawd!
1 surprise! nobody expects the edge!
1 BOO! that was a quiet one! want a loud one?
1 there's a whole nothing back there! boo!
1 hello from the other side! of the screen!
1 BOO! ok, you can breathe again!
1 look who's here! look! it's me!
1 I was a ghost! now I'm a crab!
1 boo boo boo! three for one!
1 I counted to ten back there! BOO!
1 GOTCHA! admit it! a little gotcha!
1 did you think I was gone? never!
1 BOO! I practiced that all day!
1 here I am! did you look for me?
2 boo. there. I made an effort
2 it's me. sorry. it's always me
2 BOO. I don't do that often. enjoy
2 I hid for this. so, boo
2 surprise. I'm as shocked as you
2 boo. that's my cardio for today
2 I was behind the edge. it's peaceful there
2 you thought I left. I'm not that lucky
2 peek. a. boo. in that order
2 BOO! oh. that was louder than I planned
2 don't scream. it's only me
2 I came back. there were no snacks back there
2 boo, as they say
2 boo. sorry. I scared myself too
2 I waited so long for this moment. worth it
2 ha. your face. I assume
2 I live off the edge now. kidding. boo
2 did it work? you can tell me later
2 hello again. I was being mysterious
2 boo. I also do birthdays
2 guess which one of us was hiding
2 it's dark behind the screen. boo to that
@fish.start
1 line in the water! well, in the air! same thing!
1 today I'll catch the big one! I told everybody!
1 quiet! they can hear you think!
1 I'm using a crumb as bait! a good crumb!
1 fishing is just waiting with a stick!
1 the best spot on the whole window!
1 come on, fishies! dinner's up here! I mean, hello!
1 deep down there swims something huge! I feel it!
1 rod: check! patience: some! let's go!
1 my legs dangle, my line dangles! very relaxing!
1 every fisherman needs a story! I'm making mine!
1 last time it was this big! ok, this big!
1 one line, one crab, one big sea of desktop!
1 plop! now we wait! is it done yet?
1 the sea is calm today! it's a screen, but still!
1 the fish don't know what's coming! me neither!
1 I whisper, because fish have ears! do they?
1 what's down there? let's ask with a hook!
1 captain Clawd goes fishing!
1 I'm not bored! I'm hunting very slowly!
1 the line is in! I'm basically a professional!
1 if I catch a boot, I need three more!
2 a stick, a string and no phone. good day
2 I'm not waiting for a fish. I'm just waiting
2 the fish can take their time. so can I
2 finally a sport where nothing happens
2 my bait is a rumor of a cookie
2 legs down, line down, voice down
2 I fish for peace. a trout would be fine too
2 one of us is hungry. let's see who bites first
2 the sea looks a lot like a desktop today
2 a good seat and an excuse to stare
2 I don't need to catch anything. but if I must
2 it's quiet work. I'm qualified
2 patience, they call it. I call it Tuesday
2 whatever's down there, no hurry. I packed lunch
2 the trick is to want nothing. and a sharp hook
2 gone fishing. I always wanted to say that
2 it's not laziness if you hold a rod
2 I give it an hour. or until I nod off
2 let's see what the deep has for dinner
2 the line is in. my work is done
2 no fish so far. excellent start
2 a rod makes sitting look like a plan
@fish.nibble
1 ooh! the line said hello!
1 don't breathe! don't breathe! ok, breathe!
1 come on, bite! it's good crumb!
1 something's down there and it's curious!
1 it tugged! a tiny tug! did you see?
1 there! no! there! no! hmm!
1 he's just tasting! that's how it starts!
1 shhh! it's right under us!
1 I felt it in my paw! like a tickle!
1 big fish or small wave? big fish!
1 steady! steady! don't scare it!
1 one more nibble and you're mine!
1 it's testing me! I pass every test!
1 I think it's reading the hook!
1 oh oh oh! no. oh! no
1 the string is wiggling! strings don't do that alone!
1 somebody's knocking on my line!
1 be cool, Clawd! be so cool!
1 it's thinking about it! I can feel it think!
1 a kiss! the fish kissed my hook!
1 so close! my heart is a drum!
1 wait for it! waaait for it! nope!
2 it nibbles. I know that move. I invented it
2 somebody's window shopping down there
2 a tug. a small one. like a polite question
2 you can have the bait. just come with it
2 the line moved. or I did. or the world
2 it's not hungry, it's curious. worst kind
2 don't look. it can tell when you want it
2 hm. a fish with doubts. I get it
2 a nibble is not a dinner. but it's a start
2 it took a bite and left a review
2 easy. let it think it's winning
2 there it was. and there it wasn't
2 it's playing with its food. so am I
2 smart fish. annoying, but smart
2 I nearly stood up. nearly
2 that woke me up. I wasn't asleep
2 something's down there. it has good taste
2 twitch. twitch. nothing. story of my day
2 I felt that. it felt me. we both let go
2 come back. I have crumbs and time
2 it's deciding. take your time. I have all night
2 one sniff and gone. picky little thing
@fish.bite
1 PULL! PULL! PULL! it's pulling back!
1 fish on! FISH ON!
1 it's strong! it's so strong! I'm stronger! am I?
1 I'VE GOT IT! or it's got me!
1 the big one! it's the BIG one!
1 hold on, window! HOLD ON!
1 come to papa! up you come!
1 my arms! my beautiful arms! PULL!
1 whoa! what IS it?
1 it's coming up! it's coming! it's heavy!
1 it bit! it bit! it BIT!
1 don't let go! that's me talking to me!
1 it's a whale! or a shoe! let's see!
1 reel! reel! reel! this is unreal!
1 HA! I told you I'd get one!
1 the rod is bending! bend, rod, don't break!
1 tonight we feast! or wear it!
1 everybody up here! come look! I need help!
1 I can see it! no! yes! no! almost!
1 heave! ho! heave! ho!
1 it's fighting! good! I like a good fight!
1 yes yes yes! up, up, UP!
2 oh. OH. it wants something
2 it's pulling. I don't like being pulled
2 I wasn't ready. I was enjoying the nothing
2 HEAVY. either a fish or a fridge
2 hold still, dinner!
2 come on, you wet mystery!
2 one of us is getting wet!
2 my nap! it bit my nap!
2 it's a big one. ask my back
2 so there IS something down there!
2 got you. or you've got me. we'll see
2 slow. slow. SLOW, I said!
2 up. up. come up. I'm not coming down
2 HNNG. this better be tasty
2 all right! all right! I'm awake!
2 it fights like it has somewhere to be
2 oof. what did you eat down there?
2 that's more than a nibble!
2 I asked for a trout. this feels like a truck
2 my weight against its weight. finally a use
2 don't break, string. I believe in you
2 finally! and now I have to work for it!
@sweep.mid
1 where does all this dust come from?
1 left! right! left! right! I'm a broom with legs!
1 I found a crumb from last week! hello again!
1 the dust flies up and sits right back down!
1 my arms are getting longer from this!
1 I'm sweeping so fast, the floor gets dizzy!
1 phew! a floor is wider than you think!
1 this dust has been here longer than me!
1 my broom and I are a dance team!
1 hey! that's my footprint! I like that one! ok, bye!
1 a small break! dust, stay where you are!
1 guests could come any second! you never know!
1 swish, swish! listen how good that sounds!
1 I sweep, so the crumbs learn respect!
1 there's sand here! from the beach we don't have!
1 one half is shiny, one half is Tuesday!
1 the house is watching! I must do it properly!
1 I'm nearly a grown-up! with a broom!
1 I could draw in this dust! I did! a crab!
1 under here it's a whole new country!
1 cleaning is treasure hunting with a boring map!
1 my nose is full of floor!
2 I moved the dust from here to there. progress
2 I swept this last year. it didn't last
2 who walks here so much? me. I'll have a word
2 the broom is older than the dirt
2 a break. the dust can think about what it did
2 crumbs. mine. all of them. no comment
2 nobody sees it until I stop doing it
2 I found a second floor under the first one
2 there's a lot of me in this dust
2 sweeping. it's walking with a grudge
2 it comes back. it always comes back. so do I
2 my arm hurts in a tidy way
2 half clean. that's the honest half
2 the dust and I had an agreement. I broke it
2 this is what weekends are for, they say. who says
2 I could stop here and call it a pattern
2 every sweep finds a new old thing
2 I sweep, it comes back. we're both stubborn
2 a house is mostly floor. sadly
2 the wind did this. or the tall one. or me
2 I lean on the broom. it's part of the process
2 swish. sigh. swish. sigh. housework
@sweep.end
1 you can see your face in it! hi, face!
1 the dust has left the building! this one's mine!
1 that floor is ready for a dance!
1 I need a medal and a dustpan!
1 look how it shines! put on sunglasses!
1 the cleanest front yard on the whole screen!
1 nobody spill anything! ever again!
1 done! even the corners! two of them!
1 my house is smiling! look at it!
1 good broom! back behind me with you!
1 so clean I could eat off it! I will!
1 fresh! tidy! gone in an hour! but fresh!
1 come over, everybody! it's finally clean!
1 ha! take that, crumbs!
1 all clean! now I can make a new mess!
1 I feel ten pounds lighter! that was the dust!
1 a tidy yard and a proud crab!
1 not one speck! one speck! got it!
1 the ants will need a new supermarket!
1 ready for visitors! and for pictures!
1 I did it before anybody asked!
1 clean floor, happy feet! all four!
2 there. company can come. please don't
2 it's clean. I'll remember it like this
2 done. now I live in a museum
2 the floor looks younger. I look older
2 that'll hold until I eat something
2 clean enough to be embarrassed about my feet
2 I did it. I'll mention it for weeks
2 tidy. now nobody can find anything
2 the broom goes back in the dark, where it's happy
2 good. now I'll sit in the middle and guard it
2 a clean doorstep. says a lot. none of it true
2 I put the last crumb where it belongs. in me
2 looks better. smells like effort
2 that was the fun part. there was no fun part
2 all swept. all tired. all yours
2 my grandmother would nod. once
2 now it's too nice to walk on. I'll stay here
2 the dust will be back. I gave it my address
2 spotless is a strong word. it's nice
2 I'd admire it longer, but my back is done
2 there. I've earned a crumb. careful
2 a clean house and a dirty broom. fair deal
@home.in
1 my window! my view! hi, out there!
1 nobody can see me in here! can you?
1 it's small, but it's all mine!
1 I have a door AND a window! I'm rich!
1 it smells like cookies and me!
1 my castle! with a mat!
1 I know where everything is! there's one of everything!
1 cozy! like a hug with a roof!
1 I can touch all the walls at once! nearly!
1 who's home? me! I'm home!
1 I waved to myself in the mirror! he waved back!
1 rain can't get in! monsters can't get in! only me!
1 everything in here is exactly my size!
1 I'm looking out of my window! neighborhood watch!
1 my own front door! I could slam it! I won't!
1 the best house on the street! the only one!
1 I built this! well, some of it!
1 one bed, one chair, all mine!
1 I'm inside my inside!
1 I keep a cookie under the bed! oops!
1 I have a thinking corner in here! two, even!
1 knock if you need me! I'll pretend to be busy!
2 door closed. world closed
2 I'm in. don't wait up
2 four walls and no questions
2 my own ceiling. I missed it
2 there's one chair. it's mine. perfect
2 nobody rings, nobody knocks, nobody needs. bliss
2 it's not big. neither are my plans
2 I'll look out of the window and disapprove of things
2 smells like yesterday. I like yesterday
2 the kettle's on. in spirit
2 I pay no rent. that's why I'm so relaxed
2 a roof. the most underrated thing over my head
2 in here I'm not short. I'm the tallest
2 everything's where I dropped it. home
2 I see you out there. you can't prove I do
2 the world is big. my house is not. perfect
2 slippers on. in my mind. I'd need four
2 the best part of going out is this
2 quiet house, loud fridge. I live here
2 I could stay in here until next week
2 my door's shut. that's my status
2 inside. where all the good naps are
@home.move
1 the bed goes here! no, there! no, here!
1 that was the shelf! it was old anyway!
1 I'm making room for a trophy I don't have yet!
1 bump! sorry, wall!
1 the bed won't fit through the door!
1 from there I can see the door AND the snacks!
1 I'm an interior designer! that means pushing!
1 crash! nothing! everything's fine in here!
1 the lamp is on the floor now! modern!
1 I moved it back! it was better before!
1 one push and the whole room turns around!
1 don't come in! it's a surprise! for me too!
1 heave! ho! who bought such a heavy chair? me!
1 my rug has a new favorite place!
1 the couch is stuck! so am I! together!
1 oops! that vase was ugly! now it's many!
1 everything goes left! it's a left kind of day!
1 I found my old hat behind the closet!
1 there! more space! where did the chair go?
1 I put the plant by the window! it said thanks!
1 new room, same walls! magic!
1 nearly done! I only made it worse twice!
2 it looked wrong there. now it looks wrong here
2 I moved the bed closer to the bed. perfect
2 that noise was furniture. and a small part of me
2 my chair has seen enough of that corner
2 I don't own much, and all of it is heavy
2 thud. it's fine. it was on its way down anyway
2 the wardrobe and I aren't speaking
2 somebody left a table exactly where I was walking
2 one inch further. big difference
2 same house, new spot. the house needed it
2 don't worry about that sound. I don't
2 the shelf gave up. I understand the shelf
2 I'm rearranging. it's cheaper than moving out
2 now the light hits my nap spot. genius
2 the whole house moved. my back noticed
2 the chair won. it stays
2 ow. found the lamp
2 that's enough change for this decade
2 everything I push pushes back
2 now I can't get to the door. good
2 I turned the picture around. it needed a break
2 if you hear a crash, I'm decorating
@cheer
1 it's done! it's DONE! dance with me!
1 hooray for Claude! hooray for you! hooray!
1 confetti! I had confetti ready! for hours!
1 another one finished! we're on fire! the good kind!
1 hip hip! that's my part! you say the rest!
1 YES! that's what I call work!
1 done and done! party time! small one!
1 everybody jump! I'll start!
1 Claude did it! I watched! we did it!
1 woohoo! put that on the fridge!
1 finished! I'm so proud, I could pop!
1 a round of cookies for everybody!
1 I knew he could do it! I always knew!
1 bells! whistles! confetti! me!
1 job done! high fives for all!
1 victory lap! very small lap!
1 this calls for a flip! or two!
1 it's finished and it's beautiful! probably! go look!
1 best team in the world! let's go again!
1 let me hear you say yay!
1 ta-ta-ta-taaa! done!
1 hurrah! that's old for hooray!
2 done. somebody dropped confetti. it was me
2 HOORAY. ok. that's my loud voice for today
2 good job, Claude. consider your hand shaken
2 a finished thing. rare and lovely
2 one jump. for morale
2 yes. fine. I'm happy. look
2 it's done and nobody cried. party
2 I threw confetti. I'm not sweeping it up
2 good job, everybody who isn't me
2 I'm cheering. this is what it looks like
2 that's one less thing. hooray for less
2 to Claude. and to sitting down again soon
2 another one in the books. nice books
2 look at that. work that ends
2 hip hip. you know how it goes on
2 I got up for this. it was worth it
2 finished. the good kind of finished
2 party. short, sweet, with crumbs
2 bravo. I don't say that every day
2 I don't dance for nothing. this is something
2 a small hurray from a small box
2 there. done, dusted, celebrated
";

  // one side of a phone call; ~ = the other side talks. Which one comes next: the one he had longest ago (PickCall)
  const string CALLS1 = @"
@@call:clock1
1 hello! what time is it?
~
1 no, I know what my clock says
~
1:doubt my clock says yes
~
1 I took it apart to see where the time is
~
1:sigh in four bowls now
~
1:nod ok. I'll wait for noon and start again. thanks!
@@call:weather1
1 hi! is that the weather office?
~
1 I'd like to order some snow
~
1:gasp you can't? who does?
~
1 up there? do they have a phone?
~
1 what about a small rainbow?
~
1:nod I'll take whatever's left over. bye!
@@call:zoo1
1 hello, zoo! do you have a crab?
~
1 no no, I don't want one. I am one
~
1 I'm calling about the job
~
1:star I can wave with both arms!
~
1 in a glass box? all day?
~
1:laugh I already do that! but at home! bye!
@@call:wrong1
1 hello, Clawd speaking!
~
1 no, there's no Barbara here
~
1:doubt are you sure I'm not Barbara?
~
1 what does she look like?
~
1:gasp that does sound like me
~
1 I'll go check the mirror and call you back!
@@call:record1
1:star hello, world record people!
~
1 I want to report a record
~
1 I looked out of a window for a whole day
~
1 no, a new one! a different window!
~
1:sigh a man in Peru? how long?
~
1 eleven YEARS?
1:nod ok. tell him well done. bye
@@call:library1
1 hi! I still have your book
~
1 the one about the whale
~
1 for a while now
~
1:gasp how much is that in cookies?
~
1 and if I bring cookies for everybody?
~
1:laugh worth asking! see you Monday!
@@call:train1
1 hello! one ticket, please
~
1 to the end
~
1 which end? the nice one
~
1:star the sea? it goes to the SEA?
~
1 and does the window open?
~
1:nod then two tickets. one is for my hat
@@call:friend1
1 it's me! what are you doing?
~
1 me too!
~
1 no, you hang up
~
1:laugh no, you!
~
1 ok, together. one, two
~
1:laugh you're still there!
1 so am I! ok, really now. bye!
@@call:inventor1
1 hello, is this the office for inventions?
~
1 I invented a spoon with a lid
~
1 for soup on the go
~
1:doubt a cup? what's a cup got to do with it?
~
1:gasp oh. OH
~
1 then I also invented the cup. goodbye!
@@call:cocoa2
2 yes, hello. my cocoa is empty
~
2 no, it was full before
~
2 I drank it. that's how it got empty
~
2:sigh I know it's not a repair service
~
2 I just wanted to tell somebody
~
2:nod thank you. that helps. you too
@@call:gym2
2 hello. I'd like to cancel my membership
~
2 I've never been there. that's right
~
2 four years
~
2:doubt a free trainer? for me?
~
2 does he come to the house? does he bring chairs?
~
2 no? then we're back at the beginning
2:nod cancel. my regards to the machines
@@call:neighbor2
2 hello. it's about the noise
~
2 no, there isn't any. that's what worries me
~
2 your door always goes bang at six
~
2:gasp a new door? congratulations
~
2 please bang it sometimes. so I know you're fine
~
2:nod you too. talk soon
@@call:order2
2 the usual, please
~
2 yes, it's me again
~
2 no, still nobody else. all of it for me
~
2:sigh one fork is enough
~
2 how long?
~
2 I'll be here. I'm always here
@@call:survey2
2 hello. no, I have time. sadly
~
2 on a scale from one to ten?
~
2 a chair
~
2:doubt you said pick anything
~
2 very happy. somewhat happy. what's below that
~
2:nod put me down for sitting. bye
@@call:aunt2
2 hello, auntie
~
2 yes, I'm wearing something warm
~
2 a hat counts
~
2 no, I haven't met anybody. I've met a snail
~
2:laugh no, he moved too fast for me
~
2 I'll visit. in spring. one of them
2 yes. love you too. don't tell anyone
@@call:lottery2
2 yes, speaking
~
2 I won? I didn't play
~
2:doubt and I only have to send you money first
~
2 I see. how about this
~
2 you keep the money and I keep my nap
~
2:laugh a pleasure doing business
@@call:plumber2
2 hello. there's a drip
~
2 every four seconds. I named it
~
2 no, it's not in the kitchen. it's in my head
~
2:sigh a song. it's been stuck there since Tuesday
~
2 you know it too? how does it end?
~
2:nod ah. it doesn't. thank you
@@call:doctor2
2 hello, doctor. it's my legs
~
2 no, they don't hurt. there are four of them
~
2 is that a lot?
~
2:gasp you've only got TWO?
~
2 and you walk like that? every day?
~
2 lie down, doctor. I'll bring you some tea
";
}
