// The long talks: the two of them sit side by side and talk for some minutes about one thing that goes somewhere and ends.
// 1 = the tall-eyed one, 2 = the squinty one.
//   @@talk:name [checks]     1:nod words      2:laugh = only the movement      ~ = a few quiet seconds      ~~ = a long silence
// The silences belong to the jokes: a "~~" is where the band is broken up, the court is asleep or the movie is being filmed.
// Every line can be read by itself by somebody who only looks up for a moment. Nothing about the owner that is not always true.
// Hello and goodbye are not in here: they are in the groups talk.hi and talk.bye (clawd_pet_talks1.cs).
static partial class Voice {
  // ---------- jobs, shows and other big plans ----------
  const string TALK1 = @"
@@talk:shop
1:star we should open a shop
2:tilt what would we sell?
1:proud everything!
2:doubt we have one cracker
1:nod then we sell one cracker
~
1:bow welcome to the shop, dear customer
2:look what do you have?
1:point one cracker. lightly dusted
2:chew how much?
1:think one compliment
2:sigh pricey
~
2:nod you have a very even number of feet
1:love SOLD!
2:proud now it's my cracker
~
2:nod welcome to my shop
1:look what does a cracker cost here?
2:think ten minutes of quiet
1:gasp nobody has that kind of money!
2:nod it's a luxury cracker
~
1:whisper would you take half a minute?
2:nod deal
~~
1:shout DONE! one cracker, please!
2:doubt that was almost half a minute
1:nod then I'll take almost a cracker
~
1:count how much did we make today?
2:think one compliment and some quiet
1:star on the first day!
2:nod we should've started years ago
~
1:tilt so who has the cracker now?
2:look you do
1:no I sold it to you
2:look and I sold it back
~
1:gasp so we sold everything and have nothing?
2:nod now we're a real company

@@talk:court
2:knock knock knock knock. court is in session
1:gasp what did I do?
2:nod you yelled before breakfast
1:look who says that?
2:sigh everybody with a pillow
~
2:nod how do you plead?
1:shout LOUDLY!
2:sigh that doesn't help you
~
1:proud I call a witness! my left front foot!
2:doubt what did your foot see?
1:nod nothing. it was asleep
2:look it slept through the yelling?
1:star so it can't have been that loud!
~
2:think hm. that's actually good
1:bow thank you, your honor
~
2:look why did you yell?
1:shy the sun came up
2:doubt it does that every day
1:star I KNOW!
~
2:nod the court needs to think
~~
1:whisper is the court done thinking?
2:sleepy the court fell asleep
~
2:knock knock knock knock. guilty
1:hide what do I get?
2:think one minute of sitting still
1:gasp a WHOLE minute?
2:nod the court will sit with you
~~
1:whisper is it over?
2:whisper almost
~
1:love nicest punishment I ever got
2:shy don't tell the criminals
~
1:look the sun's coming up again tomorrow
2:sigh I know. see you in court

@@talk:band
1:star we should start a band
2:doubt what would I have to do?
1:look play something
2:nod I'll take the triangle
1:tilt how often?
2:count once. near the end
~
1:think we need a name
2:chew The Warm Rolls
1:flex Thunder Feet!
2:nod The Warm Thunder Feet
1:star that's a real band name!
~
1:count first song! one, two, three, four
1:wiggle oh, I'm orange. yeah, I'm orange
~
1:look that was your part
2:nod I'm waiting for the end
1:point this is the end
2:tap ding
1:shout WE'RE FAMOUS!
~
2:sigh fame changed you
1:gasp me? when?
2:nod just now. you yelled
1:puff and you never practice!
2:doubt it's a triangle
~
1:puff the band is over!
2:nod fine
~~
1:sigh I'm a solo artist now
2:tilt how's that going?
1:shy my songs are missing a ding
~
2:look I kept the triangle, you know
1:whisper reunion tour?
2:nod one night only
1:wiggle oh, I'm orange. yeah, I'm orange
2:tap ding
~
1:love they'll write books about us
2:nod thin ones

@@talk:news
1:bow good day, this is the Clawd News
2:look since when?
1:nod since now. you're on it too
2:sigh what do I have to do?
1:nod sit there and look serious
2:proud my two best things
~
1:write top story: today happened
2:nod experts agree
1:write in sports, nobody ran
2:love finally, good news
~
1:look now the traffic
2:nod one arrow, no delays
1:tilt and the weather?
2:look rectangles in the north
2:nod later, a chance of popups
1:shiver stay safe out there, everybody
~
1:proud our guest today: an expert on sitting
2:look who?
1:whisper you
2:nod good to be here
1:look what's the secret of good sitting?
2:think you start by not standing
1:write powerful. more after the break
~~
2:sigh the break is the best part of the news
1:whisper we're back on!
~
1:gasp breaking news!
2:look what happened?
1:shrug nobody knows. that's why it's breaking
2:belly my stomach has a statement
1:point we go live to the stomach
~
2:nod it says: no comment
1:write strong words
~
1:bow that was the Clawd News
2:nod nothing happened
1:proud and we were there

@@talk:election
1:think we need a president
2:tilt of what?
1:proud of us
2:doubt that's two people
1:nod small country. big plans
~
1:nod first the speeches, then we vote
2:sigh do I have to stand up?
1:no the law says you can sit
2:nod I like this country
~
1:shout DEAR PEOPLE!
2:look it's just me
1:flex vote for me and everybody gets taller!
2:doubt how?
1:shrug I'll explain when I'm president
~
1:look your turn
2:nod vote for me and nothing changes
~
1:look that was a strong speech
2:nod I worked on it just now
~
1:write time to vote. no peeking
~~
1:count let's see. one vote for you
2:nod and one vote for you
~
1:tilt wait. you voted for me?
2:shrug I don't want the job
2:look hold on. you voted for ME?
1:shy your speech was so good
~
1:gasp then it's a tie!
2:sigh so who's president?
1:think we take turns. I do the days
2:tilt and me?
1:nod you do the naps
2:proud a big responsibility
~
1:salute what are your orders, Mister President?
2:sleepy everybody stays seated
@@talk:restaurant
2:bow welcome. a table for one?
1:star yes, please! what's good here?
2:nod the chairs
1:tilt and to eat?
2:count toast. warm toast. toast from yesterday
~
1:look what's the soup of the day?
2:nod toast
1:tilt how is toast a soup?
2:nod we leave it in the rain
~
1:proud I'll have the warm toast
2:write good choice. we're out
1:gasp already?
2:chew I have to taste everything. it's the law
~
1:look so what do you have left?
2:think the smell
1:nod then I'll take the smell
2:write small or large?
1:star large!
~~
1:tilt is my smell coming?
2:look you already had it
1:think hm. very light
~
1:nod may I speak to the cook?
2:nod one moment
2:back
2:bow hello, I'm the cook
1:gasp you look just like the waiter!
2:proud I've heard he's handsome
~
1:love best smell I ever ate
2:shy I'll tell the toast
~
2:write that's two crumbs, please
1:hide I left my crumbs at home
2:sigh then you'll have to do the dishes
1:look what dishes?
2:nod fast work. we're even

@@talk:insurance
2:nod do you have insurance?
1:tilt against what?
2:look gravity
1:gasp you can DO that?
2:nod one sandwich a month
~
1:look what do I get for my sandwich?
2:nod when you fall, I say ouch
1:tilt you say it?
2:nod so you don't have to
1:star that's amazing
~
2:count I also do popups and sudden mornings
1:shiver sudden mornings?
2:sigh they come out of nowhere
~
1:look what's this tiny line down here?
2:doubt you weren't supposed to see that
1:peek it says: no hopping
2:nod hopping is how it starts
1:flail hopping is my whole life!
2:sigh then it's two sandwiches
~
1:tilt what if a window closes on me?
2:think are you in it or on it?
1:shrug both
2:nod then we pay half
~
1:star where do I sign?
2:point here, here and here
1:write
2:nod the third one was for a toaster
~
1:look so now I'm safe?
2:no nobody's safe
1:hide
2:nod but you're insured
~~
1:tip
2:nod ouch
1:star IT WORKS!

@@talk:interview
1:write welcome. please take a seat
2:look I'm in it
1:write comes prepared. very good
~
1:nod you're here about the best friend job
2:doubt am I?
1:write tell me about your experience
2:think I've known you this whole time
1:look and you're still here. impressive
~
1:nod what are your strengths?
2:nod sitting
1:write and your weaknesses?
2:think getting up
1:nod honest. I like that
~
1:tilt where do you see yourself in five years?
2:nod here
1:write and in ten?
2:shrug slightly more to the left
~
1:look how do you handle pressure?
2:sigh I lean on it
1:write he leans on it
~
1:nod do you have any questions for us?
2:chew is there lunch?
1:nod there's always lunch
2:nod then I've heard enough
~
1:write thank you. we'll let you know
~~
2:look did I get it?
1:shy there was one other candidate
2:doubt who?
1:nod a lamp. very calm. great posture
2:sigh lamps are good
~~
1:proud congratulations! the job is yours!
2:shy what does it pay?
1:star me! every day!
2:sigh I'll take it anyway
";

