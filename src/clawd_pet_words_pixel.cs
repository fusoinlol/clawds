// Clawd the desktop pet: Peepers is one pixel taller (clawd_pet_pixel.cs). 1 = Peepers, for him it matters
// enormously. 2 = Squinty, for him it isn't there.
// They never explain it to anybody. How a line is written: top of clawd_pet_talk.cs.
//   @@pixel:name = a few words from seat to seat, one or two in an hour, none twice within five days. Some are one line and no answer.
using System.Collections.Generic;
static partial class Voice {
  static readonly List<Chat> pixels = new List<Chat>();
  public static List<Chat> Pixels {
    get {
      Init();
      return pixels;
    }
  }
  const string PIXEL = @"
@@pixel:counted
1:proud one pixel. I counted. twice.
2:doubt count your hat again.

@@pixel:hat
1:proud I'm the tall one, you know.
2 that's your hat.
1:gasp I'm not wearing a hat!
2:shrug then it's your hair.

@@pixel:still
1:nod still one pixel.

@@pixel:checked
1:star I checked this morning. still there!
2:tilt what is?
1:proud you know what.
2:sigh I do not know what.

@@pixel:floor
2:look the floor is higher on your side.
1:gasp we can swap!
2:think now it's higher over here.

@@pixel:weather
1:nod it's a bit colder up here.
2:doubt it's the same air.
1:proud yours is lower air.

@@pixel:shrink
2:look you look shorter today.
1:gasp WHAT?
2:wink by about a pixel.

@@pixel:rounding
2:nod it's a rounding error.
1:proud then I'm the one who got rounded UP!

@@pixel:shoes
2:doubt you're standing on something.
1:look my feet!
2:think thick feet, then.

@@pixel:slouch
2:nod I slouch. that's all it is.
1:star then stand up straight!
2:look this is straight.
1:proud ha!

@@pixel:rain
1:think if it rains, I'll know first.
2:nod good. tell me.

@@pixel:shade
2:nod I like sitting next to you. it's shady.
1:love because I'm so TALL?
2:doubt because there's a lamp over there.

@@pixel:bump
1:proud I have to watch my head on low windows.
2:tilt since when?
1:think since always. it's hard being me.

@@pixel:family
1:think do you think I'll grow another one?
2:gasp please don't.

@@pixel:lend
1:love I'd give you half if I could.
2:doubt half a pixel?
1:nod we'd both be blurry.
2:shrug keep it.

@@pixel:when
2:look when did you last mention it?
1:think mention what?
2:nod good.
1:whisper the pixel?
2:sigh there it is.

@@pixel:rank
1:proud there's a tall one and there's the other one.
2:nod I'm fine with being the handsome one.

@@pixel:screen
2:think it's a dead pixel. on the screen.
1:gasp it's ALIVE! it's on ME!

@@pixel:sit
1:look even when I sit!
2:tilt even when you sit what?
1:proud taller!
2:yawn great.

@@pixel:shelf
1:star if you need anything from up high, just ask!
2:doubt up high where?
1:nod one pixel up.

@@pixel:notice
1:whisper do you think anybody noticed?
2:nod you told everybody.

@@pixel:dream
1:love I dreamed I was TWO pixels taller!
2:tilt and then?
1:sigh I fell over.

@@pixel:science
2:think I looked it up. it's within normal range.
1:proud the TALL end of normal!

@@pixel:angle
2:nod it's the angle.
1:tilt which angle?
2:look the one you're bragging from.

@@pixel:whocares
1:tilt does it bother you?
2:no does what bother me?
1:proud the pix-
2:yawn sorry, fell asleep.

@@pixel:diary
1:nod dear diary. today: one pixel. again!

@@pixel:measure
1:star want to see me measure it?
2:no I saw it yesterday.
1:nod today's is fresher!

@@pixel:legs
2:look nice legs. very short.
1:proud it's all in the BODY!

@@pixel:view
1:proud I can see farther than you.
2:tilt what do you see?
1:think the same. from above.

@@pixel:trade
2:think I'd trade it for a cookie.
1:gasp you'd give me a cookie?
2:no I'd give you nothing. I'd eat it.

@@pixel:wobble
2:doubt that one on top looks loose.
1:gasp WHERE?
2:wink made you look.

@@pixel:sleep
1:sigh I have to sleep a bit curled up.
2:doubt you sleep like a brick.
1:proud a TALL brick!

@@pixel:tie
2:nod let's call it a tie.
1:no let's call it one pixel!

@@pixel:crown
1:think what goes on top of one more pixel?
2:nod nothing. it's empty up there.

@@pixel:polite
2:sigh ok. say it.
1:tilt say what?
2:look you've been wanting to all day.
1:star ONE PIXEL!
2:nod better?
1:love so much better.

@@pixel:door
1:nod you go first. I might need to duck.
2:doubt there's no door.

@@pixel:zoom
2:shrug from far away nobody can tell.
1:star then come CLOSER, everybody!

@@pixel:old
1:proud when I'm old I'll tell them about it.
2:nod you're telling them now.

@@pixel:notall
2:think not being tall is a choice.
1:gasp you chose that?
2:nod years ago. very happy.

@@pixel:missing
2:gasp wait. it's gone!
1:gasp NO! where? WHERE?
2:wink oh. there it is.
1:sigh don't DO that!

@@pixel:quiet
2:nod you haven't said it in a while.
1:proud I was being modest.
2:doubt it was nice.

@@pixel:thumb
2:tilt which end is it on?
1:proud the top one!
2:think it looks like a bottom one.

@@pixel:spare
1:think do they sell them?
2:tilt pixels?
1:whisper asking for a shorter friend.

@@pixel:lowsun
1:star the sun gets to me first!
2:yawn good. wake me when it's my turn.

@@pixel:solo1
1:whisper tall. so tall.

@@pixel:solo2
2:sigh he's measuring again. I can feel it.

@@pixel:solo3
1:think 1, 2, 3 ... yes. one more than him.

@@pixel:solo4
2:nod I'm not short. he's early.

@@pixel:solo5
1:stretch good morning, top pixel!

@@pixel:solo6
2:look it's one pixel. not a personality.

@x.pixel.back
1 back to back! no cheating!
1 stand behind me! no tiptoes!
1 turn around! this is official!
1 heads up! literally!

@x.pixel.level
1 is it level? look closely!
1 see the slope? SEE it?
1 one side is higher. guess whose!
1 that's not level at all!

@x.pixel.flat
2 looks flat to me
2 flat as a table
2 I see a ruler. lying down
2 perfectly level. well done

@x.pixel.ball
1 downhill! to YOU!
1 HA! the ball knows!
1 even the ball says so!
1 balls don't lie!

@x.pixel.floor
2 the floor is crooked
2 it was the wind
2 the ball likes me better
2 it wanted to go there anyway

@x.pixel.mine
1 look where I end! remember that!
1 up to here! that's me!
1 this mark! this one is ME!
1 step one: the tall one!

@x.pixel.his
1 one less! exactly one!
1 aha! one pixel short!
1 there's a gap! right there!
1 same floor! same ruler! one less!

@x.pixel.tool
2 you're holding it upside down
2 cheap ruler
2 rulers shrink. everybody knows that
2 measure again in a year

@x.pixel.after
1 it fell on the tall one first!
1 ow. right on the pixel!
1 is it still there? is it dented?
1 still worth it! one pixel!

@x.pixel.proud
1 guess who's still taller!
1 it's official. I'm the tall one!
1 one pixel! up here! hello!
1 how's the weather down there?

@x.pixel.book
2 what were you saying?
2 funny. now I can't see it
2 oh hello down there
2 reading makes you grow

@x.pixel.still
1 still one pixel!
1 and we're back to one!
1 same book! same pixel!
1 well, look at that! ONE!

@x.pixel.sigh
2 let's just never speak again
2 fine. enjoy it
2 I'm going to lie down. then nobody is tall
2 this proves nothing

@x.pixel.hat
2 oh look. I'm taller
2 no, no. this is all me
2 I grew. overnight
2 who's the tall one now?

@x.pixel.hatted
1 now I'm one pixel AND a hat!
1 it knew where to go!
1 tall people get the hats!
1 the hat has decided!

@x.pixel.view
1 you can see EVERYTHING from up here!
1 what a view! poor you!
1 ooh! over there! you wouldn't see it!
1 I see something! it's a tall thing!

@x.pixel.what
2 there's nothing there
2 I hopped three times. for a wall
2 what am I looking at?
2 is it the wall? it's the wall

@x.pixel.same
1 it's the same as down there. but from ABOVE!
1 it's gone now! you were too short!
1 mostly it's just nice to be up here!
1 yes! the wall! isn't it great from here?

@x.pixel.job
1 step aside! this needs a TALL one!
1 let me! I have the pixel for it!
1 finally! my moment!
1 a job for somebody bigger!

@x.pixel.miss
1 one pixel! ONE pixel short!
1 almost! it's missing by ONE!
1 no! I need one more pixel!
1 so close! one! ONE!

@x.pixel.hop
2 you know we can jump, right?
2 I just hopped. try it sometime
2 so that's what a pixel is worth
2 it's called a leg. I have four
";
}
