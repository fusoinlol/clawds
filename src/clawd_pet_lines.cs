// Clawd the desktop pet: more things they say (the format is explained in clawd_pet_talk.cs). 1 = the tall-eyed one: brave,
// curious, counts things, has theories. 2 = the squinty one: dry, cosy, always hungry, secretly soft. 0 = either.
// Short enough to read at a glance. "d30" = only from day 30 on.
static partial class Voice {
  const string TRIPS = @"
@go.up
1 I heard something up there
1 one quick look
1 I have a theory to test
1 wish me luck
1 it's my turn
1 the big screen needs me
1 I forgot something upstairs
1d20 I miss the view
1d60 I'll be right back, probably
2 I left a snack up there
2 don't touch my spot
2 I need some quiet
2 somebody has to check
2 going for a stretch
2 it's warmer up there
2d20 back when I'm hungry
2d60 don't wait up
@grow
1 much better
1 big screen, big me
1 there we go
1 hm, roomy
1 I fit again
1d10 every time, I love this bit
2 ahh, room
2 that's my size
2 careful, big feet
2 finally
2d10 still works
@up.look
1 look at all this
1 what a place!
1 here again!
1 it got bigger, I think
1d30 I know this place now
2 still big
2 same view, good
2 it was bigger in my head
2d30 home, sort of
@up.ready
1 time to explore
1 I'm staying!
1 where was I
1 let's go
2 wake me for dinner
2 I'll be over there
2 pretend I'm not here
@up.self
1 just me
1 I'm back!
1 don't mind me
1 I wanted to see something
1 it was too quiet down there
1 reporting for duty
1d14 my shift now
1d45 I took the long way
2 I'm not here
2 carry on
2 it's louder down there
2 I came for the quiet
2 only for a while
2 you didn't see me
2d14 my spot better be free
@up.called
1 you called!
1 did you press something?
1 at your service
2 you rang?
2 yes yes, I'm here
@up.second
1 I made it!
1 wait for me!
1 what are we doing?
1 is this where you hide?
2 I came to check on you
2 it was too quiet
2 I brought nothing
2 so this is where you go
@up.high
1 WOOOO
1 I can see the top!
1 too high! too high!
2 WHO built that
2 noooo
2 I regret this
@up.balloon
1 I'm flying! slowly!
1 how do I steer this?
1 hello from up here
2 this is pretty nice, actually
2 don't pop, don't pop
2 I should do this more
@up.umbrella
1 wind power!
1 what a gust!
2 elegant, as planned
2 I meant to do that
2 windy
@up.ladder
1 don't look down
2 who invented ladders
2 my legs are too short for this
@up.ladder2
2 thank you, ladder
@hi.morning
1 morning, #me!
1 good morning!
1 you're up! I'm up!
1d30 morning! what's the plan?
2 morning
2 is there breakfast?
2 too early, but hi
2d30 oh good, you're alive
@hi.day
1 hi #me!
1 hello hello!
1 what are we making?
1d30 there you are!
2 hi, #me
2 oh, hello
2d30 you again, good
@hi.evening
1 evening, #me!
1 still going? me too!
2 evening
2 is it dinner yet?
2d30 long day?
@hi.late
1 still up, #me?
1 it's dark! I love it
1d30 night shift!
2 you should be asleep
2 so should I
2d30 again? ok, I'll sit with you
@bye.called
1 coming!
1 bye #me! gotta run!
1 see ya!
1 on my way!
1d40 same time tomorrow?
2 ok ok
2 finally, home
2 bye then
2 is it dinner?
2d40 don't miss me too much
@bye.self
1 I should check on the house
1 back soon!
1 that's all for now
1 bye #me!
1 I promised I'd be home
2 I'm hungry, bye
2 enough screen for now
2 my bed is down there
2 back to work
2 later, #me
@down.dive
1 watch this
1 cannonball!
1 I've been practicing
2 here goes nothing
2 don't look
@down.umbrella
1 going down!
2 mind the draft
@down.rope
1 I tied it myself
2 slowly, slowly
2 if it holds, it holds
@down.fall
1 bye! bye! bye!
2 see you, don't forget to eat
@down.slip
1 whoops
1 wh... AAAA
2 nope. falling
2 not again
@carry.ask
1 carry me?
1 I can't feel my legs
2 I'm not walking
2 carry me, I'm sleepy
@carry.ok
1 hop on!
1 all aboard
2 fine. fine.
@carry.jump
1 wheee!
1 hold on!
2 slower!
2 I changed my mind
@see.off
1 bye! land softly!
1 I'll guard the screen
2 mind the step
2 leave the light on
2 more room for me
@alone
1 so. just me then
2 finally, peace
2 ...it's a bit quiet
@did.waves
1 hi down there!
1 I see you!
2 yes, yes, hello
2 I'm waving, look
@did.sleep
1 sweet dreams down there
2 lucky
@did.wake
1 good morning down there!
2 look who's up
@did.dance
1 dance party!
1 save me a dance
2 you call that dancing?
2 left foot, other left
@did.petted
1 hey, my turn next!
2 I saw that
2 what about me
@did.find
1 what did you find?
1 bring it up!
2 is it food?
@read.start
1 whatcha writing?
1 you're typing! can I watch?
1 don't mind me, keep typing
1 is this a long one?
1 I'll read along
1 what's this one about?
2 don't let me stop you
2 I'll just sit and read
2 writing again?
2 go on, I'm listening
2 is it a letter? is it to me?
2 I like the sound of the keys
@read.fast
1 your fingers are so fast!
1 slow down, I can't read that fast!
1 look at those fingers go
2 easy, the keyboard has feelings
2 that's a lot of typing
2 are you being chased?
@read.done
1 all done writing?
1 that was a lot of keys
1 I read the whole thing
2 done? good
2 I only understood half
2 time to rest your hands
@did.event
1 what's going on down there?
1 I'm missing everything
2 don't break anything
2 I don't want to know
";
}