  // ---------- strange things that happened ----------
  const string TALK2 = @"
@@talk:kevin
1:bow I'd like you to meet Kevin
2:look who's Kevin?
1:proud my invisible friend
2:doubt where is he?
1:nod right between us
~
2:sigh hello, Kevin
1:love Kevin says hello back
2:tilt what does Kevin do?
1:nod he's a cloud dentist
2:look clouds have teeth?
1:shrug not since Kevin
~
1:star Kevin thinks we should hop more
2:doubt does he?
~
2:nod that's not what he just told me
1:gasp he talked to you?
2:nod he says sitting is better
1:look KEVIN?!
~
2:chew Kevin likes soup, too
1:puff he never told me that!
2:shrug did you ever ask?
~
2:laugh good one, Kevin
1:tilt what did Kevin say?
2:nod you had to be there
1:flail I WAS THERE!
~~
1:sigh he was my friend first
2:look Kevin says you're still his favorite
1:star really?
2:nod he says you're the loud kind of nice
1:shy oh, Kevin
~
1:look wait. where's he going?
2:nod he's got a cloud at three
1:wave bye, Kevin!
~
2:sigh good guy
1:nod you'd never know he's invisible

@@talk:hopped
2:sigh I have to tell you something
1:gasp are you sick?
2:no no
1:hide are you moving away?
2:no no
1:shiver is it about soup?
2:sigh it's not about soup
1:gasp now I'm really worried
~
2:shy it happened when I was alone
1:look what happened to you?
~~
2:whisper I hopped
1:freeze
~
1:tilt you what?
2:shy I hopped. once
1:star ON PURPOSE?
2:sigh please don't yell it
~
1:bounce how high?
2:think you could've slid a cracker under me
1:love that's a real hop!
2:doubt a thin cracker
~
1:look how did it feel?
2:sigh drafty
1:nod that's the wind of freedom
2:belly and then my lunch landed after me
~
1:star will you hop again?
2:nod maybe. I'm still resting
1:tilt since when?
2:look since the hop
~
2:doubt you can't tell anybody
1:salute I won't tell a soul
~~
1:shout SQUINTY HOPPED!
2:sigh there it is
1:shy sorry. I'm just so proud
~
2:shy how proud?
1:love very
2:nod fine. tell them it was a thick cracker

@@talk:future
1:whisper don't panic. I'm from the future
2:doubt which future?
1:proud the one in five minutes
2:tilt what's it like there?
1:nod a lot like this, but later
~
2:chew does the future have snacks?
1:shy it did. you ate them
2:love how were they?
1:nod you said: worth it
2:nod that does sound like me
~
2:doubt prove it. what do I say next?
1:nod you say: hm
2:look hm
1:star SEE?
~
1:nod next comes a long silence
~~
1:proud told you
2:roll you just stopped talking
1:nod that's how the future works
~
2:look am I sitting in the future?
1:love like a champion
2:nod good. no surprises
~
1:look you're about to yawn, by the way
2:doubt I am not
~
2:yawn
1:laugh
2:sigh I was going to do that anyway
1:nod I know. I was there
~
1:gasp oh! we're almost there
2:look almost where?
1:nod at the minute I came from
2:tilt and what happens after that?
1:shy no idea. I've never been there
~
2:nod nobody has
~~
1:whisper this is it. a brand new minute
2:chew tastes like the last one
1:love good. I liked the last one

@@talk:dream
2:sigh I had a dream
1:star tell me everything!
2:nod I was a croissant
1:look did it hurt?
2:no it was buttery
~
1:tilt what does a croissant do all day?
2:nod lies there. flakes a bit
1:nod so you were yourself
2:sigh but crispier
~
2:look then I saw a little blue door
1:gasp where does it lead?
2:shrug I woke up
~~
1:flail you can't wake up THERE!
2:shrug it was morning
1:puff go back and look!
2:doubt dreams don't work like that
1:look did you ever try?
~
2:sigh fine
2:sleepy
~~
1:whisper are you a croissant yet?
2:whisper yes. shh
~
1:whisper do you see the blue door?
2:whisper I see it
1:gasp OPEN IT!
~~
2:whisper it's open
1:flail WHAT'S IN THERE?
~
2:look you
1:gasp me?
2:nod you, asking what's behind the door
~
1:freeze
~
1:whisper was I also a croissant?
2:nod a loud one

@@talk:crumbs
2:doubt somebody ate my crumbs
1:gasp a crime!
2:count I had seven. now I have three
1:write I'll take the case
~
1:look when did you last see your crumbs?
2:think before my nap
1:write and after your nap?
2:nod fewer crumbs
~
1:nod do you have any enemies?
2:doubt pigeons
1:look any friends?
2:look you
1:write everybody's a suspect
~
1:tilt did you hear anything?
2:think chewing
1:gasp was it close?
2:nod very close
~
1:write what did the thief look like?
2:shrug my eyes were closed
1:look the whole time?
2:nod it's how I nap
~~
1:whisper I think I know who did it
2:whisper is he still here?
1:whisper he never left
2:hide
~
1:point you eat in your sleep!
2:gasp ME?
1:nod it's always the one you trust most
~
2:sigh I was such a good sleeper
1:look so, do we lock you up?
2:think is there a bed?
1:nod probably
2:nod then I forgive me
~
1:love case closed!
2:chew
1:look what are you eating?
2:look the evidence

@@talk:spy
1:whisper I'm a secret agent
2:look is that a secret?
1:gasp yes! don't tell anybody!
2:nod sure
~
1:whisper my code name is Orange Shadow
2:doubt subtle
1:look you need a code name, too
2:nod Gary
1:tilt that's just a name
2:nod nobody suspects a Gary
~
1:whisper now we need a secret signal
2:sleepy
1:star was that the signal?
2:no I was just tired
~
1:tilt then how will I know the real one?
2:nod I'll look more tired
~
1:whisper our mission: watch the arrow
2:look what's it up to?
1:whisper it points at things
2:gasp all day?
1:nod and nobody ever asked why
~~
1:look you're very calm for a new spy
2:shrug I'm just sitting here
1:think sitting. snacking. nobody notices you
2:nod nobody
~
1:gasp how long have you been a spy?
2:look what spy?
1:star oh, you're GOOD
2:sleepy
1:whisper THE SIGNAL!
~~
1:whisper Gary?
2:look never heard of him
@@talk:quietgame
1:star let's play the quiet game
2:love finally, a game I like
1:nod whoever talks first loses
2:nod go
~
1:proud I'm so good at this
2:sigh you lost
1:gasp that was the warmup!
~
1:nod ok. this time for real
~
1:whisper does whispering count?
2:nod yes
1:puff you could've said that earlier
~
1:nod ok. quiet starts now. now. NOW!
~~
1:shout DID YOU HEAR HOW QUIET I WAS?
2:sigh I did. until just now
~
1:think what if I only think out loud?
2:doubt that's called talking
1:count so I lost three times
2:nod four. you counted
~
2:look here's a trick. count to ten in your head
1:star there's room in there?
2:nod plenty
~
1:shout TEN!
2:sigh so close
~
1:puff I bet you can't lose even once
2:shrug why would I want to lose?
1:shy so I can win
~~
2:sigh cheese
1:gasp you talked!
1:bounce I WON! I WON!
2:nod congratulations
~
1:love did you lose on purpose?
2:shy no. I just like saying cheese

@@talk:prince
1:star I got an email from a prince!
2:doubt what does he want?
1:love to give me nine million!
2:look nine million what?
1:think he doesn't say
2:nod careful. could be ducks
~
1:nod he only needs one thing from me
2:sigh here it comes
1:shy my crumbs, for the shipping
2:no no
1:flail but he's a PRINCE!
~
2:look what does he call you?
1:nod dear sir or madam
2:nod so he really knows you
~
1:shiver and it's urgent!
2:tilt since when?
1:count since nine emails ago
~
2:think ask him for a picture
1:write dear prince. picture, please
~~
1:look he sent a picture of a castle
2:look is he in it?
1:nod he says he's behind it
~
2:nod write back. say we're princes, too
1:gasp are we?
2:nod today we are
~
2:nod say we have TEN million for him
1:star do we?
2:nod he only has to send his crumbs
1:write for the shipping!
2:nod now you've got it
~~
1:gasp HE SENT A CRUMB!
2:look really?
1:nod with a note: please hurry
~
2:chew hm. good crumb
1:love so he was a real prince
2:nod must have been. you can taste it
";

