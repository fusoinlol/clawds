// Clawd the desktop pet: what the two of them say in their games (the acts: clawd_pet_duo.cs and clawd_pet_duo2.cs, the first lines
// of each group: clawd_pet_duolines.cs). How a line is written: top of clawd_pet_talk.cs. What one can see when it is said:
//   invite.call = he leans over the edge of the screen and calls down to the place below the screen, where the other
//   one is. invite.nobody = no answer.
//   hi5.ask = one paw up. hi5.miss = they jumped, the second one too late. hi5.yes = it clapped, both in the air. hi5.after = later.
//   hug.ask = both arms open. hug.after = the other one says it, when they let go.   bye.out = the visitor is about to go home, a hug
//   comes next. bye.wave = he waves after him while he climbs down to the place below the screen.   dance2.break = out of breath, the music plays on.
//   dance2.end = after the last high five.   piggy.ask = may I stand on your head? piggy.ok = the carrier. piggy.oof = he has landed
//   up there. piggy.go and piggy.back = the one on top gives directions. piggy.end = he is down again. piggy.done = the carrier.
static partial class Voice {
  const string DUOW1 = @"
@invite.call
1 Squinty! there's so much room up here!
1 hey, down there! come and play!
1 come up! I'll show you everything!
1 hello, little screen! anybody in?
1 Squinty! I found a good spot for two!
1 you have to see this! come up!
1 I'm bored! come up and fix it!
1 can you hear me? come up!
1 one Clawd is good! two is better!
1 come on up! the view is free!
1 Squinty! bring a ball!
1 I'm having a party! you're the guest!
1 up here! the big screen! come!
1 I saved you half the floor!
1 come up before I count to ten!
1 is it boring down there? it isn't here!
1 visiting hours are open!
1 Squinty! I can't high five myself!
1 ahoy! one visitor wanted!
1 it's too quiet up here! come fix that!
1 I need a second opinion! come up!
1 come up! I promise not to sing!
1 last one up here is a turtle!
2 you, down there. there's a free seat
2 come up. I won't ask twice. come up
2 tall one. company, please. a little
2 I'm not lonely. come up anyway
2 there's cocoa. maybe. come and see
2 the floor up here is warmer
2 I could use somebody to sit next to
2 hello below. visit me. no rush
2 come up. you can do the talking
2 it's too quiet. even for me
2 I counted my friends up here. zero
2 you may visit. wipe your feet
2 hey. I need somebody to carry things
2 are you busy being loud? come up
2 come and be tall up here
2 one visitor. that's my limit. you
2 a whole screen and nobody to ignore
2 come up. we can be quiet together
2 somebody has to admire my spot
2 I'd come down, but I just sat down
2 bring your own cookie. mine is mine
2 psst. tall one. up
2 if you come now, I'll act surprised
@invite.nobody
1 hello? hello-ho? no?
1 ok! the invitation stays open!
1 he didn't hear me! I was so loud!
1 then I'll play both parts!
1 his loss! this was going to be great!
1 no visitor today! more room for me!
1 maybe he's in the middle of something!
1 I'll save your half of the floor!
1 that was only my first try!
1 nothing! not even an echo!
1 fine! a party for one!
1 I'll wave anyway!
1 he's probably hiding! good joke!
1 shy today, huh?
1 maybe I should send a letter!
1 I'll be up here! if anybody asks!
1 well, I asked!
1 no answer is also an answer! a boring one
1 he's asleep! I can feel it!
1 I'll call louder next time!
1 plan B! there is no plan B yet!
1 one day he'll say yes faster!
2 he heard me. I know he heard me
2 silence. my favorite answer
2 good. I cleaned for nothing. I didn't clean
2 then I'll sit next to myself
2 I asked. that was the hard part
2 more room for my legs
2 you could at least say no
2 no visitors. the cookie is safe
2 I'll pretend I was talking to the wall
2 fine. I'll be lonely in comfort
2 well. I tried. once
2 he's probably counting something
2 I was going to share. remember that
2 no answer. fine. more floor for me
2 more cocoa for me, then
2 good. I'm wearing my sitting face anyway
2 next time I'll shout. no, I won't
2 the offer is gone. ok, it's still there
2 no answer. very polite, as always
2 I take it back. come up. no?
2 my social hour is over. it was short
2 more quiet for me. too much, nearly
@hi5.ask
1 paw in the air! don't leave me hanging!
1 come on, Squinty! top paw!
1 one, two, up high!
1 my paw is ready! is yours?
1 this one will be legendary!
1 jump and clap! together!
1 give me your best one!
1 high five! on my count! one...
1 high five for no reason!
1 look at my paw! hit it!
1 up, up, up! five!
1 I feel a high five coming!
1 we don't do this often enough!
1 quick! before the feeling goes!
1 let's see how high you can jump!
1 a jumping one! those count double!
1 you, me, paws, now!
1 for the team!
1 I want to hear a loud clap!
1 aim for the paw! not the eye!
1 a high five a day, I say!
1 reach for it, Squinty!
2 I'm lifting my paw once. be quick
2 up here, tall one. you've got the height
2 one high five. then I sit down
2 my paw is up. this is not a wave
2 let's get it over with. high five
2 I'll jump. you do the rest
2 paw's up. it won't stay up forever
2 one clap. no speeches
2 give me five. or four. I'm not fussy
2 I'm in the mood. it won't last
2 hit the paw. gently
2 ready? I was born tired
2 I don't jump for just anybody
2 your paw, my paw, done
2 high five. my legs object
2 don't look at me. look at the paw
2 fine, up we go. one time
2 this better be a good one
2 I'll count. one. that's my counting
2 one jump. then I sit
2 you clap, I'll be there
2 come on, before I sit down again
@hi5.miss
1 that was the air's high five!
1 you jumped after me! together, together!
1 whoosh! right past it!
1 we high fived nothing!
1 so close I felt the wind!
1 again! this time with eyes open!
1 practice round! that was the practice round!
1 my paw is still up there somewhere!
1 I clapped! where were you?
1 that one's for the blooper reel!
1 did we just miss the whole thing?
1 oops! again, again!
1 you go up when I go up! ok?
1 one paw can't clap! I tried just now!
1 maybe we should count out loud!
1 missed by this much!
1 the second try is always better!
1 don't laugh! ok, laugh!
1 I blame gravity!
1 ha! that looked silly! once more!
1 nobody clapped! including us!
1 we're so fast we missed each other!
2 I was up. you were down. typical
2 we don't talk about this one
2 I jumped. that's my half of it
2 you're early. or I'm me
2 the air says thanks
2 I hit something. it was the sky
2 and that's why I don't jump
2 smooth. very smooth. let's try again
2 my legs told me it was now
2 a high none
2 you said now. this is my now
2 next time I'll stay up there and wait
2 well, we surprised everybody
2 was that it? I felt nothing
2 I've seen better. from chairs
2 nice. we waved at each other
2 let's say it was a rehearsal
2 slow motion is also a style
2 one more. my knees said no, I said yes
2 half of that was very good. mine
2 if we tell nobody, it was perfect
2 we're not a circus. noted
@hi5.yes
1 boop! right in the middle!
1 that's what I'm talking about!
1 woo! loud and clear!
1 the best clap in the world!
1 they heard that on the other screen!
1 a perfect ten! I mean five!
1 ha! what a sound!
1 smack! beautiful!
1 we did it in the air!
1 high five champions!
1 right on the paw!
1 that one goes in the book!
1 POW! good one!
1 that felt amazing!
1 paws of steel!
1 nobody can stop us!
1 I felt that in my toes!
1 what a hit!
1 timing! that's timing!
1 clap! like thunder!
1 this is what paws are for!
1 a clap you can hear next door!
2 hey. we're good
2 loud and clear
2 not bad, tall one
2 that was loud. I approve
2 right on the spot. who knew
2 good clap. clean
2 well, look at us
2 that one counts
2 I jumped for that. worth every inch
2 a real one. write it down
2 solid
2 we've still got it
2 and nobody got hurt
2 my paw is awake now
2 paw met paw. good
2 I'm almost proud
2 finally a use for this paw
2 textbook
2 even I felt that
2 ok. that was cool
2 heh. yes
2 so that's how it sounds
@hi5.after
1 we should start every day like that!
1 I'm never washing this paw!
1 my paw is famous now!
1 next time with both paws!
1 that's how friends say hi!
1 how high was I? that high?
1 let's never miss again!
1 I could do that a hundred times!
1 you've got a good arm, Squinty!
1 we need a secret handshake next!
1 in my head I'm still in the air!
1 teamwork is my favorite work!
1 I'll remember this one when I'm old!
1 did the whole screen shake? a bit?
1 one more? no? ok! next time!
1 you jumped! you really jumped!
1 even my other paw is jealous!
1 that was worth the jump!
1 I feel two inches taller!
1 thank you for your paw!
1 that clap is my new favorite song!
1 friends who clap together stay together!
2 my paw is warm now. free heating
2 that's my sport for today
2 one of these a month. that's plenty
2 I'll need a moment. and a chair
2 good work. now nobody move
2 you hit hard for a tall one
2 I gave you my best paw. give it back
2 that's enough jumping for a week
2 fine, it was fun. a little
2 next time I stay down and you bend
2 I can still hear the clap
2 we make a good noise together
2 both of us are back on the floor. better
2 I have a second paw. for emergencies
2 you smiled. I saw it
2 jumping makes me hungry
2 we can be friends. until dinner
2 this is why I have arms
2 my paw says thanks. I say nothing
2 I'd do it again. in a month
2 one clap and I feel ten minutes younger
2 don't make a hobby out of it
@hug.ask
1 free hugs! one for you!
1 arms open! come here!
1 Squinty! hug! now!
1 I have a hug and nobody to give it to!
1 you look like you need a hug!
1 group hug! the group is us!
1 emergency hug! quick!
1 hug time! no excuses!
1 I've been saving this hug for you!
1 one big hug, please!
1 let me hug you! it won't hurt!
1 big hug? small hug? any hug!
1 it's been too long! hug!
1 my arms are empty! come fix that!
1 a hug for my best friend!
1 hey you! yes, you! hug!
1 I'm in a hugging mood!
1 just because! hug!
1 hug me before I burst!
1 two arms, one Squinty! perfect!
1 who's a good friend? you! hug!
1 I hug you, you hug me, deal?
2 you. hug. don't ask why
2 I require a hug. a short one
2 come here, tall one. bend down
2 my arms are open. that's rare
2 a long day of sitting. hug me
2 ok. I'm ready to be hugged
2 hug me like a warm blanket
2 three seconds of hug. I'll count
2 arms are open. this doesn't happen often
2 you look hug shaped
2 I'm only asking once. hug?
2 you're warm. share it
2 a hug, please. and no patting
2 come closer. no, closer. there
2 I'd like one hug. to go
2 you've been good. here's a hug
2 this is a hug offer. it ends soon
2 my grumpy side is asleep. quick
2 I need something to lean on. you'll do
2 bring your arms over here
2 a hug is cheaper than a heater
2 I'm in a mood. a hug would fix it
@hug.after
1 I could do that for hours!
1 squished! in a good way!
1 you give the best ones, Squinty!
1 my heart did a somersault!
1 thank you! I needed that!
1 you pat really well!
1 those are good arms!
1 again! again! please?
1 I feel all new!
1 you're softer than you look!
1 that fixed everything!
1 warm all over! even my elbows!
1 I'm full of hug now!
1 you didn't let go first! I noticed!
1 that one was extra long! yay!
1 hug number one thousand! about!
1 now I can do anything!
1 you hug like a bear! a small one!
1 I heard your heart! it goes bum bum!
1 mmm! you're like a pillow!
1 can we do this every day?
1 if I had a tail, it would wag!
2 fine. that was warm
2 you can let go now. no, wait
2 my ribs say hi
2 I felt something. probably lunch
2 you're a good blanket
2 I've had worse hugs. from doors
2 that's enough love for this week
2 you pat like a drummer
2 ok. my battery is full
2 well. I'm not made of stone
2 a bit long. I liked the long part
2 I'm not crying. I'm just warm
2 you could do this for a living
2 it's quiet when you hug. I like that
2 same time tomorrow. if I must
2 you squeezed a good mood into me
2 somebody turned my heater on
2 good hug. no notes
2 I'm flat now. but happy
2 thanks, tall one. really
2 that was my yearly hug. see you next year
2 you may do that again. ask first
@bye.out
1 my little screen misses me!
1 I had the best time! bye!
1 home calls! I can hear it!
1 thanks for having me, Squinty!
1 I left the lights on down there!
1 bye bye! I'll think of you!
1 I'll tell everybody about this!
1 that was a top visit!
1 I have to go before I move in!
1 my feet want to go home!
1 next time you come to me!
1 time flies! and now I climb!
1 hug first, then I'm gone!
1 home before I'm hungry!
1 I've seen it all! time to go!
1 leaving is the worst part! quick!
1 let's do this again! soon! very soon!
1 back to my own four walls!
1 keep my place warm for me!
1 all packed! I only brought me!
1 goodbye, big screen! goodbye, you!
1 this was a good one! bye bye!
2 I've been social enough. bye
2 home. where nobody talks. bye
2 it was nice. I'm full of nice now
2 my blanket is waiting. it worries
2 I stayed longer than planned. that's praise
2 I'm leaving. nobody cry
2 I'll go before you start singing
2 I'd stay, but I also wouldn't
2 good visit. nobody got hurt
2 I have a nap booked down there
2 you talk a lot. I'll miss it a bit
2 going down. it's easier than up
2 well. that's my limit
2 one last hug and then I'm off
2 home is where my snacks are
2 the small screen suits me better
2 time to be alone again. on purpose
2 it's been fun. there, I said it
2 I'm going. don't touch my place
2 see you when I get bored again
2 my legs want to go home. so do I
2 thanks for the floor. it was a good floor
@bye.wave
1 visit me again! I mean it!
1 say hi to the little screens for me!
1 bye bye! I'm waving with everything!
1 think of me down there!
1 write me a postcard!
1 safe trip! all two seconds of it!
1 goodbye, Squinty! you were great!
1 wave, wave, wave! big wave!
1 tell me when you're there!
1 next time stay longer!
1 there he goes! what a guy!
1 so long! watch your step!
1 my arm hurts! I'm still waving!
1 bye! the door is always open!
1 take care of your paws!
1 it's already too quiet!
1 call me! shout up!
1 see you tomorrow! or in an hour!
1 good visit! five cookies out of five!
1 I can still see you! hi again!
1 goodbye! thanks for the hug!
1 I miss you already! and you're still here!
2 off you go. watch the edge
2 bye, tall one. don't hit your head
2 the big screen is all mine again. too big
2 wave, wave. done
2 go. before I say something nice
2 off he goes. listen. quiet
2 bye. you left some noise here
2 safe trip down. it's short
2 it was fine. you can come again
2 my arm is tired. bye already
2 don't shout when you land
2 there goes my entertainment
2 I'm not waving. I'm stretching
2 bye. I'll guard the snacks
2 come back. not today. but come back
2 quiet. ah. there it is
2 you forgot to take the echo with you
2 same time never. or tomorrow
2 down he goes. like a potato
2 well. now what
2 take it slow. nobody's chasing you
2 bye. I'll think of you at lunch
@dance2.break
1 did you see my last move?
1 one sip of air! then more!
1 you dance like a champion, Squinty!
1 my feet are faster than me!
1 don't stop, music! we're coming back!
1 who taught you that? tell me!
1 my heart is dancing too!
1 swap! you dance my part!
1 we're almost in time! almost!
1 phew! one song is like a mile!
1 I invented that step just now!
1 my feet are tired but the music isn't!
1 was that your foot or mine?
1 nobody crashed! we're so good!
1 again from the top!
1 my feet are steaming! nearly!
1 look at us! we're a whole show!
1 this break is one breath long!
1 you lead now! I'll follow!
1 round two! wait! breathe! round two!
1 my legs are asking for a map!
1 don't cool down! keep wiggling!
2 my hips have filed a complaint
2 the song goes on without me. rude
2 you dance like a ladder. a happy one
2 I'm not out of breath. I'm saving it
2 where did my feet learn that
2 hold my paw. for balance. only balance
2 I only know one step. I've done it
2 that's enough rhythm for one leg
2 you jump. I'll stay on the beat
2 am I red? don't answer. I'm orange
2 I move a little. it counts as a lot
2 next round slower. or sitting
2 the beat went left. I went right
2 nobody told me it was a workout
2 wait. I lost the beat. there it is
2 your moves don't match. I like them
2 resting is part of the dance
2 my left feet are fighting
2 give me a second. or a whole verse
2 I dance better when nobody looks. look away
2 somebody's having fun. ugh. it's me
2 my legs did that without asking
@dance2.end
1 ta-da! that was us!
1 my best dance with my best partner!
1 imagine the applause! I can!
1 let's go on tour!
1 I could dance until I fall over!
1 we need matching hats for this!
1 did we just become famous?
1 that was a dance with a capital D!
1 my feet are smiling!
1 we didn't fall once! not once!
1 you and me: the best show in town!
1 what a finish! high five and everything!
1 all perfect! the wrong steps too!
1 I'm so good at this! you too!
1 wow! my legs want an autograph!
1 thank you, thank you! no, thank YOU!
1 next time we bring a band!
1 I only stepped on you twice!
1 bravo, us!
1 we should put that on a poster!
1 that's my song now! forever!
1 same time tomorrow? I'll warm up!
2 done. somebody bring me a chair
2 we looked good. mostly me
2 my knees did most of that. thanks, knees
2 that's all the dancing for this week
2 not bad for two square guys
2 I counted the steps. too many
2 we danced. nobody can take that away
2 you led. I survived
2 good song. good floor. good enough
2 my body moved. I was there too
2 I'm sitting down for the next one
2 if anybody asks, I was pushed
2 that was art. sweaty art
2 I felt the music. it felt me back
2 bow. and now a snack
2 you were fine too
2 I only stopped because we were too good
2 put that on my list of surprises
2 the floor is tired. so am I
2 fine. I'm a dancer now
2 my feet will talk about this for days
2 I moved more than my furniture ever did
@piggy.ask
1 can I stand on your head? just a little?
1 carry me! I'm light as a feather!
1 I want to be even taller! please!
1 you're strong, right? lift me!
1 your head looks like a good balcony!
1 one ride! I'll give directions!
1 be my tower! please, please!
1 I need to see far! can I get up there?
1 I've always wanted an elevator!
1 stack us! come on!
1 is there room for one more up there?
1 two Clawds high! let's try it!
1 be my ship! I'm the captain!
1 up, please! all the way up!
1 I'll hold on tight! promise!
1 lift me! I'll wave at everybody!
1 can I borrow your head?
1 you walk, I look! deal?
1 one ticket for the top, please!
1 I only ate a small lunch! promise!
1 I'll be the hat!
1 what if we were one very long Clawd?
2 I walked enough today. carry me
2 your head is flat. I noticed
2 lift, please. the stairs are broken
2 I'd like to sit on top. where it's quiet
2 I want to be taller than you. for once
2 carry me. I'll pay in compliments
2 I'm small. I fit on your head
2 one ride. I won't move. much
2 you like walking. I like sitting. see?
2 can your head hold one tired Clawd?
2 I've got a ticket. it's invisible
2 make me tall for a minute
2 the floor and I need some distance
2 you go, I stay on top. fair
2 I was told there's a bus
2 upstairs, please
2 how strong is your neck? asking for me
2 do me a favor. be a horse
2 I'd walk, but I'd rather not
2 my feet are off duty. yours aren't
2 one lift. I'm mostly air
2 kneel, tall one. I'm boarding
@piggy.ok
1 of course! this way up!
1 hop on! I'm a Clawd taxi!
1 one elevator, coming up!
1 sure! don't step on my eyes!
1 my head is your head!
1 next stop: the top!
1 I was born to carry you!
1 ready! jump when I say jump! jump!
1 hold on! I'm a wild one!
1 climb up, little king!
1 I'm strong! come on up!
1 tickets, please! just kidding! up!
1 easy! I carry bigger things! I think!
1 welcome aboard!
1 up you come, Squinty!
1 yes! I'll be the best horse!
1 this head is open for business!
1 feet first! no, the other way!
1 knees bent! back straight! hop on!
1 you can count on my neck!
1 let's get you up there!
1 my head was getting cold anyway!
2 ok. but I pick the speed
2 up. but no bouncing
2 one trip. then you carry me
2 if I fall over, so do you
2 you're lucky I'm flat on top
2 fine. I'm a chair now
2 get up. and stay still up there
2 you may. mind the paint
2 ok. but I'm not making horse noises
2 it's my head. be nice to it
2 I can carry you. complaining is included
2 step up. gently. gently, I said
2 sure. what could go wrong
2 this is a favor. a big one
2 up you get. no dancing up there
2 on top. but hold still
2 you owe me for this. one lunch
2 well, I had no plans anyway
2 climb. I'll think of something nice
2 fine. but the ride ends when I say
2 all right. watch the eyes, they're original
2 I've carried worse. I've carried groceries
@piggy.oof
1 whoa! you're a big one!
1 nnngh! I'm fine! I'm fine!
1 my legs got shorter!
1 that's a lot of Clawd!
1 steady! steady! got it!
1 are you holding a rock?
1 wow! gravity!
1 hup! like a weightlifter!
1 heavier than you look, Squinty!
1 my neck says hello!
1 ok! my head is full now!
1 hey, who's blocking my view?
1 you landed on my best thought!
1 I can do it! I can do it!
1 careful! this head has ideas in it!
1 one Clawd, extra large!
1 my feet are digging in!
1 easy! easy! there!
1 did you bring your whole house?
1 I'm a very strong table!
1 good thing I ate my breakfast!
1 so THAT'S where the cookies went!
2 hnn. fine. this is fine
2 what are you made of. lead?
2 there goes my height
2 you didn't say you brought luggage
2 my back just said a word
2 careful. I'm only one Clawd
2 less lunch next time
2 I've carried couches that were lighter
2 you have pointy feet
2 is all of that you
2 ok. nobody breathe
2 heavy is the head that wears the Clawd
2 I regret being nice
2 what's in your pockets
2 my eyes are under pressure
2 I needed a hat. not this one
2 I'm fine. ask me again in a minute
2 the floor is closer than before
2 you weigh exactly one tall one
2 someone's been at the cookies
2 whew. who ordered this
2 and I thought your voice was heavy
@piggy.go
1 full speed ahead!
1 march! left, right, left, right!
1 to the end of the world! or the screen!
1 faster! I want wind in my face!
1 follow my paw!
1 charge!
1 I see land!
1 this way! I know a shortcut!
1 look at me! I'm a giant!
1 onward, my good horse!
1 I can see over everything!
1 steer left! your other left!
1 what a ride! woohoo!
1 captain to engine room: go!
1 straight on! no brakes!
1 hello, clouds!
1 the whole world is my parade!
1 walk like a king! I'm a king now!
1 no stopping! we have places to see!
1 hooray! my feet aren't even moving!
1 it's so windy up here! yay!
1 we're a giraffe now! go, giraffe!
2 straight ahead. wake me there
2 go. I'll do nothing
2 walk. but walk like a cloud
2 mind the bumps. there are none. mind them
2 drive. I'm looking out of the window
2 ah. this is my kind of walk
2 not so fast. I'm enjoying this
2 follow my paw. no, the pointing one
2 nice view. bit shaky
2 I may never walk again
2 so this is how tall people feel
2 gently. I'm full of cookies
2 all I hear is your feet. lovely
2 you steer, I judge
2 take the scenic route
2 first class. finally
2 this way. I smell cookies
2 walk on. I'll tell you when I'm bored
2 you've got a good head for this
2 left foot, right foot. you're doing fine
2 I'm not heavy. I'm important
2 to the kitchen. or the end of the screen
@piggy.back
1 and around! now the other way!
1 home again! same road, new view!
1 turn the ship around!
1 again! the way back is the best!
1 reverse! beep, beep, beep!
1 I've seen that side! now this one!
1 u-turn! hold on!
1 about face! march!
1 back we go! same road, new view!
1 round trip! I paid for both ways!
1 back! I forgot to wave at something!
1 now with more speed!
1 other direction! I'm the boss up here!
1 don't get tired! we're so close!
1 one more stretch! you're a great horse!
1 the world ends here! turn around!
1 and we're off again!
1 back to where the story began!
1 new direction! new adventure!
1 swing me around! yippee!
1 the return of the giant!
1 spin on the spot! I love this part!
2 that's far enough. back, please
2 other way. I've seen this part
2 turn around. slowly. I'm up here
2 and now home. I left my seat there
2 back. this side is all the same
2 you missed my stop. go back
2 round we go. easy on the curve
2 I've changed my mind. that way
2 return trip. same price. free
2 back we go. I'm not getting off
2 let's see it again, from the other side
2 now the same again, backwards
2 turn. mind my balance
2 the way back is always shorter. good
2 I'd like to see the start again
2 you're breathing loud. nice. onward
2 one more. you're warm now anyway
2 a small turn. don't spill me
2 back to the part of the floor I like
2 back to base. no rush
2 is there a faster horse? no? ok
2 I'm learning the road by heart
@piggy.end
1 I was THIS tall!
1 wow! I'm short again! so strange!
1 that was better than a roller coaster!
1 you're the best horse I know!
1 I want to do that every morning!
1 next time we go further!
1 I saw the whole world from up there!
1 my turn to be the horse! maybe later!
1 thanks, Squinty! you're so strong!
1 down already? so soon?
1 the view! the wind! the wobble!
1 you deserve a carrot!
1 I'm a little dizzy! the good kind!
1 best seat in the world: you!
1 what a ride! did you have fun too?
1 I was a giant! now I'm me!
1 I'd pay for that! how much?
1 solid ground! hello again!
1 I saw your head from above! nice head!
1 that's how kings travel!
1 five minutes of fame! thank you!
1 can we go again? after your nap?
2 back on my own feet. sadly
2 you're a good bus
2 I'd walk with you again. on you
2 smooth landing. mostly
2 the floor is lower than I remember
2 thank you for your neck
2 I liked the part where I did nothing
2 good driver. no questions asked
2 that's how I like to travel
2 I'll recommend you to my friends. you
2 let's do that whenever I'm tired. always
2 that was the high point of my day
2 my feet didn't hurt at all
2 nice ride. ring the bell next time
2 I could see dust on everything
2 you breathe loudly. otherwise perfect
2 I got where I wanted. which was here
2 you can keep the job
2 up there I was somebody
2 here's your tip: eat more
2 down again. oh well
2 I've never been this rested after a walk
@piggy.done
1 phew! you're a whole workout!
1 that was hard! I loved it!
1 my neck is stronger now! I can feel it!
1 any time! but not now!
1 was I a good horse? neigh?
1 I carried you! all the way! me!
1 wow! I need water! and a medal!
1 next time eat less soup, Squinty!
1 my head is so light now! I'm floating!
1 nobody carries like I carry!
1 so many orders! I followed two!
1 look, my legs are still walking!
1 heavy, but worth it!
1 tomorrow I'll lift two of you!
1 my feet made dents in the floor!
1 that's my good deed for today!
1 I could carry you to the moon! after a break!
1 horses have it hard! respect!
1 you're welcome! puff! you're welcome!
1 I'm a Clawd, not a truck! ok, a small truck!
1 did you like the view? good! puff!
1 my head will miss you! my neck won't!
2 I was a bus. now I'm a nap
2 my neck is on strike
2 next time take the stairs
2 I feel lighter. about one tall one lighter
2 I need to lie down. for a season
2 I'd like my head back the way it was
2 you're welcome. now carry my complaints
2 I'm strong. I'm also done
2 was that a mile? it felt like a mile
2 the horse needs oats. cookies are fine
2 this body wasn't built for traffic
2 you pointed a lot. I walked a lot
2 I'm never getting that height back
2 that's my exercise until spring
2 puff. no more customers today
2 I heard my back clap
2 if I lie down, don't step on me
2 and not even a tip
2 my head has your footprints on it
2 you had the view. I had your feet
2 you smiled the whole way. I could feel it
2 I'll send you the bill. it's soup
";
}
