// The short catch-ups: one of the two comes over, they sit side by side for about a minute, four to eight lines, and that is it.
// 1 = the tall-eyed one, 2 = the squinty one. How to write them: top of clawd_pet_talks2.cs (the long talks).
//   @@short:name [checks]    1:nod words      2:laugh = only the movement      ~ = a few quiet seconds      ~~ = a long silence
// At the end of this file are the words around every talk, normal groups like in clawd_pet_talk.cs:
//   talk.hello = the guest arrives         talk.ok = the host answers that
//   talk.ask = the host speaks first       talk.here = the guest answers that (every answer has to fit every question)
//   talk.bye = the guest gets up           talk.bye2 = the host says bye
//   talk.back = they go on after the owner clicked or stroked one of them in the middle
static partial class Voice {
  const string SHORT1 = @"
@@short:howareyou
1:look how are you?
2:think compared to what?
1:shrug yesterday
2:nod one day older. otherwise fine
~
2:look and you?
1:star I found a new way to stand!
2:tilt what's new about it?
1:proud mostly the legs

@@short:slept
1:tilt how did you sleep?
2:nod like a professional
1:look any dreams?
2:sigh I was awake in all of them
~
1:gasp that sounds exhausting
2:sleepy that's why I need a nap

@@short:feet
1:look how are your feet?
2:count all four showed up today
1:nod mine too. one was late
2:tilt which one?
~
1:shrug back left. it says there was traffic
2:roll that foot has an excuse for everything

@@short:anythingnew
1:look anything new?
2:think I moved a little
1:gasp WHEN?
2:nod earlier. you missed it
~
1:sigh I always miss the big stuff
2:shrug I might do it again
1:star can I watch?
2:doubt not if you stare

@@short:lostthought
1:sigh I lost a thought
2:tilt what did it look like?
1:think small. something about cheese
2:look I found one like that
~
1:star can I see it?
2:nod it goes: cheese is great
1:love that's mine!
2:shy it was happy with me

@@short:guesswhat
1:star I had a dream last night!
2:look about what?
1:tilt guess!
2:chew soup
~
1:gasp how do you DO that?
2:shrug it's always soup

@@short:doctor
2:nod I saw a doctor once
1:gasp what did he say?
2:shrug nothing. I only saw him
1:tilt from far away?
~
2:nod he waved. I've been fine ever since
1:love doctors are amazing

@@short:exercise
2:proud I exercised today
1:star what did you do?
2:nod I reached for something
1:tilt how many times?
2:look once. I'm not a machine
~
1:look did you get it?
2:sigh it was too far

@@short:diary
1:write dear diary. today was exciting
2:look what happened?
1:write Squinty wants to know what happened
2:tilt so what happened?
1:write he's still asking. thrilling
~
2:shy am I in there a lot?
1:nod you're the whole middle part

@@short:bin
1:think what does the recycle bin do all day?
2:nod it eats
1:look and when it's full?
2:nod somebody empties it
~
2:sigh I'm a bit jealous
1:tilt of the eating?
2:nod of starting over with an empty stomach

@@short:howwemet
1:love do you remember how we met?
2:nod you stood on my foot
1:look which foot?
2:sigh the front left. it still brings it up
~
1:shy I was nervous
2:nod you said: nice feet
1:proud they were!
2:shy they still are

@@short:complaint
2:nod I'd like to make a complaint
1:write go ahead, sir
2:sigh dinner is too far away
1:write noted. anything else?
~
2:think no. that's my only complaint
2:sigh I'd like to have more of them
1:write too few complaints. got it

@@short:whistle
1:star I learned to whistle!
2:look let's hear it
1:shout FWEE FWEE!
2:doubt you just said fwee
~
1:shrug it's a start
2:nod fwee
1:gasp you can WHISTLE?!

@@short:shadow
1:whisper my shadow's following me again
2:look what does it want?
1:think same as me, but flatter
~
2:nod my shadow's asleep
1:tilt how can you tell?
2:sleepy it's lying down

@@short:bestthing
1:tilt what was the best thing today?
2:think this
1:love aww. talking to me?
2:nod sitting
~
1:sigh oh
2:shy fine. both

@@short:newword
1:proud I learned a new word. flabbergasted!
2:look what does it mean?
1:shrug I'm flabbergasted that you ask
2:nod so you don't know
~
1:nod could you pass the flabbergast?
2:sigh we're out of it

@@short:chair
2:think I'm thinking of getting a chair
1:look you're already sitting
2:nod this is just practice
1:tilt how long have you practiced?
2:proud all my life
~
1:star you'll be amazing in a chair
2:shy I don't want to rush it

@@short:posture
1:stretch I think I grew today!
2:doubt that's posture
1:tilt can I keep it?
2:nod as long as you hold it
~
1:stretch
1:flop
1:look how long was I tall?
2:count four seconds
1:proud best four seconds of my life

@@short:bread
1:tilt if you weren't a Clawd, what would you be?
2:nod a loaf of bread
1:star I'd be a firework!
2:sigh of course you would
~
1:love would we still sit together?
2:think not too close. I burn easily

@@short:recipe
2:whisper I have a secret recipe
1:star for what?
2:nod toast
1:look what's the secret?
~
2:whisper bread
1:whisper I won't tell anybody
@@short:tabs
1:tilt what's a browser tab?
2:nod something you'll read later
1:look when's later?
2:sigh nobody's ever been there
~
1:think it must be full of tabs
2:sleepy sounds lovely. nobody in a hurry

@@short:terms
1:look did you read the terms and conditions?
2:nod the beginning. very slow story
1:tilt how does it end?
2:nod I agree
~
1:gasp and then?
2:sigh they wrote a new one. they always do

@@short:cookies
1:tilt do we accept all cookies?
2:love always
1:look it says we can manage them
2:chew I manage them fine
~
1:nod or we take only the necessary cookies
2:look they're all necessary

@@short:internet
1:gasp what if the internet goes out?
2:look where would it go?
1:think outside, I guess
2:nod good. it never gets any sun
~
1:tilt would it come back?
2:nod when it's hungry

@@short:printer
1:whisper have you ever seen the printer?
2:look nobody's ever seen it work
1:shiver they say it can smell a deadline
2:nod that's when it takes its nap
~
1:whisper what does a printer eat?
2:nod paper. always two at once

@@short:undo
1:think what if real life had an undo button?
2:nod I'd eat everything twice
1:star I'd fall off everything twice!
2:look you do that without the button

@@short:loading
1:look what do you do when it says loading?
2:nod nothing
1:tilt and when it's done loading?
2:nod nothing, but faster
~
1:shy I always turn around with the circle
2:sigh I know. I got dizzy watching

@@short:shoes
1:think do we need shoes?
2:count that's four each
1:gasp and four bows to tie!
2:sigh we'd be ready by summer
~
1:look so, no shoes
2:nod slippers, maybe

@@short:reflection
1:shy I got scared today
2:tilt of what?
1:shy me. there was one of me in a window
2:nod you do come out of nowhere
~
1:nod so I waved
2:look did he wave back?
1:star RIGHT AWAY! nice guy

@@short:smalltalk
1:star let's make small talk!
2:nod crumb
1:tilt what?
2:shrug it's small
~
1:think dot
2:nod now we're talking

@@short:chairforchairs
1:star I invented a chair for chairs!
2:look why would a chair need a chair?
1:nod they stand all day
~
2:love kindest thing I've ever heard
1:look but now the new one has to stand
2:hide oh no

@@short:hug
1:tilt how long should a hug be?
2:think until somebody needs a snack
1:look so about a minute
2:nod more like half of one
~
1:shy do you need a snack?
2:shy not yet

@@short:toldyou
2:tilt did I already tell you this?
1:look tell me what?
2:nod so I didn't
1:star TELL ME!
~
2:think I forgot what it was
1:nod good story anyway

@@short:borrow
1:shy can I borrow something?
2:doubt what?
1:nod five of your minutes
2:look when do I get them back?
1:star tomorrow! six of them!
2:nod deal

@@short:opposite
1:star let's only say the opposite today!
2:nod no
1:bounce so YES!
~
2:nod I'm not hungry
1:laugh
2:sigh I love this game
~
1:look wait. do you?

@@short:map
1:write I'm drawing a map of the screen
2:look where are we?
1:point here. the two orange dots
2:doubt why is my dot wider?
~
1:shy it's to scale

@@short:pigeons
1:whisper I think the pigeons have a plan
2:look what makes you say that?
1:nod they nod at each other. all day
2:nod hm
1:nod hm
~
1:gasp WE nod at each other all day!
2:look so what's our plan?
1:whisper we need a plan

@@short:danger
1:count breakfast is at eight, lunch is at noon
2:shiver four hours of open country
1:gasp how do you survive?
2:nod snacks. you hop from one to the next
~
1:star so you DO hop!
2:sigh only on that route

@@short:ideas
1:tilt where do your ideas come from?
2:nod they get delivered
1:star what was the last one?
2:nod nap
~
1:look and the one before that?
2:shrug they always send the same one

@@short:echo
1:shout ECHO!
~
2:sigh echo
1:star it answered!
2:nod every time
~
1:shout SOUP!
2:love soup

@@short:handshake
1:star we need a secret handshake!
2:look how secret?
1:whisper nobody can ever see it
2:nod then we just did it
~
1:gasp when?
2:nod exactly

@@short:clothes
1:think what should I wear today?
2:nod orange
1:look I wore orange yesterday
2:nod and it worked
~
1:gasp what if somebody else wears orange, too?
2:look
1:shy oh. it looks good on you

@@short:birthday
1:tilt when's your birthday?
2:think when do we have cake?
1:nod on your birthday
2:nod then it's today
~
1:star HAPPY BIRTHDAY!
2:look where's the cake?
1:sigh we don't have one
2:nod then it's tomorrow

@@short:rich
1:tilt what would we do if we were rich?
2:think sit in a chair
1:look you don't have a chair
2:nod that's how rich we'd be

@@short:alarm
1:proud I set an alarm
2:doubt for what?
1:shrug I forgot. but it's really loud
2:look when does it go off?
~
1:whisper that's the exciting part
2:hide

@@short:stairs
1:look why don't screens have stairs?
2:nod nobody asked for them
1:star WE should ask for stairs!
2:doubt then somebody has to climb them
~
1:nod good point. no stairs
2:proud another problem solved

@@short:fanmail
1:star I got fan mail!
2:look who wrote it?
1:shy me
2:tilt what does it say?
~
1:write keep it up, handsome
2:nod you should write back

@@short:waiting
1:look what are we waiting for?
2:shrug I thought you knew
1:tilt I thought YOU knew
~~
2:nod it's going well, though
1:nod very well

@@short:bug
1:shiver I think I have a bug
2:look what does it do?
1:shrug it sits next to me and says nothing
2:look that's me
~
1:shy oh. hi
2:nod hi
@@short:coffee
1:tilt what is coffee?
2:think a warm alarm clock
1:look and decaf?
2:sigh a warm clock

@@short:fridgelight
1:whisper does the light in the fridge ever go out?
2:nod when you close the door
1:tilt how do you know?
2:shy I stayed in there once
~
1:gasp what's it like in the dark?
2:love peaceful. smells like cheese

@@short:rock
1:think if you were a rock, what kind?
2:nod a warm one, in the sun
1:star I'd be a rolling one!
2:sigh then who'd sit next to me?
~
1:look I'd roll back
2:shy ok

@@short:slowmotion
2:nod I'm doing everything in slow motion today
1:look since when?
2:sleepy this morning
1:tilt I didn't notice any difference
~
2:proud years of training

@@short:thirdone
1:think what if there was a third one of us?
2:doubt where would he sit?
1:look between us?
~
2:look
1:look
1:nod no
2:nod no
";