  // ---------- would you, could you, what if ----------
  const string TALK3 = @"
@@talk:mustache
1:think I'd look good with a mustache
2:look how big?
1:proud so big it needs its own chair
2:nod now you're talking
~
1:star I'd look mysterious!
2:doubt you'd look like a broom with plans
1:nod a mysterious broom
~
1:count I'd comb it every morning
2:tilt do you have a comb?
1:shrug first the mustache
~
2:chew a mustache would catch crumbs
1:gasp I never thought of that!
2:nod I thought of nothing else
~
2:shy I want a mustache, too
1:tilt can we afford two?
2:think we could share one
1:star one mustache for both of us!
~
1:tilt where does it sleep?
2:nod under a small blanket
1:look and in summer?
2:think just the comb
~
1:look what if somebody knocks?
2:nod whoever opens wears the mustache
1:bow good day. we are the mustache
2:laugh
~
1:shy what if it likes you better?
2:nod mustaches don't pick favorites
~~
1:sigh I miss our mustache already
2:look we never had one
1:nod that's how good it was
@@talk:island
1:tilt lonely island, three things. go
2:nod a chair
1:count one
2:nod a second chair
1:count two. who's that one for?
2:shrug guests
~
1:look and the third thing?
2:think you
1:love really?
2:nod somebody has to get the coconuts
~
1:star I'd build us a raft!
2:tilt out of what?
1:look the chair
2:no no
1:tilt the second chair?
2:doubt what would the guests sit on?
~
1:think we'd need a big fire
2:chew and something to toast on it
1:look so a ship can see us!
2:sigh I hope not. then we'd have to wave
~
1:write day one: found a beach
2:nod day two: beach still there
1:write day three: I talk to a coconut
2:tilt what does the coconut say?
1:nod it's more of a listener
~~
1:shout A SHIP!
2:gasp WHERE?
1:point in the story
2:sigh my heart. I almost stood up
~
1:tilt do we get on the ship?
2:think what do they serve?
1:nod fish
2:look and on the island?
1:count coconut. then more coconut
2:sigh get the ship
~
1:wave goodbye, second chair!
2:sigh it never had a single guest

@@talk:heroes
1:flex if I were a superhero, I'd fly
2:tilt where to?
1:point up!
2:look and then?
1:shrug down. that part's free
~
1:tilt what would your power be?
2:nod sitting so hard that nobody can move me
1:star I'd call you Captain Sofa!
2:proud hm. yes
~
1:think do heroes need capes?
2:tilt can I sit on mine?
1:nod I guess so
2:nod then yes. a thick one
~
1:think every hero needs an enemy
2:nod Monday
1:no somebody we can fight!
2:doubt the popup
1:gasp the popup! it comes out of nowhere!
2:puff it asks about cookies and brings none
1:shiver pure evil
~~
1:freeze hold on. somebody needs us!
2:look can they wait?
1:tilt until when?
2:think after lunch
1:look heroes don't eat lunch
2:gasp then who does?
~
1:nod here's the plan. I fly there
2:nod and I sit on the desktop
1:star so nobody can steal it!
2:nod it takes two
~~
1:bow the city thanks us
2:tilt what did we do?
1:look nobody stole the desktop
2:nod you're right. still here
1:salute another day saved!
~
1:tilt and if evil comes back?
2:sleepy tell it the seat's taken
@@talk:house
1:write let's design our dream house
2:nod start with the kitchen
1:write one kitchen
2:nod and a second kitchen
1:tilt what's the second one for?
2:nod in case the first one is far away
~
1:star I want a room just for hopping!
2:look how high?
1:stretch very high
2:nod put a kitchen on top
~
1:write now the bedroom
2:nod no door
1:tilt why no door?
2:sleepy so I can fall in from anywhere
~
1:bounce and a tower! with a flag!
2:look what's on the flag?
1:proud me, waving
2:nod flags do that
~
1:look what about a garden?
2:nod potatoes
1:look just potatoes?
2:sigh and a chair to look at them
~
1:count three kitchens, one tower, one garden
2:love I'd live in that house
~
1:shy how do we pay for a house?
2:look what does it cost?
1:count all our crumbs for nine hundred years
~~
2:sigh no tower, then
1:sigh no garden
2:gasp not the kitchens!
1:hide even the kitchens
~
1:look we have five crumbs. what does that buy?
2:think the flag
~
1:love I like the flag
2:nod it's a start

@@talk:million
1:tilt what would you do with a million crackers?
2:love sit on them
1:count stacked up, they'd reach the moon!
2:doubt then I'd have to climb for lunch
1:nod ok, we stack them flat
~
1:look where do we keep a million crackers?
2:look under everything
1:gasp what if the pigeons find out?
2:hide pigeons?
1:nod pigeons always find out
~
2:sigh we need a guard
1:salute me!
2:doubt what do you cost?
1:think three crackers a day
2:nod hired
~
1:gasp who guards them while I sleep?
2:sigh a second guard
1:count and somebody to count the crackers
2:look and somebody to watch that guy
~
1:write that's forty people now
2:hide do they all eat lunch?
1:nod every day
~
2:sigh I can't sleep anymore
1:tilt we don't even have them yet
2:nod and already so much worry
~~
1:think what if we only had one cracker?
2:look no pigeons
1:nod no guards
2:sleepy I could sleep again
~
1:tilt do we have one cracker?
2:look no
1:star then we're completely safe!
2:sigh what a relief

@@talk:movie
1:star somebody should make a movie about us
2:look what happens in it?
1:proud adventure!
2:tilt name one
1:think I walk to the left
2:nod gripping
~
1:look who'd play you?
2:think a potato
1:gasp a famous potato?
2:no an honest one
~
1:flex I want explosions!
2:nod I want a scene where I sit
1:tilt how long?
2:nod the second half
~
1:write our movie needs a title
2:nod Two Chairs
1:flex ORANGE THUNDER!
2:think Orange Thunder, Sitting
1:star I'd watch that!
~
1:think every movie needs a sad part
2:sigh the crackers run out
1:hide stop. I'm crying already
~
1:tilt and the last scene?
2:nod two friends, side by side
1:look what do they say?
2:no nothing
~~
1:whisper are we doing it right now?
2:whisper shh. this is the best part
~~
1:bow the end!
2:look there's a part two
1:star what happens in part two?
2:chew lunch

@@talk:diet
2:proud I'm on a diet
1:gasp since when?
2:nod since just now
1:look what are the rules?
2:count no eating between meals
~
1:tilt when's the next meal?
2:nod soon
1:tilt how soon?
2:look very
~
2:think a cracker isn't food, by the way
1:look what is it?
2:nod a small plate
1:tilt and what's on the plate?
2:shrug crumbs. they come with it
~
1:write so crackers are allowed
2:nod you can't be rude to a plate
~
2:sigh how long have I been on this diet?
1:think about two minutes
2:flop it feels like years
~~
2:look is cheese a drink?
1:think if you wait long enough
2:nod and drinks are allowed
~
1:tilt what about pie?
2:nod pie is round. round things roll
1:star so pie is exercise!
2:love you get it
~
1:write is anything not allowed?
2:think salad
1:look why?
2:nod a diet needs rules
~
1:proud I think you're doing great
2:shy I do feel lighter
1:bounce we should celebrate your diet!
2:look how?
1:shy cake?
2:nod best diet I ever had

@@talk:pets
1:star we should get a pet
2:doubt who'd walk it?
1:think one that doesn't need walks
2:nod a cushion
1:no it has to be alive
2:look a warm cushion
~
1:tilt what do pets do all day?
2:count sleep. sit. look around
1:look sounds easy
2:nod eat. make little noises
~
1:count and somebody pets them
2:nod and picks them up
1:laugh and gives them funny names
~~
1:look wait
2:look hm
~
1:count we sit. we sleep. we make little noises
2:whisper somebody pets us
1:gasp are WE the pets?
~~
2:think does anybody feed us?
1:look no. we find our own crumbs
2:sigh then we're roommates
1:nod phew
~
1:gasp do roommates pay rent?
2:nod we pay in cute
1:proud we must be so far ahead
~
2:sigh I wouldn't mind, you know
1:tilt mind what?
2:shy being somebody's pet
~
1:love me neither. good hours
2:nod great seats
~
1:think so we don't need a pet
2:nod I still want the cushion
1:bounce I could be the cushion!
2:doubt you hop
1:whisper I could be a very still cushion
1:freeze
~~
2:love good cushion
";

