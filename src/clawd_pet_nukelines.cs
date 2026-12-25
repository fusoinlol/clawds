// Clawd the desktop pet, the toy box: what they say about the big green thing with the red button. The whole joke is that they have
// no idea. So before it goes off nobody ever says what it is, nobody says it is dangerous, and nobody is afraid of it; and afterwards
// they get the wrong idea about what happened. 1 = the tall one, 2 = the squinty one, 0 = either (rules: clawd_pet_talk.cs).
static partial class Voice {
  const string NUKE1 = @"
@toy.nuke
1 ooh! green! heavy! what is it?
1 it has a propeller AND a button!
1 is it a submarine? for tiny people?
1 I always wanted one. what does it do?
1 so round! so shiny! so mine!
1 this is the best thing I've ever held
2 it's heavy. is it food?
2 looks like a melon that joined a gym
2 oh good, a bench
2 very round. I approve
2 thank you. whatever you are
2 smells a bit like a garage
1[boomed] ooh, another one! the last one was faulty
1[boomed] this one looks much better made
2[boomed] one of these again. the last one fell apart
2[boomed] a new bench. finally
@nuke.down
1 who put you up there? come here
1 let's get you down before you fall
1 hold still. down we go!
2 that's a chair. it goes on the floor
2 who puts a chair on top of things
2 come down. I want to sit
@nuke.name
1 you need a name. hold on
1 something this round needs a name
1 you look like a... a...
2 I can't keep calling you thing
2 you need a name. give me a second
2 hm. you look like somebody I know
@nuke.name2
1 {x}! your name is {x}!
1 {x}. yes. it was obvious
1 everybody, this is {x}!
2 {x}. you look like a {x}
2 I'll call you {x}. don't get used to it
2 {x}. it suits you
@nuke.name3
1 hi! nice to meet you!
1 hey, I wanted that name!
1 does it know any tricks?
2 you named it. now we have to keep it
2 hello. do you eat much?
2 that's what my uncle was called
@nuke.sit
1 this is the best thing I ever sat on
1 I can see so far from up here!
1 it's like a horse, but calmer
2 finally, a proper chair
2 nobody talk to me, I'm sitting
2 oh, this is comfortable. who knew
@nuke.sit2
1 what do you think it's for?
1 I bet it's a very fancy stool
1 somebody must be missing this
2 I could sit here for years
2 no idea what it is. ten out of ten
2 whoever made this knew about sitting
@nuke.sit.name
1 {x} is such a good listener
1 {x} just gets me
1 {x} and me, we have so much in common
2 {x} never interrupts. I like that
2 {x} and I don't need words
2 comfortable silence, right, {x}?
@nuke.knock
1 hello in there! what's it like?
1 knock knock! now you say who's there!
1 is somebody home?
2 hello. are you a melon?
2 that's how you test fruit
2 anyone in? no rush
@nuke.knock2
1 I heard something! or that was my tummy
1 it sounds expensive
1 somebody in there just said shhh
2 not ripe yet
2 it's full. of what? hm. soup?
2 nobody home. typical
@nuke.drum
1 this has a GREAT sound!
1 listen to this! ba dum!
1 it's a drum! I knew it was a drum!
2 it has a nice low note
2 one little tune. a quiet one
@nuke.drum2
1 I think it liked that
1 best drum I ever met
1 thank you! we're here all week!
2 that's enough art for today
2 my paws are all tingly
@nuke.measure
1 I'm going to measure it. for science
1 how long are you, exactly?
1 hold still, I'm counting
2 fine, I'll measure it
2 let's see if you fit in the kitchen
@nuke.measure2
1 {x} Clawds long! that's huge!
1 it's exactly {x} of me. no idea what that means
1 {x}! I'm writing that down
2 {x} of me. too big for the kitchen
2 {x} Clawds. so, half a couch
@nuke.fan
1 what does this bit do? ooh!
1 a propeller! a whole propeller!
1 watch this, I can make it spin
2 ah. a fan. finally
2 oh good, air conditioning
@nuke.fan2
1 it's a fan! mystery solved!
1 so it's a very heavy fan
1 my ears are flying!
2 that's the first useful thing today
2 every home should have one
@nuke.horse
1 hop on, we're riding west!
1 yeehaw! go go go!
1 faster, big green horse!
2 fine. giddy up, I suppose
2 nobody is looking, right? hop hop
@nuke.horse2
1 it's a slow horse. but loyal
1 we nearly won!
1 I'm going to train it
2 never again. ok, maybe tomorrow
2 my bottom is asleep
@nuke.nap
1 I'm only testing it. for naps
1 five minutes. not more
2 just five minutes
2 wake me when it's dinner
2 it's the perfect shape for this
@nuke.nap2
1 I dreamed I had a tail
1 there's a little red pillow. it's hard, though
2 best nap in weeks
2 something was poking my back
2 I dreamed of soup. big soup
@nuke.polish
1 the red bit is all dusty!
1 a button this nice should shine
1 I'm making you pretty
2 look at you. filthy
2 somebody has to clean in here
@nuke.polish2
1 I can see my face in it!
1 shiny! the shiniest!
2 there. much better
2 almost handsome now
@nuke.bell
1 there's a bell! should I ring it?
1 a doorbell! on a melon!
1 I wonder who comes if I press this
2 a doorbell. maybe it's room service
2 I could ring for dinner
@nuke.bell2
1 ooh, what's that over there?
1 wait, was that a butterfly?
1 oh! I had an idea! gone again
2 hm. now I forgot what I wanted
2 later. I'm tired
2 did somebody say lunch?
@nuke.scarf
1 you look cold. I'll knit you something
1 everybody needs a scarf. everybody!
2 you're freezing. sit still, I'm knitting
2 don't tell anyone I can knit
2 all that metal and no scarf. poor thing
@nuke.scarf2
1 ta-da! handmade!
1 it fits! I guessed the size!
1 so elegant! turn around! oh, you can't
2 there. now you're family
2 warm? good. it's only a scarf, don't cry
2 you can thank me later
@nuke.cake
1 you're the perfect table!
1 it's exactly as high as a table!
2 a table. at last, some manners
2 cake on green. very elegant
@nuke.cake2
1 five stars. great table
1 I spilled a little. it doesn't mind
2 that table knows what it's doing
2 no crumbs on the red bit, please
@nuke.duck
1 the duck wants to drive!
1 captain duck, to the bridge!
2 duck, meet the green one
2 here, duck. a nice view for you
@nuke.duck2
1 aye aye, captain!
1 the duck is in charge now. good
2 they look good together
2 finally, somebody responsible
@nuke.tuck
1 nap time for the green one!
1 you've had a long day, big one
2 it was shivering. I think
2 everybody gets a blanket. house rule
@nuke.tuck2
1 shhh. it's asleep
1 good night, big green one
2 sleep well, heavy one
2 shh. don't anybody wake it
@nuke.paint
1 green is nice, but it needs ART
1 hold still, this will look great
2 you look a bit serious. one second
2 I'm giving you some color
@nuke.paint.face
1 it's smiling! it likes us!
1 look at those teeth! so healthy!
2 there. now it looks like my aunt
2 what a friendly face
@nuke.paint.flowers
1 flowers! now it's a garden!
1 pretty! nobody will guess it was me
2 flowers. don't say anything
2 it looks so peaceful now
@nuke.paint.stripes
1 stripes make it faster. that's a fact
1 racing stripes! where's the race?
2 stripes. very slimming
2 now it looks like a big sweet
@nuke.bench1
1 so, what do you think it is?
1 honestly, what IS this thing?
2 any idea what we're sitting on?
2 what is this, actually?
@nuke.bench2
1 a submarine. for a very small crew
1 a space egg. definitely
1 a melon with a pilot license
2 a very big olive
2 we're sitting on it, so it's a bench
2 some kind of pickle
@nuke.bench3
1 then what's the button for?
1 and the red button?
2 and what's the button for?
2 it has a red button, though
@nuke.bench4
1 more seats, probably
1 that's how you order a second one
1 for calling the elevator
2 decoration
2 snacks, I hope
2 nobody knows. let's try it another day
@nuke.f.sit
1 ooh, there's a little red cushion!
1 I'll take the red seat, it's fancier
2 my back hurts. I'll try the red seat
2 that red thing looks softer
@nuke.f.nap
1 so sleepy. oh, is that a pillow?
1 a tiny nap. on the tiny red pillow
2 look, it has a pillow
2 a red pillow. how thoughtful
@nuke.f.drum
1 drum solo! with a big finish!
1 and now, the GRAND FINALE!
2 one song. a short one
2 fine, I'll drum. a little
@nuke.f.jump
1 it's a trampoline! who knew!
1 look how high I can jump!
2 it bounces a bit. let me see
2 I'll jump twice. for my health
@nuke.f.polish
1 almost shiny! just one stubborn spot
1 this little stain has to go
2 who left a stain on the red bit?
2 one spot left. come on
@nuke.f.bell
1 I'll just ring. somebody must live here
1 ding dong! let's see who's home
2 I'm ringing for snacks
2 let's see if anybody opens
@nuke.f.sneeze
1 it's so dusty up here... ah... ah...
1 my nose is... ah... AH...
2 I think I'm allergic to green. ah...
2 hold on. ah... ah...
@nuke.f.five
1 high five! come on, jump!
1 paw up! that's how winners do it!
2 fine. one high five
2 you want a high five? ok. one
@nuke.f.cake
1 look, it has a little red cake stand!
1 the cake goes right here, on the red plate
2 a red plate. made for cake
2 the cake goes here. obviously
@nuke.f.ball
1 watch this! head, head, and down!
1 juggling on the green one! world record!
2 I can do this with my eyes closed
2 one, two, and don't drop it
@nuke.f.duck
1 the duck gets the best seat!
1 captain duck needs a red throne
2 sit here, duck. it's the good seat
2 a throne for the duck
@nuke.f.magnet
1 it sticks to green. does it stick to red?
1 is the red bit magnetic too? let's see
2 one little test. for science
2 does it stick here as well?
@nuke.click
1 huh. it went click
1 oh! it goes down!
1 click! what a nice click
2 hm. that was a click
2 was that my knee?
2 it clicked. good for it
@nuke.nobody
1 huh. nobody home
1 maybe they're in the bath
2 nobody opens. rude
2 no snacks. typical
@nuke.hum
1 huh. it's humming
1 listen! it's purring!
1 aww, it's singing!
2 huh. it hums now
2 it's purring. somebody is happy
2 is it... humming?
@nuke.hum2
1 I think that means it likes us!
1 what a nice song!
1 is that good? I think that's good!
2 it's ready. for what, no idea
2 like a fridge. I like fridges
2 nice. very calming
@nuke.again
1 it's still humming its song
1 oh! this is the good part of the song
2 still humming. must be a long song
2 it really likes that note
@nuke.wait
1 well, let's let it hum
1 I'll come back for the next verse
2 anyway. it can hum without us
2 good song. a bit long
@boom.us
0 ...was that us?
@boom.no
1 no. no no. no
1 I was standing right here!
1 that was the weather
2 no. definitely no
2 I was asleep
2 I only breathed near it
@boom.me
1 ...that wasn't me
1 ...did you see that too?
2 ...I was never here
2 ...nobody saw us, right?
@boom.theory
1 I think it was full of birthday
1 so it WAS a balloon!
1 somebody has a very loud alarm clock
1 I think we won something!
2 cheap thing. it broke
2 well. it was past its date
2 they don't make them like they used to
2 that's what happens when nobody waters it
@boom.theory2
1 can we get another one?
1 can we do that one more time?
1 my ears go beeeep
2 the good bench. gone
2 I had just washed
2 and who cleans this up? right. me
@boom.mark
1 a mysterious black spot. I'm investigating
1 here stood a legend. a green one
1 it's warm! and it smells like toast
2 somebody burned toast here
2 the good bench used to be right here
2 don't look at me. it was like that
@boom.mark2
1 my theory: a very small volcano
1 my theory: shadow that lost its owner
1 my theory: somebody parked a dragon here
2 case closed. it was toast
2 I'm not cleaning that. it's art now
2 we should put a rug on it
";
}
