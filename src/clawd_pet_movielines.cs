// Clawd the desktop pet: movie night, what they say (how the lines are written: clawd_pet_talk.cs).
//   mv.*            a word in the middle of one of the little scenes (clawd_pet_moviebits.cs)
//   @@film:gen.x    a talk about any film at all. Nothing in it says what the film shows, because they do not know
//   The talks about the title are in clawd_pet_filmsubj.cs. 1 = Peepers: curious, counts, has theories. 2 = Squinty: dry, here for the snacks.
// Old C# (csc v4, about C# 5): no $"", no ?., no out var, no => members.
static partial class Voice {
  const string FILM1 = @"
@mv.start
1 movie! get the couch!
1 a film? I call left side
1 wait, I know what is missing
2 a film. that means snacks
2 I will watch. sitting down
2 finally, a job for me
@mv.bare
1 look, a shelf with a view!
1 legs over the side, film on top
1 I will test the ledge. for science
2 no chair? the ledge will do
2 I can hang around too
2 bring snacks. I bring myself
@mv.change
1 my seat is out of ideas. next one!
1 half time! everybody change seats!
1 one, two, new furniture!
2 this seat knows me too well now
2 I have sat this one flat
2 up. my back wants another one
@mv.better
1 ooh, this one sits differently
1 I will name this seat later
1 new seat, same nose for popcorn
2 better. do not tell the old one
2 yes. this one gets me
2 I could grow old on this
@mv.up
1 couch, take off!
1 I can see the whole page
1 next stop, front row
2 I was told this was a couch
2 nobody look down
2 my popcorn is airsick
@mv.wait
1 hey, wait for me!
1 you started without me?
1 do not start without me!
2 without me? rude
2 hold my popcorn, I am coming
2 you forgot the best one
@mv.join
1 made it! what did I miss?
1 move over a bit
1 who is who?
2 what did I miss? snacks?
2 is this seat warm? good
2 do not get up
@mv.go
1 good seats. bed now?
1 my legs fell asleep first
1 same couch tomorrow?
2 the popcorn is gone. so am I
2 I sat well tonight
2 home. slowly
@mv.scared
1 I was not hiding. I was resting
1 is it gone?
1 my popcorn jumped, not me
2 I was behind you for the view
2 films should ring first
2 that cost me popcorn
@mv.brave
1 it is only a film. I think
1 I have you, I have you
2 you can come out now
2 you are squeezing my arm
@mv.pause
1 hey, why did it stop?
1 it was just getting good
1 is it broken? are you?
1 did I sit on something?
2 snack break? good idea
2 bring something back
2 we can wait. we have popcorn
2 take your time, I am seated
@mv.goeson
1 it moves again!
1 shh, shh, it goes on
1 where were we?
2 ah. back to work
2 finally. my popcorn got old
2 now nobody press anything
@mv.miss
1 the wind did that
1 that one was a test
2 it was never my popcorn
2 my face caught it
@mv.burp
1 oh! excuse me
1 that was the couch
2 my review
2 excuse nobody
@mv.3d
1 whoa. you have three sides!
1 everything is red. no, blue
1 it comes right at us!
2 now it is flat in two colors
2 now I am in the film
2 I look good. that is enough
@mv.remote
1 it does nothing. I pressed it all
1 maybe it is for the couch
1 louder! no. quieter! no
2 I found the off button. no
2 this has never done anything
2 it needs a snack too
@mv.count
1 {n} pieces. I counted twice
1 {n} left. that is not enough
1 {n}. and one under the couch
2 {n}. {n} of them are mine
2 {n}. do not touch any
@mv.laugh
1 ha! play that again!
1 my belly hurts from laughing
2 ha. do not tell anyone
2 I did not laugh. I coughed
@mv.gasp
1 what? no!
1 did that just happen?
2 well, well
2 I almost dropped a snack
@mv.tear
1 I have something in both eyes
1 it is the popcorn salt
2 my eyes are sweating
2 dust. big dust
@mv.point
1 there! look there!
1 I knew it!
2 I have seen that before
2 that one. watch that one
@mv.boing
1 this couch has power!
1 boing, says the couch
2 I am testing the springs
2 my bottom likes this seat
@mv.found
1 treasure! in the couch!
1 this was in the cushions!
2 the couch gives, I take
2 I knew I sat on something
@mv.pizza
1 best part of the evening
1 I ate the crust first. never again
2 the film was fine. this was great
2 next slice, please
@mv.scope
1 I can see single dots!
1 it is all tiny squares!
2 this is closer than I wanted
2 I see it. it sees me
@mv.critic
1 I gave it nine stars so far
1 page one: wow
2 my notes say: needs pie
2 page one: my seat is good
@mv.photo
1 one for the movie album!
1 now we were here
2 proof that I was awake
2 I got my good side
@mv.hic
1 hic. sorry. hic
1 it is the bubbles
2 hic. ignore me
2 hic. too much soda
@mv.sneeze
1 sorry, that was the salt
1 who has popcorn on them?
2 share and share alike
2 bless me
@mv.peek
1 I saw it with one eye
1 is it over? tell me
2 I looked. I regret it
2 one eye was enough
@mv.team
1 go! whoever we are for!
1 our side is winning. I think
2 go, team snack
2 I cheer sitting down
@mv.costume
1 I dressed up for it
1 now I am in the film too
2 this hat was free
2 do not ask. watch
@mv.rain
1 is it raining in here?
1 effects! real water!
2 I paid for dry seats
2 the couch leaks upward
@mv.spook
1 boo! it is only me
1 and then the light went out
2 give me your popcorn
2 I live under this couch
@mv.duck
1 there is a duck in our popcorn
1 hello. are you new?
2 you have not paid, duck
2 that is my popcorn, duck
@mv.full
1 that was a lot of marshmallow
1 I can not talk now
2 I would do it again
2 one is never one
@mv.call
1 hello? yes, we are at a movie
1 I will call you back
2 I am busy. sitting
2 wrong number. right fruit
@mv.empty
1 it is empty. who was that?
1 emergency! no popcorn!
2 this is the real drama
2 empty. I may leave
@mv.wrongway
1 oh. the film is over there
1 nothing happens on this side
2 the wall was good too
2 I was watching the back row
@mv.ticket
1 one ticket, front row!
1 row one, seat me
2 the ticket was a bit dry
2 now nobody can check it
@mv.mine
1 that one was mine
1 our paws met. I was first
2 I saw it first
2 let go of my popcorn
@mv.stop
1 hey! I felt that!
1 who throws popcorn at me?
2 keep throwing. I collect
2 that was a waste of food
@mv.catch
1 again! higher!
1 I never miss
2 this is how I want to live
2 more. less talking
@mv.blanket
1 half of it is mine!
1 my feet are out!
2 cold feet. warm heart. mine
2 you have the big half
@mv.gone
1 nobody can see us now
1 is the scary part over?
2 it is nice in here
2 wake me when it is safe
@mv.awake
1 I was awake! mostly
1 I saw everything. who won?
2 I saw everything. from inside
2 I was listening with my eyes shut
@mv.chatter
1 and then that one goes there and
1 I bet I know how this ends
1 wait, wait, now comes the
2 you know what this needs? pie
2 did I tell you about my snack
@mv.shh
1 shh! I am counting
1 shh! this part!
2 shh
2 shh. chew quietly
@mv.notscared
1 I held you so you were safe
1 you were scared. not me
2 we do not talk about this
2 I was only cold
@mv.candle
1 this is so beautiful
1 my arm is tired and I love it
2 careful, that is my hat
2 all together now. quietly
@mv.swap
1 swap! yours looks better
1 I want to try your side
2 your seat has more popcorn
2 swap. mine has a lump
@mv.swapback
1 it is the same picture here!
1 your side is too warm
2 this one is lumpy too
2 no. back. my dent is over there
@mv.yes
1 yes! that part!
1 we did it! they did it!
2 good seat, good part
2 fine. one paw
@mv.half
1 half for you, half for me
1 four for me, four for you
2 I cut, I choose
2 you get the small half
@mv.blinked
1 I blinked. again!
1 I was looking at the popcorn
2 delete that
2 I look like a potato
@mv.whisper
1 is that the bad one?
1 I think it was the gardener
1 psst. I have a film theory
2 do you have any more snacks
2 I stopped following a while ago
2 I am only here for the salt
@mv.giveme
1 let me press one!
1 my turn!
2 give. you press it wrong
2 I want the mute button
@mv.nobody
1 now nobody has it
1 it went that way
2 good. it did nothing anyway
2 it is free now
@mv.copy
1 stop copying me!
1 I see what you are doing
2 stop that
2 there is only one of me
@mv.wantthat
1 can I have the pillow now?
1 is it my pillow turn?
2 I also have a belly
2 that looks soft. too soft for you
@mv.oops
1 the floor wanted some too
1 I only wanted one!
2 the couch did that
2 it was looking at me
@mv.good
1 {n}! I would watch it again
1 {n}! one more for the couch
2 {n}. I stayed awake
2 {n}. the popcorn helped
@mv.bad
1 {n}. sorry, film
1 {n}. but nice colors
2 {n}. I missed most of it
2 {n}. too little pie
@mv.bravo
1 bravo! bravo!
1 encore!
2 bravo. can we sit again
2 good. well done, everybody
@mv.scene
1 we can do that better! up!
1 I play the hero!
2 I will play the bad one
2 behind the couch. now. acting
@mv.win
1 and the hero wins!
1 a happy end!
2 the bad one wins this time
2 I am my own stunt double
@mv.shadow
1 shadow theater! watch!
1 guess what I am!
2 this is a dragon. trust me
2 now a rabbit. a wide one
@mv.usher
1 tickets, please!
1 is this the right row?
2 tickets. or snacks
2 no feet on the couch
@mv.ticket2
1 here! row one!
1 I had it a second ago
2 here. do not look at it closely
2 I live here
@mv.fight
1 pillow fight!
1 en garde, but soft!
2 you had this coming
2 one round. then I nap
@mv.peace
1 okay, okay! you win!
1 I have feathers in my mouth
2 enough. my nap is hurt
2 peace. give me that pillow
@mv.dance
1 up! we dance now!
1 I can not sit still!
2 one dance. it is good for snacks
2 fine. watch my hips
@mv.rumble
1 the popcorn is moving
1 why is it warm?
2 did you put more corn in it
2 that is not my belly
@mv.raining
1 it rains popcorn!
1 best film ever!
2 do not move. just open up
2 finally, good weather
@mv.break
1 break! everybody stretch!
1 intermission!
2 break. snacks are on you
2 half time for my legs
@mv.breakover
1 sit, sit, it goes on!
1 all done. where were we?
2 back to the hard part. sitting
2 my seat missed me
";
  const string FILM2 = @"
@@film:gen.whois
1:point who is that?
2 I do not know. we just got here
1 is that a good one?
2 ask me at the end
@@film:gen.whois2
1:tilt is that the same one as before?
2 different hair
1 or it is a twin
2 it is always a twin with you
@@film:gen.snacks
1 do you like it so far?
2 very salty
1 I mean the film
2 oh. that
@@film:gen.end
1:secret I know how it ends
2 how?
1 it stops
2:roll I wanted a surprise
@@film:gen.ending
1 I hope it ends well
2 with a cake
1 not every end has a cake
2 the good ones do
@@film:gen.seat
2 you are in my dent
1 what dent?
2 the couch knows me
1:wiggle now it knows me too
@@film:gen.closer
1 can we go closer?
2 we are sitting on it
1 closer than that?
2 then we are the film
@@film:gen.phones
1 please turn off your phones
2 I have no phone
1 I just always wanted to say it
2:nod very professional
@@film:gen.count
1:count I counted eleven colors
2 is that good?
1 it is a lot for one evening
2 I counted one popcorn. mine
@@film:gen.quiet
1:whisper why are we whispering?
2:whisper because it is a cinema
1:whisper it is a desktop
2:whisper then louder
@@film:gen.asleep
1 were you asleep?
2 I closed my eyes to hear better
1 you snored
2 that was the film
@@film:gen.what
2 what happened?
1 you were right here!
2 I was looking at the popcorn
1:sigh it is a very good popcorn
@@film:gen.rewind
2 can we go back a bit?
1 did you miss something?
2 I dropped one back there
1 that is not how it works
@@film:gen.hero
1:proud if I was in it, I would be the hero
2 I would be the couch
1 a couch has no lines
2 perfect
@@film:gen.role
2 is there a role for me in there?
1 what can you do?
2 sit
1:think we will call you
@@film:gen.behind
1 what is behind the picture?
2 more picture
1 and behind that?
2:shrug wires. and a snack, I hope
@@film:gen.hear
1 can they hear us?
2 no
1:wave hello in there!
2 good. they are polite too
@@film:gen.small
1 everybody in there is so small
2 have you seen us?
1:gasp are we small?
2 we are the right size for a couch
@@film:gen.buttons
1 there are buttons right next to us
2 do not touch them
1 I only want to look
2 that is what you said about the cake
@@film:gen.bar
1 the red line gets longer
2 when it is full, we go home
1 slow down, red line
2 speed up, snacks
@@film:gen.howlong
2 is it still going?
1 yes!
2 good. I just got the pillow right
1:wiggle me too
@@film:gen.kernel
2 I bit on a hard one
1 those are the shy ones
2:poke now it is a brave one
1 poor thing
@@film:gen.last
1 there is one last popcorn
2 let us be fair
1 yes?
2:wink I fairly take it
@@film:gen.sweet
1 sweet or salty?
2 yes
1 you have to pick one
2 no, I have two paws
@@film:gen.drink
1 may I have a sip?
2 a sip or your kind of sip?
1:shy a big sip
2 then look, over there. no
@@film:gen.warm
1 it is nice here
2 it is the blanket
1 or it is the company
2:shy it is the blanket. mostly
@@film:gen.often
1 we should do this more often
2 sit?
1 watch something together
2 sitting is included. agreed
@@film:gen.owner
1 do you think #me likes it?
2 let us look very happy, just in case
1:love I am very happy
2 see, easy
@@film:gen.owner2
2 #me has good taste
1 because of the film?
2 because we got the front row
1 true
@@film:gen.guess
1 I bet the next part is good
2 I bet one popcorn
1 you only have one
2:proud that is how sure I am
@@film:gen.theory
1:think I have a theory
2 oh no
1 everybody in there knows each other
2 of course. they work together
@@film:gen.theory2
1:secret what if someone watches us?
2 then sit up straight
1 are you sitting up?
2 this is me straight
@@film:gen.music
1:wiggle do you hear that?
2 I hear chewing
1 stop chewing
2 now I hear nothing. very sad
@@film:gen.critic
1 what will you write about it?
2 warm. soft. slightly crumbly
1 that is the couch
2 I review what I know
@@film:gen.award
1 I want to give them a prize
2 for what?
1 for not stopping when I sneezed
2 fair
@@film:gen.leg
2 my leg fell asleep
1 which one?
2 lucky leg
1 you have three more to go
@@film:gen.reach
2 pass the popcorn
1 it is right between us
2 that is far
1:roll here. open up
@@film:gen.crumbs
1 you have crumbs on you
2 those are for later
1 how much later?
2:think now
@@film:gen.blink
1 I am trying not to blink
2 why?
1 I do not want to miss anything
2 I blink for both of us
@@film:gen.real
1 is all of that real?
2 some of it
1 which part?
2 the part with us
@@film:gen.voice
1 I like that voice
2 it could talk less
1 you could say that about me
2:wink I did not say it
@@film:gen.next
1 what do we watch after this?
2 the inside of my eyelids
1 is that a series?
2:sleepy many seasons
@@film:gen.fast
1 it all goes so fast
2 blink slower
1 does that help?
2 it does for me. good night
@@film:gen.good
1:star I love this part
2 which part?
1 the part where we sit here
2:shy hm. me too
@@film:gen.edge
1 I am on the edge of my seat
2 sit back, that is half of my seat
1 but it is exciting
2 be excited in the middle
@@film:gen.ask
1 what is happening?
2 a film
1 I can see that
2 then why do you ask
";
}
