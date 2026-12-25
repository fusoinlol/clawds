// Clawd the desktop pet: what he says while he eats and drinks (the acts: clawd_pet_quiet.cs, the first lines of each group:
// clawd_pet_actlines.cs). How a line is written: top of clawd_pet_talk.cs. What one can see when it is said:
//   cocoa.start = the cup is in his paw, it steams. cocoa.hot = he did not blow and burnt his tongue. cocoa.first = the first good
//   sip. cocoa.more = in between. cocoa.end = he looks into the empty cup.   cookie.mid = two bites in, crumbs fly. burp = that
//   moment.   apple.start = he rubs it shiny. apple.worm = a worm looks out. apple.end = only the core is left.   ice = three
//   scoops, chocolate, vanilla, strawberry, then the cone.   popcorn = he watches the owner's screen like a movie.
static partial class Voice {
  const string ACTW1 = @"
@cocoa.start
1 the cup is as big as my face!
1 two paws, one cup, no spills
1 small cup, huge plans
1 I counted the marshmallows. two!
1 it's brown, it's hot, it's mine
1 this cup has been waiting for me
1 I stirred it eleven times
1 even heroes drink cocoa
1 my theory: cocoa fixes everything
1 one cup and I'll be unstoppable
1 steam! it's a tiny volcano
1 nobody bump me now
1 full to the top! easy, easy
1 my paws are warm already
1 hello, cup
1 I was good all day, so: cocoa
1 I poured it all by myself!
1 cocoa break! everybody stop!
1 my cup, my rules
1 smells like a snow day
1 no spoon, I live dangerously
1 this one is for the brave. me
1 ready? cocoa captain, reporting
2 a hot cup and no plans
2 don't rush me. it's cocoa
2 this is not a break. it's a meal
2 I dropped everything for this. everything was a nap
2 sit, sip, say nothing
2 every problem has a drink. it's this one
2 my personality starts after this cup
2 one cup. a big one. don't count
2 extra chocolate. I know myself
2 I share many things. not this
2 cocoa doesn't ask questions
2 I've thought about this since the last one
2 warm paws, warm legs, no opinions
2 the day can start now. or end
2 every cup is a small blanket
2 it's medicine. I'm not sick
2 I put the chocolate in twice
2 hold my calls
2 this cup has seen me at my worst
2 quiet, please. we're steaming
2 I had one reason to get up. here it is
2 hot. I can wait. that was a lie
2 cocoa. my oldest friend
@cocoa.hot
1 the steam was a warning!
1 ow, ow, worth it!
1 that cup bites!
1 I just drank a campfire!
1 note to self: wait
1 my tongue says no
1 why is it so angry?
1 too soon! way too soon!
1 quick, somebody blow on me
1 science says hot drinks are hot
1 I've discovered fire!
1 that woke up all four legs!
1 abort! abort!
1 next sip in an hour
1 I can taste nothing! nothing!
1 I regret the big sip
1 my whole face is a chimney
1 even my feet felt that
1 ok, the cocoa won that round
1 who boiled this? oh, me
1 it was not ready for me!
1 ouch! still delicious!
1 my tongue has a new shape now
2 the steam told me. I didn't listen
2 that sip is still going down. slowly
2 I do this with every single cup
2 ow. I'd do it again
2 no, I'm fine. I'm crying on purpose
2 I never learn. it's who I am
2 great. now everything tastes like ow
2 patience is for others, I said
2 I've made a hot mistake
2 that was the sun in a cup
2 it looked so friendly
2 ow. nobody laugh
2 one more second would have done it
2 burnt, by my own cocoa. betrayal
2 my tongue is asleep now. lucky tongue
2 now I have to blow on it like a baby
2 it hurts, but it tastes like chocolate
2 a very short sip. a very long ow
2 hot. the cup could have said something
2 I'd send it back, but I made it
2 too hot to drink, too good to wait
2 fine. we wait
2 my own fault. how annoying
@cocoa.first
1 oh! this is a good cup!
1 first sip, best sip
1 that went straight to my toes
1 it tastes like a blanket
1 wow. who made this? me!
1 ten out of ten, I'll sip again
1 it's warm all the way down to my feet
1 my insides have a heater now
1 not too hot, not too cold!
1 that sip had a marshmallow in it!
1 everything is a bit better now
1 the blowing worked!
1 that sip went straight to my knees!
1 ooh, it's sweet at the end
1 one sip and I'm brave again
1 good cocoa! good cup!
1 I should open a cocoa place
1 yum, and there's so much left!
1 my belly says thank you
1 this could end any argument
1 mission cocoa is a success!
1 it tastes like winter did something nice
1 my eyes closed all by themselves
2 mm. that's the one
2 hello, warm belly
2 I forgive everybody
2 better than talking
2 if I had shoulders, they'd drop now
2 whoever made this is a genius. me
2 good. I needed that
2 the world just got quieter
2 one sip and I like people again
2 as good as I remembered
2 I'm warm in places I forgot
2 worth getting up for. I didn't get up
2 that's the rest of my day settled
2 no complaints. strange feeling
2 sweet, hot, silent. perfect company
2 the right temperature. that never happens
2 I could cry. I won't. but I could
2 thank you, cow
2 my paws stopped complaining
2 it went down like a good secret
2 I'll remember this sip
2 slow down, me
2 a small miracle with a handle
@cocoa.more
1 half full! I checked
1 I found a marshmallow!
1 the last marshmallow is hiding
1 this cup is deeper than it looks
1 sip, look around, sip
1 I'm guarding this with both paws
1 the steam is drawing pictures
1 cocoa makes me think of nice things
1 the best chocolate is at the bottom
1 each sip beats the last one! that's science!
1 nobody ever said no to cocoa
1 my belly makes wave sounds
1 shh, I'm sipping
1 I can see my eyes in it!
1 one more sip, then I'll save the world
1 if I drink slowly, it never ends
1 chocolate, then air, then chocolate
1 cup in paw, everything is fine
1 I think better with a warm belly
1 is there cocoa on my face? no? good
1 I'm a very serious drinker
1 this sip is for the crabs
1 it tastes brown! good brown!
2 it's going down too fast
2 still here. still drinking
2 I'm pacing myself. for once
2 no, I'm not done
2 if only every meeting was like this
2 somebody should pay me for this
2 the trick is not to look at the bottom
2 my cup is half empty. the sad half
2 quiet cup, quiet me
2 one sip, one thought. mostly sips
2 I'll need a refill before I finish
2 time is measured in sips now
2 I drink slowly. it lasts longer and so do I
2 I'm busy. as you can see
2 no hurry. there never was one
2 slurping is a compliment
2 warm on the inside, lazy on the outside
2 I'd nod, but I'd spill
2 if it gets cold, I'll drink it anyway
2 some like it sweet. I like it mine
2 I hold the cup, the cup holds me
2 don't tell the tea people
2 small cup. large feelings
@cocoa.end
1 where did it all go?
1 one drop left! got it!
1 empty! I win!
1 there's a chocolate ring at the bottom!
1 I drank the whole lake
1 cup zero, Clawd one
1 hello? anybody in there?
1 finished, and not one spill!
1 all of it! even the good part!
1 I can hear an echo in there
1 sleep well, little cup
1 the bottom came as a surprise
1 nothing left but the smell
1 same again tomorrow!
1 the cup is empty and I'm full. magic!
1 a cup is just a hole with a handle
1 I licked the rim. I'm not sorry
1 every single drop! a record!
1 I'm so warm I could heat the room!
1 best cup since the last cup
1 an empty cup! that's just a heavy hat!
1 I drank it all and I'm still small
1 back to work! what was my work?
2 gone. and I was just getting started
2 the bottom. we meet again
2 a moment of silence for the cocoa
2 I can still taste it. don't talk to me
2 I looked inside twice. still empty
2 well. that was my plan for the day
2 the cup gave everything
2 finished. I'll need a minute
2 no more. I checked with my tongue
2 empty cup, full Clawd. fair trade
2 now I have to be awake without help
2 who makes cups this small
2 it's over. I'm not ready to talk about it
2 cold cup, warm belly. acceptable
2 nobody invented the bottomless cup. a shame
2 I'd wash it, but I'm sitting
2 now what
2 too fast. I always drink too fast
2 the last sip was mostly marshmallow. good
2 I shook it. nothing. I turned it. nothing
2 the day has a hole in it now
2 we had a good time, cup
2 empty. I blame whoever was drinking
@cookie.start
1 it has eleven chocolate chips! I counted!
1 it's bigger than my paw!
1 a whole one! nobody bit it yet!
1 I found this behind me!
1 smells like an oven. a kind oven
1 do I start left or right?
1 round things taste better. my theory
1 cookie inspection! passed!
1 oh, you're a beauty
1 I'll be quick, cookie, be brave
1 this is a big day for both of us
1 one cookie, coming down!
1 look at those crumbs, ready to jump
1 a wheel you can eat!
1 my belly saw it first
1 I waited a whole minute for this
1 no plate, no problem
1 a snack with polka dots!
1 I promised myself one. one big one
1 today's lucky winner is this cookie
1 don't be shy, cookie! this way!
1 it even has a crunchy side!
1 everybody look at my cookie! ok, stop looking!
2 hello, you
2 it's a balanced meal. I balance it
2 we've both been waiting for this
2 I said one cookie. this is the one
2 nobody saw me take it. keep it that way
2 the big one from the back of the jar
2 I don't chase dreams. I bite them
2 smells like good decisions
2 a cookie a day. at least one
2 I'd share, but it's only one. on purpose
2 round, brown and quiet. perfect company
2 I earned this. by wanting it
2 no sharing. it's in the rules. my rules
2 this cookie and I need a minute
2 breakfast, lunch, cookie
2 soft in the middle. like me. forget I said that
2 I know it's before dinner. it's always before dinner
2 careful now. every crumb counts
2 it was this or exercise
2 finally something I'm good at
2 round and brown and doomed
2 I've been nice to everybody for this
2 my one weakness. and also my strength
@cookie.mid
1 I got a chocolate chip!
1 it broke in the right place!
1 now it looks like a moon!
1 crunch, crunch, crunch, that's music
1 I bit it and it bit the dust
1 one side is gone already!
1 crumbs are just baby cookies
1 there's a crumb on my foot. later
1 this bite had three chips in it!
1 my cheeks are full of good news
1 it tastes even better from this side
1 I'm chewing as loud as I can
1 every bite makes it smaller. why?
1 mmmf mm mmf! sorry, full mouth
1 the crumbs are trying to escape!
1 this cookie was made by somebody nice
1 now it's a pirate ship! now it's gone!
1 I'm eating around the edge first
1 a cookie is a puzzle, backwards
1[floor] it's snowing cookie down here
1 half for now, half for in a second
1 this is my fastest sport
1 I can feel myself getting rounder!
2 chewing. leave a message
2 good crunch. serious crunch
2 I taste butter. and joy. mostly butter
2 this is going too well
2 I don't chew, I say goodbye
2 the crumbs are for the floor. I'm generous
2 chewing. please leave a message
2 it's getting smaller. I don't like that
2 I'd offer you some, but I won't
2 no talking. there's a cookie on
2 a chip. another chip. good neighborhood
2 slow bites. nobody is chasing me
2 the crumbs are mine too. all of them
2 the best thing I've done today
2 every bite is a small vacation
2 mm. crunch. mm
2 I'm not eating fast. it's a small cookie
2 crumbs on my legs. a snack for the road
2 less talking, more cookie
2 this is what paws are for
2 if I stop now, I could save half. ha
2 it fights back a little. I respect that
2 I'll clean that up. one day
@cookie.end
1 did I just eat the whole thing?
1 my belly is round AND a cookie!
1 goodbye, cookie! you were brave
1 one crumb left! there, gone!
1 I could eat that again. right now
1 that one goes in my top five
1 finished in five bites!
1 I'm full of circles now
1 best thing I ever put in my face
1 all gone! even the smell is gone!
1 now I'm mostly cookie
1 my paws still smell of chocolate!
1 cookie done! next cookie, please!
1 the crumbs can stay, they live here now
1 I feel stronger. and rounder
1 all done! do I get a sticker?
1 I ate it before it got cold. was it warm?
1 zero left! that's my favorite and worst number
1 my belly did a little cheer
1 I'll run it off. tomorrow
1 a very good use of a paw
1 I chewed every bite. mostly
1 the cookie is in here now! hello, cookie!
2 that went too fast. story of every cookie
2 and there it goes. a good one
2 I'd do it all again
2 one is never one. it's a start
2 a short friendship
2 worth every crumb
2 don't ask me to move now
2 I'm not full. I'm finished. big difference
2 the best ones leave first
2 it's inside now. where it's safe
2 my paws are empty. put something in them
2 well, that was my exercise
2 I feel heavier. good
2 there was a cookie here. nobody can prove it
2 that settles that
2 the floor got the crumbs. I got the rest
2 five bites. I should have made it six
2 I wasn't hungry. imagine if I was
2 belly says thanks, belly says more
2 my diet starts after this. long after
2 let's sit here and think of it fondly
2 dinner is ruined. good
2 no crumbs left. I was thorough
@burp
1 brrp! that one had an echo!
1 whoa, was that me?
1 *burp* sorry, sorry, sorry!
1 my belly says hi!
1 that was the last bite waving goodbye
1 a new record! excuse me!
1 hic! no wait. *burp*
1 it just came out! like a bubble!
1 I felt that in all four legs
1 pardon me! the cookie said something
1 *burp* I said that with my belly
1 did the floor shake? just a little?
1 ooh, that was a deep one
1 *burp* eight out of ten
1 oh! there was air in that cookie!
1 that was the cookie saying thanks!
1 excuse my belly, it's new here
1 *burp* that means thank you
1 that was louder in my head
1 somebody had to say it
1 so much noise from so little me!
1 *burp* and I'm lighter already!
1 oops! manners! where are my manners?
2 *burp* that's my review
2 let's say that was the chair
2 pardon. it was in there and wanted out
2 *burp* a compliment to the baker
2 no comment
2 I heard it too. must be the floor
2 excuse me. that one had been waiting
2 that was the crumbs settling
2 oh. that was a big one
2 I have nothing to add to that
2 *burp* sorry. not very sorry
2 did somebody say something?
2 a small one. the big one is still coming
2 my belly has opinions
2 excuse me. or don't
2 that's what a good cookie sounds like
2 *burp* now we never speak of it
2 it's a sign of quality
2 well. that cleared some space
2 it was that or explode
2 classy. I know
2 *burp* you're welcome
2 room for one more cookie, then
@apple.start
1 rub, rub, rub! look at it shine!
1 red on the outside, crunch on the inside
1 I polished it with my own belly!
1 an apple as big as my head! almost
1 this one was the highest on the tree
1 snack of champions!
1 it even has a little leaf!
1 a ball you can eat!
1 I'll look for the best side first
1 healthy me, day one!
1 I'll start on the shiny side!
1 it smells like fall
1 shiny! you could use it as a lamp
1 no wrapper! apples are so smart
1 I picked the reddest one
1 watch out, this gets loud
1 vitamins, here I come!
1 so many bites, only one of me
1 who's a good apple? you are!
1 it fits my paw like a doorknob
1 so shiny I can see my eyes in it!
1 apples float, did you know that?
1 half of this is water. I looked it up
2 it's fruit. don't make a big thing of it
2 I polish it so it tastes expensive
2 it was the apple or nothing
2 there's pie in there somewhere. raw pie
2 today I'm being good. mark the date
2 red, round, and not a cookie. pity
2 shiny. that's most of the taste
2 I rub it, then I judge it
2 my body asked for something green. it got red
2 an apple! the crunchiest of all balls!
2 an apple. somebody forgot the sugar
2 let's get this over with. crunch
2 a serious snack for a serious Clawd
2 I only eat them so nobody nags
2 no sticker on it. I checked. twice
2 looks good. that's how they get you
2 it's this or a carrot. I chose well
2 I wanted cake. we compromise
2 fresh. I'll allow it
2 if I must be healthy, then sitting down
2 good weight. good color. fine
2 no wrapper, no spoon, no dishes. clever
2 nature's cookie. they lied
@apple.worm
1 AH! it has eyes! hi!
1 sorry, I didn't see your door!
1 a worm! does he pay rent?
1 you scared me! did I scare you?
1 he's waving! he's so polite!
1 I nearly ate the neighbor!
1 excuse me, is this your room?
1 oh no, I ate your kitchen!
1 a free friend inside!
1 welcome to outside, little guy
1 I'll call you Appleton
1 hello in there! nice place!
1 he looks as surprised as me
1 wow, a tenant!
1 so THAT was the soft part
1 don't worry, I stop here!
1 you keep the bottom floor, ok?
1 how did you get in? where's the door?
1 wait, the apple is looking back at me!
1 two for one! wait, no!
1 we can share, I have small bites
1 hello, worm! nice apple you have!
1 did you hear me chewing? sorry
2 occupied. sorry
2 oh. we're both eating here
2 don't get up. I'll eat around you
2 well, this is awkward
2 half a worm would be worse
2 the apple comes with staff
2 you live here? in this economy?
2 occupied. I'll take the other side
2 one of us has to leave. not me
2 you should have knocked. or I should
2 so that's who ate the middle
2 blink once if you were here first
2 I didn't order the worm
2 hello. nice weather in there?
2 I'd invite you out, but you look settled
2 no, stay. I lost my appetite. nearly
2 a small landlord. fine
2 he looks well fed. so it's a good apple
2 please tell me you're alone in there
2 so I'm not the only one with taste
2 right. my side, your side
2 a worm with a view now. you're welcome
2 I've had worse dinner guests
@apple.mid
1 crunch! that one went off like a firework!
1 the juice is trying to escape!
1 this is a very noisy fruit
1 every bite sounds like snow
1 I'm biting a smile into it!
1 I've reached the middle of the planet!
1 crunch, juice, crunch, juice
1 no crumbs! apples are tidy
1 my whole face is wet and happy
1 I can feel the vitamins moving in
1 one bite missing! now it's a moon!
1 it's sweet AND it counts as healthy!
1 so this is what horses are happy about
1 if you listen, it says crunch
1 there's a seed! hello, seed!
1 that bite was bigger than my plans
1 this side is even redder
1 did that apple just squeak?
1 I'm getting stronger. feel my arm
1 whoever invented apples, well done
1 my jaw is doing sports
1 I look so healthy right now
1 three more bites and it's an hourglass
2 sweet. I'm a little annoyed
2 loud food. I prefer quiet food
2 it's fine. it's no pie, but it's fine
2 juice on my paw. good juice
2 so this is what healthy feels like. wet
2 I keep chewing and it keeps being apple
2 I was wrong about apples. a bit
2 sour first. then it apologizes
2 red outside, white inside, gone soon
2 it's nearly a dessert. nearly
2 I hear nothing but crunch. peaceful
2 somewhere a pie is crying
2 no salt, no sugar, no lies
2 it's growing on me. not literally, I hope
2 bite, chew, think about cookies
2 I'd do this again. next year
2 crisp. like my replies
2 my dentist would be proud. I have no dentist
2 halfway. I expected to hate it by now
2 it drips. I'm not getting up for it
2 this apple means well
2 it's work, but honest work
2 fruit. so this is where candy got the idea
@apple.end
1 only the skinny part is left!
1 the little stick is the handle!
1 I ate the whole planet!
1 look, now it's an apple skeleton
1 seeds! every one is a tiny tree!
1 ate it down to the bone!
1 I'm ninety percent apple now
1 the doctor has to stay away now
1 my belly goes crunch when I move
1 I grew! did I grow?
1 I'll keep the seeds for a forest
1 only the middle left! it did its best!
1 goodbye, apple! hello, energy!
1 I feel like I could climb something!
1 not one bite wasted!
1 an apple in, a champion out
1 every bite was a different crunch
1 I'm done! my mouth is so clean!
1 it was red, now it's history
1 somebody tell the tree it was good
1 bye, apple! you were very crunchy!
1 that was a very round lunch
1 I ate so healthy, I'm glowing
2 there. all that's left is the spine
2 the core. nobody told me what that's for
2 I ate a fruit. tell the newspapers
2 finished. I'd like my medal now
2 healthy for a day. let's not overdo it
2 that wasn't bad. don't quote me
2 done. my conscience is clean. and sticky
2 it looked bigger at the start
2 now I've earned something with frosting
2 the seeds are staying out of this
2 that's my good deed for the week
2 a whole apple. who am I becoming
2 so. where's dessert
2 I feel very responsible
2[floor] it's all stick and seeds down here
2 I gave it a chance. it did well
2 only the handle left. still, a good tool
2 that's my fruit for this month
2 my jaw needs a nap
2 not a crumb. very polite food
2 good apple. not a cookie, but good
2 I'm full of vitamins and doubts
2 done. it was good. let's move on
@ice.start
1 a tower! a tower you can lick!
1 chocolate, vanilla, strawberry! all of them!
1 it's taller than my head!
1 this is the best kind of building
1 three floors of yum!
1 careful, careful, it wobbles
1 ready, tongue? it's your day
1 who needs a spoon? not me
1 I start at the top, like mountains!
1 it's melting already! emergency!
1 pointy at the bottom, happy at the top
1 I couldn't choose, so I took them all
1 snow that tastes good! finally!
1 race you, sun
1 look at it lean! I love it!
1 one lick for luck!
1 I need a bigger tongue
1 the cone is wearing three hats! I'll eat them!
1 cold paws, warm heart
1 I'll finish this before it finishes itself
1 the pink one is last. the best for last
1 stand back, I'm going in
1 three scoops! I know all their names!
2 three. because I couldn't say no
2 there's always room for ice cream
2 it's leaning at me. I lean back
2 cold and sweet. I'm only one of those
2 weather doesn't matter. this matters
2 it's not greed. it's engineering
2 a very tall problem. I have a solution
2 chocolate on top. somebody has manners
2 I'm on a schedule now. it drips
2 no spoon. we're past that
2 it started melting when it saw me
2 this will take all my attention
2 three scoops. I'll be fair to all of them
2 look what was behind me the whole time
2 one lick at a time. that's how you climb
2 I didn't come here to talk
2 the cone does the hard work. I respect that
2 summer, winter, who cares. ice cream
2 nobody needs three scoops. here they are
2 this is why I have a tongue
2 all three are for me. I asked them
2 if it falls, I'll never recover
2 it's a lot. I'm ready
@ice.freeze
1 ahh! my brain is a snowman!
1 stop the cold! where's the switch?
1 I licked too brave!
1 my thoughts are frozen! all two of them!
1 ice in my head! ice in my head!
1 ow ow ow, still tasty, ow
1 is my hat too tight? no, it's the ice!
1 who put a penguin in there?
1 I can feel my eyebrows! I have none!
1 warm up, brain, warm up!
1 that scoop went straight to my brain!
1 I can hear colors! cold colors!
1 emergency! somebody hug my head!
1 it hurts and it's delicious!
1 slow down, tongue! think of the others!
1 my head is a fridge with the door open
1 freeze! oh, I did!
1 I was winning until now!
1 brrr! it's snowing in my head!
1 count to ten, brain! one, two, ow
1 I know this pain! I love ice cream!
1 the vanilla bit me!
1 timeout! timeout!
2 ow. there goes my one thought
2 it hits every time. right behind the eyes
2 I rushed. ice cream knows
2 oh no. it's in the thinking department
2 my head is closed for the season
2 this is how penguins think
2 pain. chocolate. pain. fair
2 wait. wait. wait. ok. no, wait
2 I felt that all the way to my feet
2 somebody turn my head off
2 I can't talk. I'm frozen upstairs
2 one lick too many. no such thing. ow
2 cold is just hot with a grudge
2 my skull has a draft
2 I trusted you, vanilla
2 don't pity me. well, a little
2 it'll pass. it has to. ow
2 so that's where my brain is
2 the price of greed. I'll pay it
2 I'm fine. my forehead isn't
2 warm thoughts. warm thoughts. blanket
2 ow. and I'll do it again in a minute
2 brain, stop shouting. I'm eating
@ice.mid
1 I'm on the second floor now!
1 the vanilla is as good as the chocolate!
1 half a tower left!
1 white one, meet my tongue
1 lick left, lick right, it stands!
1 one scoop down, one going, one waiting
1 it's dripping faster! so am I!
1 my face is cold and happy
1 it fell a bit! I caught it! with my tongue!
1 I'm so fast, the sun is jealous
1 vanilla is not plain, it's calm
1 my tongue has done a thousand steps
1 the strawberry can see me coming
1 no drops on my feet! one drop
1 sculpting it, look, it's a snowman!
1 my belly is a freezer now
1 so close to the pink one!
1 it's a balancing act and I'm the act
1 I'll need a nap and a towel
1 one floor down! two floors to go! or one!
1 chocolate mustache! I don't see it, I feel it
1 don't lean, cone! be strong!
1 halfway up! no, halfway down!
2 vanilla. underrated. like me
2 one down. I miss it
2 no brain freeze would be nice. so, slower
2 the drip and I have an understanding
2 it drips faster than I lick. a race
2 it's a race and I'm losing sweetly
2 my paw is sticky. it's part of it
2 good middle. most things have a bad middle
2 strawberry next. I'll act surprised
2 one drop got away. let it go
2 I turned it. I licked. order is restored
2 still two flavors to go. good math
2 every lick is a goodbye
2 I'm not dripping. it is
2 cold tongue, clear mind
2 no, I don't need a napkin. I need more
2 it keeps leaning. so would I
2 this one tastes like a day off
2 halfway. I've slowed down for the view
2 my tongue wants a raise
2 one more floor, then the cone
2 I'd eat slower, but physics
2 the sun takes some, I take the rest
@ice.end
1 crunch! the cone is a cookie! I knew it!
1 no tower left! I ate the tower!
1 my tongue is on vacation now
1 strawberry was the winner! no, all of them!
1 the last bite had ice cream in the tip!
1 I beat the sun by one lick!
1 cold inside, warm outside, like a house
1 not one drop on the floor! two drops
1 I need a nap and a scarf
1 done! my face is sticky and proud
1 three scoops, one cone, zero left
1 I want to be ice cream when I grow up
1 I can still taste pink!
1 my belly just said brrr
1 what do I do with my paw now?
1 even the crunchy bit is gone
1 that was the coldest win of my life
1 again! when it's allowed!
1 the cone kept its promise
1 I've melted a little too
1 and that was the last lick. a good one
1 now I'm a freezer with legs
1 it stood so tall and it went so fast
2 no cone, no proof
2 it's gone. so is the feeling in my face
2 three scoops of peace. over
2 the tip of the cone. the best bite there is
2 now I'm cold and it was my idea
2 I licked my paws. twice. still good
2 I'll sit here and thaw
2 nothing to drip, nothing to worry about
2 the tower has fallen. into me
2 done before it melted. pride
2 I should have ordered four
2 sticky paws. don't shake them
2 it's quiet without it
2 well, my insides are refrigerated now
2 a good cone. it held until the end
2 my tongue is asleep. the rest is happy
2 now something hot. to be fair
2 strawberry last. I regret nothing pink
2 I ate the plate too. cones are clever
2 my tongue is numb. it was worth it
2 the end of the cone is always too soon
2 I didn't share. it was melting. legally
2 finished. I'm softer now. so was it
@popcorn.start
1 my own movie theater!
1 lights off! popcorn on!
1 I hope there's a car chase
1 which one is the hero? don't tell me!
1 best seat in the whole house!
1 a whole bucket, just for me!
1 quiet, everybody! it's on!
1 I didn't miss the beginning, did I?
1 I love it when things move up there
1 I'm rooting for the little arrow
1 tickets? I live here
1 oh good, no ads yet
1 I'll throw, I'll catch, I'll watch
1 a movie with words in it! fancy!
1 is this the kind with a dragon?
1 a night at the movies, any time of day!
1 so big! so bright! so close!
1 extra butter, extra brave
1 the screen looks even bigger with popcorn
1 let the show begin!
1 I'll cheer at the good parts
1 don't mind me, I'm the audience
1 my popcorn is ready, are you?
2 let's see what's on. ah. this
2 I'm not nosy. I'm the audience
2 I bought a ticket. from myself
2 this seat is taken. by me
2 I came for the popcorn. there's also a movie
2 I hope nobody explains the plot
2 front row, my own snacks, nobody coughs
2 I'll be quiet. the popcorn won't
2 no trailers. already better than the theater
2 salty. like the critics
2 I'll just watch a little. an hour or so
2 don't look at me, look at the screen
2 I like slow movies. this one is perfect
2 big bucket. short attention
2 if there's a sad part, I'm leaving
2 one bucket. no refills. choose your moments
2 I sat down for five minutes. we'll see
2 popcorn first. plot second
2 I hope the ending is happy. and edible
2 dim the lights. no? fine
2 I don't know what it's about. perfect
2 action, drama, butter
2 sit back, chew, judge
@popcorn.miss
1 hey! it hit back!
1 my face caught it! that counts!
1 ow! that one was angry!
1 again, but with the mouth this time
1 off the head! nice bounce!
1 I closed my eyes too early
1 the popcorn has bad aim!
1 did you see how high it went, though?
1 so close! my forehead was closer
1 that one didn't want to be eaten
1 new trick: the head bounce!
1 it came down faster than it went up!
1 who moved my mouth?
1 one for the floor!
1 attacked by my own snack!
1 it looked at my mouth and chose my eye
1 boing! ok, next one
1 that was practice! this one is real!
1 it bounced off my brain
1 I ducked! into it!
1 I throw better than I catch
1 popcorn in the eye! still fun!
1 five second rule! four! three!
2 ow. a snack with a mind of its own
2 I felt that. it was salted
2 it landed on me. technically mine
2 I blinked. it took its chance
2 my mouth was open. it chose my head
2 so I'm not an athlete
2 that one was for the floor
2 hit by popcorn. what a way to go
2 I had it. then I didn't. on my face
2 the throw was perfect. the face was wrong
2 next time by paw, like normal people
2 one less for me. thanks, gravity
2 it bounced. my dignity too
2 a direct hit. on the wrong place
2 I'm the snack's target now
2 who throws food at me? oh
2 that hurt more than it should
2 let's pretend that was the plan
2 I've been slapped by corn
2 the popcorn started it
2 no more tricks. straight in the mouth
2 I'll find that one later. with my foot
2 noted. mouth higher, eyes open
@popcorn.mid
1 ooh, something changed up there!
1 I didn't get that part. rewind!
1 I think the arrow is looking for something
1 the plot thickens! so does my belly!
1 this movie has a lot of windows in it
1 half the bucket gone, no dragon yet
1 shh! no, not you, my chewing
1[floor] I'm on the edge of my seat! it's the floor!
1 I'm on the edge of my seat. I like edges
1 is this the middle or the end?
1 every time I blink, I miss a bit
1 I'd have a bigger part for a crab
1 the special effects are so real!
1 my theory: the mouse did it!
1 don't go in there, little arrow!
1 so many letters! so few explosions!
1 I laughed, but I don't know why
1 I vote for more music
1 this part looks important. chew quietly
1 I've been here for hours! or minutes!
1 is there a break? I need more salt
1 that window is my favorite character
1 I'd watch this again from the start
2 I have no idea what's going on. good
2 the plot is thin. the butter isn't
2 somebody should yell cut
2 it's mostly rectangles. I like rectangles
2 I'm only here for the credits
2 not enough naps in this movie
2 I saw that coming. no, I didn't
2 long movie. I packed enough
2 bold choice, no story
2 I'd give it three popcorns. I ate the other two
2 are we rooting for the arrow? fine
2 I wasn't sleeping. I was watching inward
2 good light, nice colors, no romance
2 this is the part people talk about, I guess
2 half the bucket, half the movie. good math
2 who writes this stuff
2 it's more of a TV show, really
2 the ending better have food in it
2 I respect a movie that takes its time
2 so far nobody got eaten. promising
2 if this has a twist, I missed it
2 I don't follow it. I just follow the light
2 the reviews were right. there were no reviews
@popcorn.end
1 I reached the bottom of the bucket!
1 the bucket is empty and I'm not!
1 bravo! bravo! more!
1 that was my longest movie ever!
1 only crunchy little rocks left
1 I'd like to thank the popcorn
1 what a cast! what a snack!
1 my paws are all butter
1 is it over? it never says the end!
1 the good guys won! I think!
1 I counted them. I ate too many
1 I'll wait until the names come up
1 I'd watch it again! all of it!
1 the bucket is a hat now! kidding
1 best movie with an arrow in it
1 I laughed, I chewed, I dropped some
1 no popcorn, no movie. that's the rule
1 that bucket had two floors!
1 thumbs up! if I had thumbs
1 who won? the popcorn lost, I know that
1 next time a bigger bucket!
1 my belly is a drum now
1 let's all clap for the screen
2 no more popcorn. I'm leaving the theater
2 the bucket is empty. so is the plot
2 I liked the salty parts
2 I'm leaving before the credits. figuratively
2 I dropped more than I paid for
2 it goes on? without snacks? no
2 the ending needs work. the popcorn didn't
2 a good bucket. an average movie
2 the hard ones at the bottom won. fine
2 I'd wait for the part two on a pillow
2 salt on my paws. salt in my dreams
2 I'll tell you how it ends: I nap
2 I ate through the whole story
2 time to brush the crumbs off and go nowhere
2 it was fine. the seat was better
2 somebody ate all of it. I have a suspect
2 the end. at least of the corn
2 good acting by the arrow at the end there
2 that's enough culture for one day
2 I'm thirsty now. that's how they get you
2 nobody clapped. so I didn't either
2 my review: warm, salty, too short
2 lights on. everybody go home. I am home
";
}