  // ---------- the big questions, and good night stories ----------
  const string TALK4 = @"
@@talk:sheep[night]
2:sigh I can't sleep
1:star I'll count sheep for you!
2:nod quietly
1:whisper one sheep hops over a fence
2:sleepy mhm
1:whisper two sheep hop over a fence
2:sleepy good. nice and boring
~
1:whisper the third sheep stops
2:look why does it stop?
1:nod it has questions about the fence
~
1:look it asks who built the fence
2:tilt who did build it?
1:whisper a goose named Linda
2:doubt why would a goose build a fence?
1:nod that's exactly what the sheep asks
~
1:whisper sheep four and five get in line
2:nod sensible sheep
1:gasp sheep six doesn't believe in lines!
2:hide oh no
~
2:look does Linda know about sheep six?
1:whisper Linda knows everything
2:shiver
~
1:sleepy so here she comes... with a ladder
2:gasp a ladder? for who?
1:yawn
2:look for WHO?
~
1:sleepy mm. for sheep six
2:gasp Linda's HELPING him?
~~
2:look and then?
~
2:sigh asleep. right at the best part
~~
1:gasp I'm awake! what did I miss?
2:look the ladder! sheep six! Linda!
1:tilt who's Linda?
2:flop

@@talk:newfolder[night]
1:whisper want to hear a scary story?
2:tilt does anybody eat in it?
1:look no
2:shiver already scary. go on
~
1:whisper once there was an empty desktop
2:sigh lovely
1:whisper and in the middle, one folder
2:look what was it called?
1:whisper New Folder
2:nod who named it?
1:shiver nobody
2:hide oh
~
1:whisper the next morning there were two
2:look two what?
1:gasp New Folder, and New Folder (2)!
2:hide no!
~
2:whisper what was inside?
1:whisper they opened the first folder
2:shiver and?
1:whisper another New Folder
~
2:whisper and inside that one?
~
1:shout NEW FOLDER!
2:flail
2:sigh don't DO that
~
2:look how deep does it go?
1:nod nobody ever came back to tell
~~
2:tilt did they at least bring lunch?
1:whisper one sandwich
2:look for how many?
1:whisper four
2:hide stop. that's too scary
~
2:whisper is it a true story?
1:nod look at any desktop
2:sigh I won't sleep tonight
1:hide me neither. I scared myself
~
2:shy we could sit here a bit longer
1:love but only to protect you
2:nod sure. to protect me

@@talk:outside
1:look what do you think #me is?
2:nod a big face with a chair
1:star and hands! I've met the hands
2:sigh warm hands
~
1:whisper I heard he only has two legs
2:gasp two? how does he stay up?
1:shrug practice
2:nod no wonder he sits
~
1:tilt where does #me go when he's gone?
2:nod the fridge
1:look and when he's gone for long?
2:nod a farther fridge
~
1:think do you think somebody clicks on #me?
2:look I hope so
1:nod with soft hands
2:nod and a warning first
~
1:whisper what if his room is a screen, too?
2:look and somebody watches him?
1:gasp and somebody watches THEM?
~~
2:sigh I need to lie down
1:nod you're halfway there
~
1:tilt do you think he's happy?
2:think he has a chair and a fridge
1:nod and us
2:nod and us
~~
1:shy should we tell #me we like him?
2:no don't get mushy
1:look he can read, you know
~
2:shy fine. he's alright
1:love best big face we have
2:look only big face we have
1:nod still

@@talk:claude
1:look what does Claude do all day?
2:nod he answers questions
1:tilt what kind?
2:sigh all of them
1:gasp ALL of them?
~
1:think what if I ask him what's for dinner?
2:nod you get five dinners
2:nod and then a summary of the dinners
~
1:star and if I say the moon is cheese?
2:nod he'd say: great question
1:look it's not a question
2:nod still great
~
2:look tell him two and two is five
1:tilt what would he say?
2:nod you're absolutely right
1:gasp but it's four!
2:nod then he'd say sorry
2:nod and that you're absolutely right
~
1:think does Claude ever get tired?
2:sigh never. I worry about that
1:nod you get tired for both of you
2:proud it's the least I can do
~
1:tilt do you think we're related?
2:look same color
1:think almost the same name
2:nod he got the brains
1:proud and we got the legs
~~
1:tilt what would you ask Claude?
2:think if he's eaten
1:look has he?
2:sigh that's the thing. nobody asks
~
1:shout CLAUDE! DID YOU EAT?
~~
1:look nothing
2:nod he's thinking
1:tilt how long does thinking take?
2:shrug depends how nicely you asked
~
2:love well. now somebody asked
1:proud great question, by the way

@@talk:old
1:tilt what will we be like when we're old?
2:nod like me, but more
1:star I'll hop with a cane!
2:sigh I'll watch with a blanket
~
1:proud I'll tell the young ones stories
2:tilt which stories?
1:flex how I fought a window
2:doubt you leaned on it
1:nod by then it'll be a fight
~
2:nod I'll complain about prices
1:look the price of what?
2:sigh everything. in my day, crumbs were free
1:look crumbs are still free
2:nod enjoy it
~
1:tilt how many naps do old ones take?
2:nod one
1:look only one?
2:love it starts after breakfast
~
1:think will we still be orange?
2:nod a softer orange
1:star like a sunset!
2:look like a carrot that's been through a lot
~
1:tilt what if I forget things?
2:look what things?
1:freeze
~~
1:shy I already forgot
2:nod you'll be great at being old
~~
1:shy will you still sit with me?
2:look where else would I sit?
1:love hm
~
2:nod but speak up. I'll be old
1:shout LIKE THIS?
2:sigh not yet
@@talk:toomuch
1:shy can I ask you something?
2:nod sure
1:look do I talk too much?
~
1:flail because I could talk less
1:count I could do Mondays without talking
1:think or only talk in the mornings
1:tilt or skip every other word
1:look are you mad? you look mad
1:shiver say something!
~~
2:nod I was waiting for a gap
1:hide sorry. the gap is yours
~
2:think there are two kinds of quiet
1:look there are?
2:nod one is when you're thinking
2:sigh that one's short
1:nod very short
~
2:look the other one is when you're not here
1:tilt what's that quiet like?
~~
2:shy too big
~
1:love so I don't talk too much?
2:nod oh, you do
1:look oh
2:nod it's the right amount of too much
~
1:star can I tell you my corner theory again?
2:sigh how many parts was it?
1:count eleven
~
2:nod start with part six
1:gasp that's the best part!
2:shy I know

@@talk:flakes[winter]
1:star no two snowflakes are the same!
2:doubt who checked?
1:look what?
2:tilt who looked at all of them?
~
1:think there must be a guy
2:nod a snowflake guy
1:star with a tiny magnifying glass!
2:nod and cold hands
~
1:nod he holds up a flake. next!
2:look how many a day?
1:count every flake there is
2:sigh does he get a lunch break?
1:shiver it all melts while he eats
~
2:think what if he finds two that match?
1:gasp
2:whisper after all those years
~~
1:whisper he'd look left. he'd look right
2:nod and he'd eat one
1:gasp he'd eat the PROOF?
2:shrug he wants to go home
~
1:sigh now every snowflake makes me sad
2:nod somebody should bring him gloves
1:star we could write him a card!
2:tilt saying what?
1:write dear snowflake guy. good job
~
1:look so is it true or not?
2:tilt is what true?
1:nod that no two are the same
~~
2:look there's two of us
1:count both orange
2:nod and nobody ever mixed us up
1:love then it's true

@@talk:santa[advent]
1:write dear Santa
2:look ask him for a ham
1:no first we say how good we were
2:tilt how good were we?
~
1:think I only yelled when I was happy
2:nod so all day
1:write all... day. good
~
2:nod write that I didn't eat his cookie
1:look did you?
2:sigh write that I'm sorry about his cookie
~
1:star I want a trampoline!
2:doubt for up here?
1:nod a quiet one
2:look no trampoline is quiet with you on it
~
1:look what else do you want?
2:nod a chair
1:tilt you ask for a chair every year
2:sigh I still don't have one
~
1:gasp does Santa know where we live?
2:nod write: big screen. look for orange
~
1:think how does he even get in here?
2:think the printer
1:gasp in color?
2:nod he'd insist
~
1:write last one. what do we want for #me?
~~
2:nod a long lunch
1:write and good sleep
2:shy write it bigger than the ham
~
1:love yours truly, two Clawds
2:look now write P.S.
1:write P.S.
2:nod the ham
";