  // ---------- these need something to be so: a day, the weather, something that happened today ----------
  const string SHORT2 = @"
@@short:monday[monday]
1:star it's Monday! new week, new us!
2:sigh I liked the old us
1:look what was better about them?
2:nod they had a weekend

@@short:tuesday[tuesday]
1:tilt what's Tuesday for?
2:think it keeps Monday and Wednesday apart
1:gasp do they fight?
2:nod we never let it get that far

@@short:wednesday[wednesday]
1:star it's Wednesday! we're halfway!
2:nod then let's rest
1:look but we just started
2:proud and look how far we got

@@short:thursday[thursday]
1:tilt is Thursday important?
2:nod it holds the door for Friday
1:love that's so nice of it!
2:sigh nobody ever says thank you
~
1:shout THANK YOU, THURSDAY!

@@short:friday[friday]
1:bounce it's Friday! any plans?
2:count sit. eat. sit again
1:look that's what you did all week
2:nod yes. but now it's on purpose

@@short:saturday[saturday]
1:bounce it's Saturday! let's do everything!
2:sigh let's do one thing
1:look which one?
2:nod Saturday

@@short:sunday[sunday]
1:tilt what do people do on a Sunday?
2:nod nothing, slowly
1:look and when they're finished?
2:nod they start over
~
1:star we'd be so good at Sunday!
2:look this is Sunday
1:proud WE'RE SO GOOD AT IT!

@@short:rain[rain]
1:look it's raining outside
2:love good. soup weather
1:tilt what isn't soup weather?
~
2:think I'll let you know

@@short:snow[snow]
1:star it's snowing! let's build a snow you!
2:doubt with a snow chair?
1:nod and four snow feet!
2:shiver I'm cold just planning it
~
1:look so we plan it tomorrow?
2:nod from under a blanket
@@short:cold[cold]
2:shiver {temp} outside. who ordered that?
1:tilt do you need a blanket?
2:think I need to be a potato. in foil
1:look and what would I be?
~
2:shy the other potato
1:love I'd be a great other potato

@@short:hot[hot]
1:sigh {temp} outside. even the sun's sweating
2:flop I'm half soup already
1:look which half?
2:nod the half that had plans

@@short:windy[windy]
1:look it's really windy outside
2:nod somewhere a hat is having the best day
1:star I hope it writes!
2:sigh hats never write

@@short:fog[fog]
1:look where did the outside go?
2:nod it's foggy
1:whisper what if it comes back different?
2:think check the trees first
~
1:whisper and if the trees are wrong?
2:nod act natural

@@short:storm[storm]
1:hide there's a storm out there
2:nod there's a Clawd in here
1:look two Clawds
2:proud see? the storm's outnumbered

@@short:winter[winter]
1:tilt why does it get dark so early in winter?
2:nod the sun only works half days
1:look who does the other half?
~
2:nod the fridge light

@@short:spring[spring]
1:star it's spring! everything's waking up!
2:sigh can everything be quiet about it?
1:love even the flowers!
2:nod flowers get it. they just stand there

@@short:summer[summer]
1:think where does winter go in summer?
2:nod the freezer
1:gasp is it ok in there?
2:love it lives next to the ice cream

@@short:autumn[autumn]
1:look why do leaves fall?
2:nod they're finished
1:tilt with what?
2:sigh being up
~
1:nod respect
2:nod respect

@@short:flight[1.throws>0]
1:star I flew today!
2:look how was the flight?
1:count fast. no snacks. hard landing
2:nod two stars
~
1:nod the view was great, though
2:tilt would you fly again?
1:shrug I don't think it's up to me

@@short:thrown[2.throws>0]
2:sigh I got thrown today
1:star LUCKY! how was it?
2:doubt there was a lot of air in it
1:love air's the best part!
~
2:sigh then there was suddenly a landing
1:tilt was the landing nice?
2:nod firm

@@short:clicks[1.boops>5]
1:proud I got {boops} clicks today
2:look what did they want?
1:love me!
2:nod fair
~
1:whisper what if I'm secretly a button?
2:tilt a button for what?
1:proud for more me!

@@short:dignity[2.pets>3]
2:shy I got petted today
1:star where?
2:shy on the head
1:gasp the GOOD place!
~
1:look did you purr?
2:doubt I vibrated. with dignity

@@short:worth[treasures>2]
1:proud we have {treasures} treasures now
2:look what are they worth?
1:love to us? everything
2:tilt and to other people?
1:think about one sandwich
~
2:look what kind of sandwich?
1:gasp NO!

@@short:greg[has=greg]
1:nod I had a long talk with Greg today
2:look how's the rock?
1:nod busy. somebody has to hold the floor down
2:love good man
~
1:shy I told him all my dreams
2:tilt what did he say?
1:nod nothing. but the right kind

@@short:song[music]
1:wiggle do you know this song?
2:nod we've met
1:bounce my feet know the next part!
2:sigh tell them not to spoil it

@@short:words[working]
1:look Claude's working again
2:tilt what's he making?
1:shrug something with a lot of words
2:nod I wrote something once
~
1:star what was it?
2:proud a list. bread, bread, butter
1:gasp what an ending!

@@short:stillup[late,here]
1:whisper it's {hour} and #me is still up
2:look maybe he's guarding something
1:tilt what?
2:nod the chair
~
1:whisper should we tell him to go to bed?
2:sleepy you tell him. I'm whispering
1:whisper #me. bed
2:nod very subtle

@@short:summary[morning]
1:star good morning! ready for today?
2:sleepy what's today about?
1:shrug nobody knows yet!
2:sigh wake me when there's a summary

@@short:howwasyourday[evening]
2:sigh how was your day?
1:count four hops, two ideas, one scare
2:look what was the scare?
1:shy one of the ideas
~
1:tilt and how was yours?
2:nod long. but mostly horizontal

@@short:noon[noon]
1:look it's noon
2:nod I know. I felt it
1:tilt where?
2:belly everywhere
~
1:think what's for lunch?
2:nod first, what's for second lunch?

@@short:owls[late]
1:whisper it's {hour}. are we owls now?
2:tilt what do owls do?
1:think sit in the dark and look
2:nod then I've always been an owl
~
1:star hoo!
2:sigh quietly, owl

@@short:sleeps[advent]
1:bounce how many sleeps until Christmas?
2:tilt yours or mine?
1:look what's the difference?
2:sleepy I do nine a day

@@short:wrapping[advent]
1:proud I can wrap any present in one second
2:doubt how?
1:nod I close my eyes and say: surprise!
2:think who closes their eyes?
~
1:look oh. THEY do
2:nod it still saves paper

@@short:christmas[christmas]
1:star merry Christmas!
2:love merry Christmas
1:shy I got you something
2:look for me? what?
~
1:love me. I'm staying all day
2:shy that's a lot of present
1:bounce I KNOW!

@@short:newyear[newyear]
1:star what do we change in the new year?
2:think the date
1:look and what else?
2:nod let's not rush it

@@short:day[day>6]
1:proud this is our day number {day}
2:look what have we learned so far?
1:think the arrow doesn't bite
2:nod and pixels aren't food
~
1:star here's to many more!
2:look pixels?

@@short:myhat[1.hat]
1:hat what do you think of my hat?
2:look good hat
1:star really?
2:nod it's doing most of the work

@@short:yourhat[2.hat]
1:look nice hat
2:nod it picked me
1:tilt how?
2:shrug I was the one sitting still

";

