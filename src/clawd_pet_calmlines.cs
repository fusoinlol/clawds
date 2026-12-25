// Clawd the desktop pet: the words that belong to his calm life. How a line is written:
// top of clawd_pet_talk.cs. Every one of these is said at the moment it is true, and must be clear to somebody who only looks up
// for a second. {x} is filled in by the one who calls it.
//   spot.settle  sits down on his favourite spot again      spot.new   from today he has another favourite spot
//   spot.gone    the window he likes to sit on is closed    spot.busy  the owner works right where he sits     spot.back  he has it back
//   done         a Claude chat called {x} is finished       done.any   one is finished, nobody knows its name
//   wake.long    the owner is back after {x} (12 minutes, 2 hours)          hat.on  he has just put a hat on
//   window.up    he looks up at a window he wants to sit on             window.top  he sits up there now
static partial class Voice {
  const string CALM = @"
@spot.settle
1 my spot
1 I can see everything from here
1 right where I left it
1 it's just my size
1 back at my place
1 this is where I think best
1 sitting: ten out of ten
1 nobody took it
2 ahh, my place
2 finally, sitting
2 this is mine
2 good spot, no draft
2 it has my shape by now
2 I missed this spot
2 I'm not getting up again
2 still warm
@spot.new
1 new spot! better view
1 from now on I sit here
1 I like it here, I'm staying
1 I found my new favorite place!
2 ok, this is my place now
2 I've decided, I live here
2 this one is even cozier
2 I'm moving in. that was it
@spot.gone
1 my window is gone
1 I was going to sit up there
1 where did my window go?
1 no window, so I sit here
2 my window went away, typical
2 I'll wait here then
2 that window was my couch
2 I had a window once
@spot.busy
1 you're working there, I'll sit here
1 I'll get out of your way
1 you need the room. I'll move!
1 I'll wait over here
2 fine, you have it for now
2 you're clicking on my bed
2 I can see you're busy there
2 I'll sit here until you're done
@spot.back
1 my spot is free again!
1 there's my place!
1 I get to sit here again!
1 hello again, my spot
2 ah, there it is again
2 mine again
2 good. where was I
2 I knew it would come back
@done
1 {x} is done!
1 look, {x} is done
1 hey, {x} is ready!
1 good news: {x} is done
2 {x} is done
2 that was {x}, it's done
2 psst. {x} is finished
2 {x} is ready for you
@done.any
1 Claude is done!
1 Claude finished something
1 one is done, go look!
1 Claude has something for you
2 Claude is done
2 one thing less to do
2 psst. Claude is finished
2 there. Claude is ready
@wake.long
1 you're back! it was quiet for {x}
1 the mouse is awake too! it slept {x}
1 there you are! that was {x}
1 {x}! I kept your place
2 it was quiet for {x}, I slept
2 oh, hello. that was {x}
2 {x} of peace. it was nice
2 you were gone for {x}
@window.up
1 I want to see what's up there
1 up we go!
1 I bet the view is good up there
1 that window needs a Clawd on it
2 up there looks warm
2 I'll have a look from up there
2 that edge looks like a bench
2 fine, a bit of climbing
@window.top
1 made it!
1 top of the world
1 nice view
1 I can see the taskbar from here
2 I like this window
2 good seat, this
2 my legs fit over the edge
2 quiet up here
@hat.on
1 how do I look?
1 hat time!
1 I look important now
1 what do you think?
2 better
2 now I'm warm
2 it covers the thinking part
2 this one stays on for a while
";
}