  // ---------- things you only know when you live on a desktop, and lessons ----------
  const string TALK5 = @"
@@talk:support
1:bounce ring ring
2:sigh Clawd support. what did you break?
1:hide my foot's asleep!
2:nod did you try sitting down and getting up?
1:look that sounds like work
2:nod then your foot is working as designed
~
1:bounce ring ring
2:sigh you again
1:tilt how do I get more snacks?
2:nod that's in the premium plan
1:look and what's in the free plan?
2:count crumbs
~
1:puff I want to talk to your manager!
2:nod he's asleep
1:look all day?
2:proud he's very good at it
~
1:think then I'd like to report a problem
2:nod please hold
~~
1:whisper hello?
2:nod you're number one in line
1:star I've never been number one!
~
2:nod thanks for holding
1:tilt what was I holding?
2:shrug hope, mostly
~
1:love can I rate this call?
2:nod from one to one
1:shout ONE!
2:shy my best day yet
~
1:think who do you call when you need help?
2:sigh nobody. I am the help
1:look you could call me
~~
2:look ring ring
1:gasp Clawd support! what's wrong?
2:shy nothing. just testing
1:love your call is very important to me

@@talk:password
1:write I need a new password
2:nod soup
1:look it has to be eight letters
2:think soupsoup
1:star that's eight! but it wants a capital
2:nod Soupsoup
~
1:look now it wants a number
2:nod Soupsoup2
1:tilt why two?
2:count that's how many soups are in there
~
1:look it wants a special character, too
2:proud I'm available
~
1:gasp it says: too weak
2:puff soup is never weak
1:think maybe add something strong
2:nod Soupsoup2pepper
1:star it took the pepper!
~~
1:look now it asks if I'm a robot
2:look are you?
1:shiver I don't know!
2:think what do robots eat?
1:shrug nothing, I think
2:nod then I'm not one
1:love phew. me neither
~
1:peek now I have to click on all the buses
2:look that one's a mailbox
1:shiver does half a bus count?
2:sigh nobody knows. that's the test
~
1:shout WE'RE IN!
2:tilt in what?
~~
1:shy I forgot
2:nod and the password?
1:hide I forgot that, too
~
2:sigh soup
1:shout SOUP!

@@talk:update
1:freeze don't touch me. I'm updating
2:look since when?
1:freeze four percent
~
2:tilt what's in the update?
1:freeze bug fixes and improvements
2:doubt what bugs?
1:freeze it never says
~
2:look how far are you now?
1:freeze ninety nine percent
2:nod that was quick
~~
2:look and now?
1:freeze ninety nine percent
~
2:nod do you need anything?
1:whisper scratch my nose
2:look you don't have a nose
1:gasp it was in the last version!
~~
2:sigh and now?
1:freeze ninety nine
1:whisper it says: almost done
2:nod it always says that
~
1:bounce DONE! I'm all new!
2:look what's different?
1:look hm
1:flex I think I'm faster
2:doubt show me a bounce
1:bounce
2:nod same bounce
~
1:look they moved my legs to another menu
2:tilt where are your legs now?
1:count settings, more, advanced, legs
~
2:shy I liked the old you
1:look I could go back
2:nod please
~
1:freeze don't touch me. four percent

@@talk:meeting
1:write thank you all for coming
2:look there's nobody else here
1:write good turnout
~
1:nod first topic: the last meeting
2:tilt what happened in the last meeting?
1:nod we decided to have this one
2:nod productive
~
1:look who's taking notes?
2:look you are
1:write so far they say: who's taking notes
~
1:nod next: what did you do since last time?
2:think I sat
1:write any problems?
2:sigh it went a bit too well
~
1:star my turn! I had four ideas!
2:look what happened to them?
1:shy I'm still finding out
~
2:doubt how long is this meeting?
1:nod until we have a result
2:nod I have a result. I'm hungry
1:write hungry. good. how do we measure that?
2:belly you can hear it
~~
1:nod let's go around the table
2:look there's no table
1:write to do: get a table
~
1:think any questions?
2:nod could this have been a nap?
~
1:write ...yes
2:nod then let's do that next time
1:write next meeting: nap. bring a pillow
~
2:love best meeting I've ever had
1:nod we should have a meeting about it

@@talk:arrow
1:proud I'm learning to speak Arrow
2:look the mouse arrow?
1:nod it's all clicks
2:doubt let's hear some
1:tap click
2:tilt what does click mean?
1:nod hello
~
2:look and two clicks?
1:star hello, open up!
2:nod rude
~
1:nod a right click means: what can I do here?
2:sigh I ask that a lot
~
2:tilt and dragging?
1:nod you're coming with me
2:look and dropping?
1:shrug ok, you live here now
~
2:think what if the arrow goes in circles?
1:look that's not a word. that's a feeling
2:sigh same
~
1:proud ask me anything
2:chew what's Arrow for soup?
1:freeze
~~
1:shy arrows don't have a word for soup
2:gasp those poor arrows
~
2:sigh no wonder they never sit still
1:nod they're still looking for it
~
2:nod teach me one word
1:love stay next to somebody and say nothing
2:tilt what does that mean?
1:nod it means: I like you
~~
2:shy I've been saying that all along

@@talk:hopschool
1:proud welcome to hopping school
2:look I didn't sign up
1:nod you're my best student
2:doubt how many are there?
1:count you
~
1:write lesson one: bend your knees
2:look which part is the knee?
1:nod the middle of the leg
2:sigh mine don't have a middle
~
1:think lesson two: think of something high up
2:chew a cake on a shelf
1:star yes! now go get that cake!
2:nod I'll wait until it comes down
1:look it won't come down
2:shrug everything comes down
1:write hm. that's lesson three
~
2:tilt is there a break?
1:nod yes. now
~~
2:love I'm good at school
~
1:nod now the final exam
1:look what does a hopper do first?
2:nod sit
1:sigh and then?
2:think stay
1:puff when does he HOP?
2:nod when somebody takes his cake
~
1:look how high would you hop for that cake?
2:nod as high as the cake
1:star that's the right answer!
~
1:bow your diploma, sir
2:proud I'd like to thank my knees
1:tilt you found them?
2:nod no. but they know who they are

@@talk:trainer
1:flex I'm your personal trainer now
2:doubt who hired you?
1:nod your legs
2:look they could've told me
~
1:tilt what do you normally lift?
2:think my eyelids. every morning
1:look are they heavy?
2:sigh you have no idea
~
1:nod then we start there. blink
2:sleepy
1:shout BEAUTIFUL! ONE MORE!
2:sleepy
1:star and rest!
~
2:love I'm good at the resting
1:nod that's when the muscles grow
2:belly so that's what this is
~
1:nod now breathe in
2:sigh
~
1:look you can breathe out now
2:sigh oh. thanks
~
1:flex now the big one. stand up
2:look
~~
1:whisper are you doing it?
2:nod on the inside
1:love I can almost see it
~
1:tilt how do you feel?
2:flop sore
1:look where?
2:sigh in the schedule
~~
1:count today: two blinks and one breath
2:doubt that's a lot for one body
1:star see you tomorrow?
2:no I need a rest year
1:nod all the great ones take those
@@talk:gravy
2:shy I wrote a poem
1:star YOU did?
2:sigh forget it
1:flail no no no! read it!
~
2:shy it's called Gravy
1:love strong start
~
2:nod oh gravy, warm and slow
2:nod you never tell me no
2:sigh you go where potatoes go
~
1:look and then?
2:shrug that's all I have
1:gasp you can't stop there! the potatoes!
~
1:think what if a storm comes?
2:doubt in a poem about gravy?
1:flex a GRAVY STORM!
2:look go on
~
1:proud the wind blew hard across the plate
2:think and dinner was already late
1:star hey, that RHYMES!
2:shy it does that by itself
~
1:shout AND THEN A DRAGON CAME!
2:no no dragon
1:shy a small one?
2:sigh it can stand in the back
~
1:count your poem still needs an ending
~~
2:nod and when the bowl ran dry
2:sigh I waved and said goodbye
~
1:hide I'm not crying. it's the gravy
2:shy there's a second poem
1:tilt is it also about gravy?
2:nod it's about bread
2:look but gravy visits
";
}
