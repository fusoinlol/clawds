// What the squinty Clawd (2) says when the owner clicks him. How to read and write these lists: top of clawd_pet_talk.cs.
// One to five words. Dry and cosy, always hungry, secretly soft. Never the same joke twice, true at that moment, clear.
static partial class Voice {
  const string CLICKS2 = @"
@click
2:sigh I'm off duty
2:look yes?
2:belly that's my stomach
2:belly careful, lunch is in there
2:tilt do you have snacks?
2:star is this about food?
2:chew press again for soup
2:puff I'm not a doorbell
2:nod noted
2:doubt how rude. again?
2:sigh I was nearly comfortable
2:tap you woke my foot
2:nod my insurance covers this
2:bow your poke is important
2:sigh please leave a message
2:count I charge by the poke
2:point that'll be one cookie
2:nod put it on my tab
2:love ah, my regular
2:nod mm. hello to you too
2:sigh gently, I'm antique
2:shy I bruise like a peach
2:jelly medium soft, as ordered
2:belly still warm inside
2:flop I'm a loaf, don't poke
2:roll yes, I'm real
2:shrug this opens nothing, sorry
2:doubt you saw nothing
2:shrug I'm all forehead, sorry
2:chew handle with snacks
2:nod fully booked today
2:sigh objection. no, withdrawn
2:tilt is this an interview?
2:nod I'll allow it
2:peek wrong door
2:whisper don't tell the tall one
2:yawn I had a nap planned
2:look that was my elbow. probably
2:look was I blocking something?
2:proud I can move. I won't
2[!friday]:tilt is it Friday yet?
2:jelly careful, that's the soft side
2:chew one dumpling, please
2:freeze I'm buffering
2:chew ask me after lunch
2:nod consider me poked
2:doubt was that necessary? fine, nice
2:sleepy I'm listening. mostly
2:shiver I felt a breeze
2:proud I know. I'm irresistible
2:sigh emotionally, ow
2:doubt somebody wants attention
2:look me? you meant me?
2:proud I'm decorative
2:jelly contents may have shifted
2:no no refunds
2:puff I was here first
2:tap this is a quiet zone
2:sigh sigh. hello
2:belly my pulse goes snack, snack
2:shrug I'd get up, but
2:doubt who let you in?
2:tap that tickled my one ankle
2:look you've got clicky fingers
2:sigh I'm fragile. bring cake
2:no mind the paint
2:sigh always me, isn't it
2:point one per customer
2:roll yes, I noticed
2:sleepy shh, I'm marinating
2:belly I'm 40 percent bread
2:point next window, please
2:proud I do accept tips
2:sigh that was almost exercise
2:tilt is my shift over?
2:doubt you're lucky I like you
2:no I'll think about it. no
2:gasp am I on the menu?
2:flop tell my story
2:wave I regret nothing. also, hi
2:gasp how did you find me?
2:jelly smooth. almost professional
2:shrug you could just wave
2:chew I was thinking about cheese
2:belly was it something I ate?
2:no my knees voted no
2:tap what's the magic word?
2[!monday]:sigh this better not be Monday
2:no I'm not the start menu
2:tilt did the arrow sneeze?
2:look I need a witness
2:shrug it's a living
2:sigh remind me to complain later
2:point use that finger for pizza
2:sleepy I'm not lost, I'm resting
2:love you have a gentle boop
2:laugh fine. one smile. there
2:doubt don't stop on my account
2:look do I look busy? exactly
2:chew some of us were chewing
2:sleepy that's the snooze button
2:think that's my thinking side
2:look hm? I was elsewhere
2:nod you may continue
2:love is that a tiny hug?
2:shy my reputation, please
2:tap I'm being very patient
2:jelly if I squeak, forget it
2:roll quality control again?
2:belly still fresh, thank you
2:boing good bread springs back
2:shiver you're letting the warmth out
2:sigh I'll pretend that hurt
2:doubt I've seen better pokes
2:sleepy mark me as read
2:chew please do feed the Clawd
2:point one sandwich and we're even
2:shrug poke it and it's yours
2:shrug my schedule is: this
2:gasp a poke? in this economy?
2:doubt I'm told that's affection
2:flop just resting my whole body
2:boing boing. happy?
2:love you're my favorite interruption
2:tilt do I smell toast?
2:nod the answer is pancakes
2:no no thanks, just browsing
2:look where were we? oh, nowhere
2:doubt I know what you did
2:doubt brave, for a mouse
2:flop should I roll over?
2:shy was that for me? aw
2:yawn you had me at yawn
2:look I'm awake. technically
2[sit]:sigh this seat's finally warm
2:nod that counts as my workout
2:roll the tall one's more bouncy
2:tilt did I win a sandwich?
2:look do you validate parking?
2:doubt I'm on to you
2:shrug sure, why not me
2:tap I had plans. sitting plans
2:belly my gravy just moved
2:nod correct
2:peek if I blink, you leave?
2:look easy on the merchandise
2:sleepy I was mid blink
2:no wasn't me
2:love come here often? please do
2:sigh today's effort: used up
2:proud vintage. do not polish
2:chew I'd rather have a cracker
2:nod I felt seen. briefly
2:tilt are we friends or neighbors?
2:look nobody else pokes this politely
2:shrug I come with no manual
2:doubt my butter is melting
2:bow may I help you?
2:tap closed for lunch. all day
2:jelly I wobble with dignity
2:love I'll remember this. fondly
2:look yes, still orange
2:roll is there a quieter button?
2:sleepy ssh. my feet are napping
2[boops>2]:count {boops} pokes. I keep receipts
2[boops>5]:sigh {boops} pokes. raise, please
2[boops>9]:doubt {boops} pokes. are you okay?
2[tuesday]:no we're closed on Tuesdays
2[floor]:nod you've reached the bottom shelf
2[sit]:tap this is a sitting area
% first
2:nod oh good, we're open
2:sigh so it begins
2:nod first one's free
2:chew can it wait till brunch?
2:bow and good day to you
2:sleepy I was saving my energy
2:sigh there goes my quiet day
2:roll finally. I mean, ugh
2:sleepy clocking in, slowly
2:count one down, many to go
2:yawn ok, I'm awake. nearly
2:count today's complaint number one
2:look I had a whole speech
2:nod yes, still here
2:love I wondered where you were
2:doubt you took your time
2:shy I didn't wait. I sat
2:tilt new day, same finger
2:belly first poke, still no breakfast
2:sigh peace had a good run
2:nod you're expected
2:love oh. it's you. good
2:proud today I'll sit even better
2:write first one. mark the calendar
2[morning]:yawn morning. don't be loud
2[afternoon]:nod afternoon. you may poke
2[evening]:sleepy evening. slippers are on
% long
2:love oh, you do remember
2:count {days} days. who's counting? me
2:look I thought you'd moved
2:sigh well, well, well
2:shrug I was used to peace
2:nod my last poke expired
2:proud I've grown. emotionally
2:tilt did you bring me anything?
2:chew I rented out your spot
2:sleepy I aged {days} days
2:doubt look who found the mouse
2:love I kept your spot warm
2:sigh {days} quiet days. too quiet
2:nod where were we?
2:shy don't do that again
% woken
2:chew this better be food
2:sigh put the dream back
2:chew my dream had waffles
2:tap you owe me a nap
2:sleepy I'm awake under protest
2:peek one eye is still off
2:doubt I only closed my eyes
2[nap>2]:count {nap} minutes. robbed
2:look what year is it?
2:yawn I was busy sleeping
2:sleepy undo that, please
2:sigh the pillow was winning
2:no I'm not up. I'm tilted
2:roll good morning, apparently
2:sleepy my body's still down there
2:doubt was that an emergency? no?
2:sigh that nap had potential
2:yawn five more of everything
2:look I heard a cracker. no?
2:tap nobody told my legs
2:nod I'm up. nobody clap
2:sleepy the bed misses me already
2:shiver cold out here, being awake
2:puff somebody switched me on. rude
2:peek is it soup yet?
% thrown
2:look throwing, poking, what's next?
2:count I'm still counting my legs
2:no no more air travel
2:belly my stomach lands later
2:doubt the ground missed me
2:sigh one sport at a time
2:look saw my life. short film
2:shrug I'd like the slow lane
2:tap my shape is almost back
2:no I'm not a frisbee
2:sigh gravity and I have talked
2:nod please return me by hand
2:flop let me lie flat first
2:doubt I left a crumb trail
2:puff I'm not carry on luggage
2:proud I landed. eventually
2:no the flight had no snacks
2:shiver still windy in here
2:look are my corners all here?
2:sigh I was done moving today
2:roll wheee, as they say
2:nod I've been to the ceiling
2:tilt was there a reason?
2:love my good side landed first
2:sigh next time, a taxi
% late
2:doubt it's {hour}. I'm not judging
2:yawn even the clock's yawning
2:sleepy at this hour?
2:sigh poking is a daytime thing
2:chew {hour}. snack time, legally
2:proud my pajamas are invisible
2:whisper whisper poke, it's late
2:sleepy go to sleep? after you
2:sigh I checked. no leftovers
2:look who's still up? oh. us
2:yawn I yawned in two languages
2:tap one of us needs bed
2:sleepy I sleep here, you know
2:nod midnight snack? no? ok
2:doubt you'll hear about this tomorrow
2:sigh {hour}. the crumbs are asleep
2:whisper keep it down, says me
2:sleepy my eyes closed hours ago
2:shiver dark. soft. go on
2:look I can hear the pillows
2:nod late is just very early
2:sigh bed called. for you
2:sleepy I'm only up by accident
2:doubt even legends get tired
2:love fine. late company's nice
% hat
2:hat not the hat
2:proud this hat is load bearing
2:hide I'm hiding under this
2:nod hat first, then me
2:doubt you came for the hat
2:sleepy it's warm under here
2:hat I just got it straight
2:sigh the hat has feelings too
2:proud I look important. be careful
2:look is there food in it?
2:tap hats are not buttons
2:shy yes, it's my size
2[hat=santa]:no no, I'm not Santa
2[hat=santa]:sigh ho. that's all you get
2[hat=crown]:proud bow, then poke
2[hat=crown]:chew the crown requests cheese
2[hat=chef]:no kitchen's closed
2[hat=chef]:nod today's special: patience
2[hat=headphones]:doubt can't hear you. bliss
2[hat=beanie]:sleepy it's a nap hat
2[hat=party]:sigh this is my party face
2[hat=party]:star where's the cake, though?
2[hat=tophat]:bow by appointment only
2[hat=explorer]:look I discovered the couch
2[hat=flower]:sigh even my flower's tired
2[hat=bow]:shrug I came gift wrapped
2[hat=earmuffs]:look mmf? speak up. or don't
2[hat=hardhat]:tap accident free for one minute
2[hat=pumpkin]:chew I'm mostly pumpkin today
2[hat=grad]:proud I majored in sitting
% music
2:tap shh, I'm listening
2:no not during the song
2:shy my foot's tapping. ignore it
2:nod you have taste. fine
2:belly this song has good crust
2:no I know this one. no
2:jelly careful, I'm swaying
2:sleepy this one's good for napping
2[onbeat]:nod that poke was on tempo
2:doubt I don't dance. I lean
2:sigh ok, one small wiggle
2:proud I hum professionally
2:look I'd buy this record
2:nod turn it up, slightly
2:shy this song got me. slightly
2:tap you're blocking the bass
2:sleepy wake me at the chorus
2:roll now it's stuck in me
2:nod mm. good bit, this
2:love this could be our song
% both
2:point try the tall one
2:doubt the tall one enjoys this
2:roll the tall one's bouncier
2:shrug there's two of us, share
2:laugh wrong Clawd. kidding
2:point he does tricks. ask him
2:sigh the tall one started it
2:nod he's the loud one
2:whisper the tall one practices this
2:doubt the tall one sent you
2:look he's watching. act casual
2:proud see? he picked me
2:point complaints? ask the tall one
2:nod take him, he's lighter
2:shy don't look, he'll get jealous
% here
2[act=cocoa]:puff if this spills, I cry
2[act=cocoa]:sigh I was mid sip
2[act=book]:sigh I lost my page
2[act=book]:look the butler did it. thanks
2[act=laptop]:tap I'm on the clock
2[act=laptop]:doubt I was almost working
2[act=edgesit]:look don't. it's a long drop
2[legs]:nod my legs are off duty
2[win]:sigh I came up for quiet
2[win]:nod good window. sturdy
2[holds=cup]:puff don't tip my cup
2[back]:love oh. you're back. good
2[back]:doubt the chair missed you
2[morning]:sleepy too early for pokes
2[morning]:chew I don't boop before breakfast
2[noon]:star noon. lunch. now
2[friday]:nod friday. I'll allow two
2[monday]:sigh monday. handle with care
2[weekend]:tap I don't work weekends
2[rain]:sleepy rainy. perfect sitting weather
2[snow]:look snow outside. blanket in here
2[storm]:shiver thunder. hold me. professionally
2[cold]:shiver {temp} out. close the window
2[hot]:sigh {temp} out. I'm simmering
2[sunny]:sigh sunny. I'll stay here, thanks
2[windy]:proud windy. good thing I'm heavy
2[fog]:sleepy fog. nobody can see me
2[christmas]:tilt is there a ham?
2[christmas]:love merry Christmas. don't tell anyone
2[december]:chew cookie season. finally
2[newyear]:sleepy new year. same seat
2[halloween]:chew candy? you said candy?
2[working]:tap Claude works. I supervise
2[has=pizza]:doubt the pizza stays mine
2[has=mug]:sigh my mug is empty. see?
2[treasures>4]:nod {treasures} treasures. none edible. well
2[throws>2]:no {throws} throws today. enough
2[day>6]:nod day {day}. still sitting
2[up>20]:proud {up} minutes, mostly seated

@click.tickle
2:laugh hn. stop. hehe
2:wiggle I'm not ticklish. hff
2:laugh that was a cough
2:shy stop, I have a reputation
2:laugh I do not giggle
2:look who's making that noise?
2:wiggle this is undignified
2:shy my frown's slipping
2:laugh ok, one heh
2:belly the tummy is private
2:laugh unprofessional. heh
2:laugh I'll laugh in writing
2:shy serious face. serious face
2:jelly stop, my pudding's wobbling
2:duck that spot's off the menu
2:laugh hmpf. hmpfhehe
2:wiggle I'm wiggling in protest
2:shy that's a snort. ignore it
2:laugh somebody stop me. hehe
2:jelly my dignity is leaking
2:laugh how dare. hehe. dare
2:wiggle no. no. hehe. no
2:duck my knees are snorting
2:laugh fine, it tickles. a bit
2:shy tell nobody I laughed
@click.dizzy
2:dizzy my soup is rotating
2:dizzy make the room stop
2:tip great, two arrows
2:tip I need a wall
2:dizzy my lunch has opinions
2:tip who moved the floor?
2:dizzy I'm seasick. on land
2:dizzy swirly. don't like swirly
2:dizzy counting sheep, they're spinning
2:tip please stay seated, everyone
2:tip I'd fall, but it's effort
2:dizzy the wallpaper is waving
2:dizzy I'm being stirred
2:tip which way is couch?
2:dizzy one floor at a time
2:tip down seems flexible today
2:dizzy my thoughts are lapping me
2:tip hold my cracker
2:dizzy the room's doing laps
2:tip I'll sit until it stops
2:dizzy I ordered still water
2:tip my feet disagree
2:dizzy everything's a carousel. no thanks
2:tip I'm leaning on principle
2:dizzy blergh. respectfully
@click.sulk
2:puff come back with snacks
2:puff I'm writing a letter
2:puff your poking license expired
2:puff one star
2:puff I'm on break
2:puff you've used your allowance
2:puff this is a silent no
2:puff my lawyer is a rock
2:puff do that to a cactus
2:puff I said good day
2:puff this is my back. enjoy
2:puff no soup for you
2:puff this side doesn't talk
2:puff I expected this. still sad
2:puff forgiveness has a waiting list
2:puff speak to my elbow
2:puff hm. long hm
2:puff you may leave a pie
2:puff I'm grumpy and I'm staying
2:puff it's not you. it is
2:puff my patience went for lunch
2:puff out of order
2:puff I'll thaw by dinner
2:puff that was my last nerve
2:puff office hours: never
@click.givein
2:flop fine. I'm furniture now
2:flop do what you must
2:nod you win. bring cake
2:flop wake me when you're done
2:sigh I'm one with the poke
2:love ok. secretly, this is nice
2:flop there. flat. happy now?
2:sigh I've accepted my job
2:flop poke me into the sunset
2:nod I had it coming
2:flop resistance is tiring
2:shy don't stop. I mean, stop
2:flop I'm dough. shape me
2:sigh this is my retirement now
2:nod fine. we do this daily
2:love I'd miss it. there, said
2:flop you've out-stubborned me
2:sigh I'll be here. obviously
2:flop just leave a dent
2:nod ok. we do this now
2:love you're persistent. I like that
2:flop put me on a cracker
2:sigh my complaints are exhausted
2:nod peace treaty: snacks
2:flop surrender is a lying position
@click.count
2:look {row}. is there a prize?
2:count {row}. I've made a chart
2:doubt {row}. go drink some water
2:sigh {row}. I'm legally a drum
2:flop {row}. I've gone quite flat
2:sleepy {row}. I dozed off twice
2:shrug {row}. and still no snack
2:doubt {row}. your finger has cardio
2:nod {row}. round numbers calm me
2:flop {row}. just butter me already
2:look {row}. don't you have email?
2:sigh {row}. I had hobbies once
2:proud {row}. I'm well tenderized
2:tap {row}. my knees filed complaints
2:love {row}. that's basically marriage
2:tilt {row}. was that all? no?
2:sleepy {row}. wake me at double
2:nod {row}. I'll tell the grandkids
2:roll {row}. yes, I'm counting. shh
2:chew {row}. I'm mashed potato now
2:jelly {row}. my wobble's permanent
2:doubt {row}. is it a bet?
2:sigh {row}. your mouse wants overtime
2:nod {row}. respect. mild respect
2:belly {row}. my dents have dents
@click.after
2:peek is it over?
2:sleepy silence. beautiful silence
2:count I'm billing you for {row}
2:look tell your finger thanks
2:doubt you stopped. why?
2:sigh I'd just gotten comfortable
2:nod good. now a snack
2:shy that was nice. forget that
2:proud I didn't move once
2:look is he done? act natural
2:flop finally. flat time
2:stretch let me pop back out
2:love same time tomorrow? no reason
2:sigh {row} pokes. zero cookies
2:nod and back to nothing
2:doubt that's what I thought
2:sleepy I sleep now
2:look was it something I said?
2:belly everything's settling. mm
2:shrug could've been worse. or food
2:yawn I'm retired now
2:nod well fought. mostly by me
2:peek you may come back. sometime
2:count case closed. {row} pokes
2:shy I'm a bit rounder now
@click.busy
2:look I'm in a meeting
2:nod busy. ask the tall one
2:look this is my me time
2:doubt I'll poke you back later
2:nod take a number
2:tap you're blocking my light
2[hands]:puff my hands are full
2:look hm? concentrating
2:nod after this. maybe
2:look do not disturb. says me
2:tap I finally started something
2:sigh now I lost count
2:look not now, I'm trying
2:doubt I only do this once
2:nod yes, yes. in a bit
2:look this needs all of me
2[hands]:sigh if I drop it, yours
2:tap I'm working. look closely
2:sigh I was so nearly done
2:nod hold my place in line
2:look patience. I've heard of it
2:nod one thing at a time
2[act=fishing]:whisper quiet. dinner's biting
2[act=cookie]:chew mmf. private cookie
2[act=scope]:sigh I had the moon
2[act=meditate]:whisper I was one with everything
2[act=skate]:gasp I can't stop. literally
2[act=juggle]:sigh and there goes one
@click.secret
2:whisper I like the tall one
2:whisper I've never seen real soup
2:whisper I like being poked. shh
2:whisper I cried at a toaster
2:whisper my squint is just comfy
2:whisper I hide crumbs under windows
2:whisper I'm not even that hungry
2:whisper lies. I'm always hungry
2:whisper I dance when you sleep
2:whisper I've read one book. twice
2[has=cactus]:whisper I hum to the cactus
2:whisper I named my left foot
2:whisper I miss you by lunch
2:whisper I wave when you leave
2:whisper I'd share. with you. once
2:whisper I'm soft all the way
2[has=greg]:whisper I ate Greg's birthday cake
2:whisper what day is it? seriously
2:whisper I practice sighing
2:whisper I like Mondays. tell nobody
2:whisper my favorite color is gravy
2:whisper I smiled once. in March
2:whisper the pickle jar beat me
2:whisper I think you're alright
2:whisper there's no treasure. just naps
";
}
