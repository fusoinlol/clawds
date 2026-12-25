// What they say when the owner drags the window they sit on (clawd_pet_hold.cs): holding on, one paw slips, the swing, up again, over to the other
// screen, no room at the top, and grabbed at the foot by the other one. 1 = Peepers, 2 = Squinty.
// drag.hold = he holds on to the edge and flies.  drag.swing = he hangs from it and swings.  drag.slip = one paw has
// let go.  drag.up = he is up again.
static partial class Voice {
  const string DRAGS = @"
@drag.hold
1 wheeee!
1 I'm flying! look, no feet!
1 faster! faster!
1 hold on, me!
1 I'm a flag!
1 my feet are behind me!
1 is this what birds do all day?
1 the wind is in my everything!
1 do the other way! do the other way!
1 I didn't even buy a ticket!
1 wooo, window express!
1 nobody told me windows could fly!
1 my legs can't keep up!
1 hang on, legs!
1 whoa whoa WHOA! more!
1 I am a very small kite!
1 look at us go!
1 don't stop at the red light!
1 can we go around once more?
1 paws, do your thing!
1 I'm doing it! I'm holding on!
1 this is the best window you have!
1 left! no, right! ooh, left!
1 somebody take a picture of me!
1 it goes so FAST when you do it!
1 vroom! I make the noise, you drive!
2 slow! down!
2 I only have two paws!
2 this is not a train!
2 seatbelt! where is the seatbelt!
2 warn me before you do that!
2 my hat! ...do I have a hat?
2 I was sitting there!
2 who taught you to drive!
2 is there a handle in here?!
2 I take back what I said about windows
2 you could have asked first!
2 put it down! gently!
2 I had plans today!
2 is this about something I said?
2 not like this. not like this!
2 there are other windows, you know!
2 I'd like to get off now!
2 my stomach is two feet back!
2 one more turn and I write a letter!
2 I can hear my own teeth!
2 this window had such good reviews!
2 I'm holding on out of spite!
2 eyes closed. tell me when it's over
2 where are we going in such a hurry!
2 I felt that one in my knees!
@drag.swing
1 back and forth, back and forth!
1 I'm a clock! tick, tock!
1 push me again!
1 look, a Clawd swing!
1 wheee... whooo... wheee...
1 if I let go I could land anywhere!
1 nobody push. okay, push!
1 I can see the taskbar from here! and from here!
1 I'm a bell! ding! dong!
1 left foot says hi! right foot says hi!
1 this is better than the rope!
1 one more swing. then one more!
1 my feet are drawing a smile!
1 I could do this until dinner!
2 just hanging around
2 I'm fine. I live here now
2 tick. tock. tick
2 don't mind me. dangling
2 like laundry. exactly like laundry
2 it'll stop. everything stops
2 I meant to do this
2 this is the calm part. enjoy it
2 a chandelier. that's what I am
2 at least the view changes
2 somebody hang a sign on me
2 I'll get up when it stops moving
2 good for the back, they say
2 not my worst Tuesday
@drag.slip
1 one paw! only one paw!
1 uh oh, it's slippery!
1 don't let go, paw!
1 the other paw left without me!
1 I have one paw and I believe in it!
1 eek! eek! eek!
1 slow down, I'm half off!
1 somebody dried this edge, right?
1 come back up here, lefty!
1 it's okay! I have a spare!
1 hold still for just one second!
1 I'm hanging by a paw! a PAW!
1 paw number two, please report!
1 if I fall, it was still fun!
2 not the good paw!
2 slipping. slipping!
2 this is how it ends
2 one paw. fine. one paw
2 that was the paw I trusted
2 it's in your hands now. literally
2 I'd wave, but I need this one
2 I should have clipped my nails less
2 tell my bench I loved it
2 gravity, we talked about this
2 stop shaking. I mean it. please
2 down to my last paw here
2 I'm not scared. my paw is
2 well, that's half of me gone
@drag.up
1 again! again! do it again!
1 phew! did you see me hold on?
1 I didn't let go! not once!
1 my tummy is still over there!
1 that beat every roller coaster!
1 is there a medal for that?
1 my legs are all wobbly! hee hee!
1 ten out of ten! more wind next time!
1 I'm ready for the next one!
1 I think I saw the whole screen!
1 next time I'll do it with no paws!
1 my face went all the way back!
1 wait, let me get a snack first!
1 hello, edge! I missed you!
1 that window is a wild one!
1 you're a really good driver!
1 I was so brave just now!
1 do you do birthdays?
1 my heart is going boop boop boop!
1 standing still feels funny now!
1 I want a helmet. a red one!
1 can the other window do that too?
1 I held on with ALL my paws!
1 where are we? it's nice here!
1 let's tell everybody!
2 I need a minute
2 okay. are we there? are we done?
2 next time I walk
2 everything is still moving
2 I held on. you're welcome
2 let's never speak of this
2 I counted my legs. all here
2 still here. barely, but here
2 you parked it crooked, by the way
2 is the screen straight? or is it me?
2 that took a year off my knees
2 good spot. let's leave it there
2 I'd give that two stars
2 my paws have the shape of this edge now
2 you saw nothing. thank you
2 I aged. you can see it here
2 fine. it does look better over here
2 next time leave me at home
2 I want to speak to the window manager
2 sit. just sit. don't move
2 the floor never does this to me
2 and that's why I don't own a car
2 that was not a scream. windows squeak
2 you could have dragged it slower, boss
2 give me the good news. is it over?
@drag.over
1 new screen! hello, new screen!
1 we crossed the border!
1 ooh, it's different over here!
1 all aboard! next stop, this screen!
1 I rode here! on a window!
1 look how much room there is!
1 it even smells different here!
1 I waved goodbye to the old one!
1 are we on vacation?
1 I've never arrived like this before!
1 free ride! free ride!
1 where's the snack bar on this one?
1 a whole trip and I never took a step!
1 do I need new money here?
2 so this is where we live now
2 nice view. same window
2 did we need a ticket for that?
2 moved, and I didn't pack a thing
2 my bench is on the other side, you know
2 they look the same from up here
2 a move. without a single box
2 I'll need the new address
2 what was wrong with the old one?
2 fine. I like it here. don't tell it
2 that's one way to see the world
2 we're foreigners now. act normal
2 somebody forward my mail
2 quicker than walking. I'll allow it
@drag.top
1 no room up there! I'll hang out here!
1 it's a bit tight up there!
1 bonk! there's a ceiling!
1 I'd have to be flat to sit there!
1 up is full! down here is nice!
1 where did the sky go?
1 I tried! my head said no!
1 I could fit if I were a pancake!
2 who put the ceiling there
2 I don't fit. so I hang
2 top floor's closed, apparently
2 that seat was made for ants
2 no headroom. typical
2 you pushed it up too far, boss
2 I'm not ducking for this
2 lower it a little. I'll wait
@drag.top.down
1 down I go! it was too tight up there!
1 I couldn't sit, so I jumped!
1 the floor has much more ceiling!
1 bye, window! you're too tall now!
1 I like my sky a bit higher!
1 three, two, one, floor!
1 I'll come back when there's room!
1 the floor always has a seat for me!
2 my arms got tired
2 no seat, no Clawd
2 I know when I'm not wanted
2 it's the floor, then
2 call me when there's headroom
2 hung long enough. moving on
2 that window outgrew me
2 I'll take the ground floor
@drag.foot
1 hey, that's my foot!
1 wah, you're heavy!
1 don't tickle! don't tickle!
1 we're a chain! we're a Clawd chain!
1 hold on tight, I've got us!
1 my leg is getting longer!
1 are you comfy down there?
1 pull yourself up! I believe in you!
2 let go of my foot
2 that foot is taken
2 of all the things to grab
2 I was hanging here first
2 you're the reason I stretch
2 that sock is new, careful
2 we both go or nobody goes
2 you could lose a snack or two
";
}