  // ---------- the words around a talk ----------
  const string TALKS = @"
@talk.hello
1 hey, neighbor!
1 is this seat taken?
1 it's me again!
1 got a minute? or ten?
1 knock knock, it's a visit!
1 I brought my whole self
1 I came all this way!
1 guess who had an idea!
1 I need to tell you something
1 you looked like you needed noise
1 visiting hours!
1 I missed you since earlier
1 mind if I park here?
1 special delivery: me!
1 I have news! small news
1 I couldn't sit still, so I'm here
1 can I sit in your view?
1 I walked here all by myself
1 room for one more?
1 surprise! it's me, but closer
1 let's talk about things!
1 your loud neighbor is here
1 permission to sit?
1 I was in the area
1 I followed the smell of quiet
1 one visitor, no luggage
1 my legs said: go see Squinty
1 look who's bored! me!
2 I walked. be impressed
2 don't get up. I won't either, soon
2 is this spot warm?
2 I got bored of my own spot
2 one of us looked lonely. guess who
2 I brought no gifts. just me
2 any snacks at this address?
2 I'm only here for the company
2 make room, I'm soft
2 it's too quiet at my place
2 I came for the view. and you
2 I need to sit near somebody
2 that was a long walk
2 nobody carried me. rude
2 so this is your place
2 I'd knock, but it's effort
2 hello. I'm the guest
2 I've got time. too much of it
2 I smelled company
2 here I am. no applause
2 thought I'd check on you
2 my feet voted to visit you
2 hey, tall one
2 permission to lean?
2 I was on my way to nowhere
2 I'm not lost. I'm visiting
2 I've sat alone enough today
2 you've got the good neighborhood
@talk.ok
1 you came! you CAME!
1 best seat's right here!
1[spot] welcome to my spot!
1 sit! sit! tell me everything!
1 I was hoping it was you!
1 this seat has your name on it!
1 look who walked!
1 a guest! act normal, me
1 yes! company!
1 I was just thinking out loud!
1 you made it!
1 make yourself comfortable!
1 finally, an audience!
1 I tidied up. kind of
1 any time! every time!
1 how was the trip?
1 did you walk the whole way?
1 this calls for sitting!
1 you're right on time! for anything!
1 I knew those footsteps
1 come on in! there's no door!
1 two is my favorite number!
1 hello hello hello!
1 the seat's been waiting for you
1 great, now it's a party!
1 oh good, I was running out of me
1 Squinty! on foot!
1 I have so much to tell you
2 oh, good. it's only you
2 fine. sit
2 the seat's free. always is
2 indoor voice, please
2 I was almost lonely. almost
2 careful, I'm soft on that side
2 you may stay
2 I had a feeling. it was you
2 did you bring food?
2 sure. I wasn't busy
2 hey. mind the crumbs
2 I heard you coming. everybody did
2 sit. it doesn't cost anything
2 there goes my quiet. good
2 make it a long visit
2 I kept it warm for you
2 alright. what is it this time?
2 I was about to do nothing. join me
2 you again. nice
2 pull up some floor
2 I'm not going anywhere
2 welcome to the quiet part
2 yes, yes. settle down
2 finally. I was getting cold
2 ok, but no hopping
2 I'd get up, but look at me
2 the tall one. what an honor
2 stay. you block the draft
@talk.ask
1 what brings you here?
1 so, what's the news?
1 well, well, well! what's up?
1 to what do I owe the pleasure?
1 you walked over! what for?
1 what's on your mind?
1 what can I do for you?
1 what's the occasion?
1 you look like you have a story
1 tell me! what is it?
1 ok, why the visit?
1 what's going on?
1 is everything alright?
1 did something happen?
1 what does my favorite guest want?
1 what's cooking?
1 speak! what's new?
1 you're here! why? I don't care! why?
1 what's the mission?
1 how can the host help?
1 what's up at your end?
1 quick, what is it?
1 something on your mind, neighbor?
1 why the long walk?
1 talk to me! what's up?
1 what are we up to?
2 what is it?
2 so. what do you want?
2 is something on fire?
2 you have that look again. what?
2 what broke?
2 well? let's hear it
2 ok, who sent you?
2 why are you smiling?
2 what did I do?
2 alright. what's up?
2 should I be worried?
2 what's wrong with your own seat?
2 you're up to something. what?
2 yes? what?
2 what now, tall one?
2 go on. why are you here?
2 who's chasing you?
2 is this about something?
2 hm. what do you need?
2 that was fast. what is it?
2 what's the matter? out with it
2 let me guess. no, you say it
2 did something happen?
2 what brings you to the quiet side?
2 and? what's the reason this time?
2 you didn't walk here for nothing, did you?
@talk.here
1 nothing! I just like you!
1 no reason! the best reason!
1 I was just passing by!
1 I had to sit with somebody!
1 I thought you'd never ask!
1 I ran out of me to talk to
1 ok, so, listen
1 you won't believe it!
1 it can't wait!
1 I've been thinking!
1 just sitting! with words!
1 I missed your face!
1 let me sit first. ok. so!
1 I have a theory and no audience
1 so many things!
1 I need your opinion!
1 oh, you know me!
1 nothing's wrong! yet!
1 my legs brought me. ask them
1 company! I want company!
1 it's important. kind of
1 I just wanted to see you sit
1 long story! I'll start in the middle
1 I'm here for the conversation!
1 you'll see! sit tight!
1 I got tired of my own jokes
2 nothing. just sitting
2 let me arrive first
2 in a minute. I walked
2 nobody sent me. I walked
2 I was nearby. sort of
2 my seat was getting dull
2 just checking on you
2 do I need a reason? I'm soft
2 I came for the quiet. wrong place
2 ask me again when I'm comfy
2 nothing's wrong. I'm just here
2 I felt like company. shh
2 oh, this and that
2 you talk, I'll nod
2 a bit of everything
2 hm. good question
2 I'll tell you while I sit
2 I had a thought. it was heavy
2 it was drafty at my place
2 I ran out of things to look at
2 you looked warm
2 no reason. don't make it weird
2 I wanted to hear something loud
2 just resting. near somebody
2 the usual. nothing, but together
2 I forgot. it'll come back to me
@talk.bye
1 ok! gotta hop!
1 good talk! great talk!
1 my seat misses me
1 same time next time?
1 I'm off! don't cry!
1 thanks for having me!
1 best visit I ever visited
1 I have to go be busy
1 keep my seat warm!
1 until the next theory!
1 well, the world needs me
1 if you need me, just yell
1 I'll let you get back to sitting
1 that's all my news! bye!
1 bye! I'll wave when I get there
1 I'm going before I say more
1 to be continued!
1 now for the long walk home
1 let's do this again!
1 you're a good listener
1 ok, my legs are ready
1 I'll think about what you said
1 one more thing! no, that was it
1 see you around the screen
1 goodbye, seat. goodbye, friend
1 I'm leaving. look how brave
1 off I go! into the wide screen!
1 my spot's calling. it sounds like me
2 well. my spot's getting cold
2 that's enough people for today
2 this was nice. moving on
2 I should go lie down
2 ok. that was my talking
2 I've used up my words
2 good talk. long walk
2 bye. don't make me wave
2 time for my after talk nap
2 I'm off. slowly
2 I'll leave you the crumbs
2 my seat gets lonely
2 if I leave now, I'm home by dinner
2 you're not bad company
2 same time, some time
2 I'd stay, but I'm full of conversation
2 back to my quiet. it's fine too
2 take care of that loud head
2 well, this walk won't walk itself
2 thanks for the chair. there was none
2 let's not talk again soon. kidding
2 be quiet when I'm gone. or don't
2 alright. everybody back to sitting
2 I'm going home to digest this
2 next time you walk
2 goodbye. that's the short version
2 I'm getting up. watch this
2 that was a lot. good, but a lot
@talk.bye2
1 bye! come back soon!
1 already?!
1 I'll be here! right here!
1 that was the best talk ever!
1 watch your step!
1 bring a theory next time!
1 byeeeee!
1 don't forget me!
1 wave when you're home!
1 I miss you already
1 safe travels, short legs!
1 high quality talk!
1 I'll keep the seat warm!
1 wait! no, nothing. bye!
1 come back any time! or sooner!
1 thanks for walking all that way!
1 look both ways!
1 ten out of ten, would chat again
1 I'll write about this
1 next time I'll visit you!
1 you're my favorite guest!
1 don't be a stranger!
1 tell your spot I said hi!
1 GOODBYE! was that too loud?
1 so long, soft one
1 there he goes! on his own legs!
1 I'll think of more to say!
1 enjoy the sitting!
2 bye. take the noise with you
2 ok. hop carefully
2 that was almost too much fun
2 go on. I'll be sitting
2 good. now I can think about it
2 I'm here all day. every day
2 bye. that was a lot of words
2 I'll miss you in a minute
2 leave the door open. there's no door
2 safe trip, loud one
2 alright. quiet time
2 come again. not right away
2 thanks for coming. and for going
2 hm. it's roomy now
2 I'll tell the crumbs you said bye
2 walk, don't hop
2 ok. same seat next time
2 you're alright, tall one
2 don't trip over your ideas
2 take a nap for me
2 my head needs a minute
2 it was a pleasure. mostly
2 until next time. no rush
2 bye. I liked it. shh
2 there goes the entertainment
2 don't look back. I'm already napping
2 I'll wave. in my head
2 good. more seat for me. hm
@talk.back
1 ok! where were we?
1 sorry! I'm popular
1 and we're back!
1 so, as I was saying
1 that was for me. ok, go on
1 where was I? oh, right
1 quick break. now, back to it
1 hold that thought. ok, unhold it
1 I lost my place. found it!
1 ok, I'm listening again
1 what did I miss? nothing? good
1 back to the important stuff
1 excuse that. go on!
1 from the top! no, the middle!
1 right. we were talking!
1 interruptions are part of the show
1 so! the thing!
1 I never left, but I'm back!
1 please go on, I'm settled
1 now where did my sentence go?
1 ok, all of me is listening
1 I still know where we were!
1 it happens when you're cute
1 moving on!
1 that was nice. anyway!
1 one adventure at a time. go on
2 where were we? sitting, I think
2 hm. go on
2 so. before that happened
2 as somebody was saying
2 I forgot nothing. carry on
2 that was something. so
2 right. back to the slow part
2 I lost my words. give me a second
2 we'll pretend that didn't happen
2 ok. where did we stop?
2 pick it up anywhere. I'll catch up
2 you were talking. you always are
2 I was in the middle of listening
2 back to business
2 ok. my turn or yours?
2 excuse us. go on
2 right. that thing you said
2 I need a second. ok, done
2 I kept your place
2 and now, the rest of it
2 don't start over. please
2 let's continue sitting
2 so, that happened. and?
2 ok, I'm back in it
2 well. on with it
2 no more visitors, please. go on
";
}
