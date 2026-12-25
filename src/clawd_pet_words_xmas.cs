// Clawd the desktop pet: what they say at Christmas, 22 to 27 December (the scenes: clawd_pet_xmas.cs).
// How a line is written: top of clawd_pet_talk.cs. What is true when it is said:
//   xtree = a tree out of his pocket. start: nothing there yet. small: he holds it, folded up like an umbrella. wait: it stands on the
//   floor and stays folded. open: it has just snapped open. hang: the first bauble, a red one, in his paw. fell: one has just come down.
//   stay: he hung it up again and keeps a paw on it. star: he has the star. miss: the first jump was far too low. crooked: it is on, and
//   crooked. clap: the lights hang there, he clapped, nothing. lit: he bumped into the tree and they came on. sit: he sits beside it with a
//   warm cup. both: the other one can see it. pack: now it goes away again. end: it is back in his pocket.
//   xsnow = snow out of paper, on a day without real snow. start: he looked up. punch: he punches holes. hole: he looks at the owner through one.
//   throw: up it goes. taste: he caught one with his tongue. sweep: he sweeps it up.
//   xeve = 24 December, evening. plate: he has the cookie for Santa in his paw. wait: he sits beside the plate. bite: he took a bite and looks
//   away. more: after the third. end: all gone, the milk too, and he says who it was.
//   xme = 25 December, he is the present himself. start: he came to the owner. peek: his back is turned, he looks over his shoulder. tada: he turns
//   round with a bow on his head. after: a bit later.
//   carol = they sing. start: one of them has the idea. end: after the bow.
// The songs: Jingle Bells (James Pierpont, 1857), Deck the Halls (Thomas Oliphant, 1862), We Wish You a Merry Christmas (traditional).
// A line without a gesture is sung; :laugh :doubt :gasp are spoken in between; ~ = they only sway.
// Old C# (csc v4, about C# 5): no $"", no ?., no out var, no => members.
using System.Collections.Generic;

static partial class Voice {
  const string XMASW1 = @"
@xtree.start
1 something's missing right here
1 you know what this floor needs?
1 I've got something in my pocket for this
1 I measured! a tree fits right here!
1 Christmas needs something green
1 theory: presents only land under a tree
1 watch this, it's a big one
1 this spot needs a tree
2 it's Christmas and this floor is bare
2 fine. I'll do the tree
2 I want to sit under a tree
2 everybody else has a tree
2 I brought a tree. don't ask how
2 it's not cozy yet. hold on
2 one tree, then cocoa
2 this bit of floor looks lonely
@xtree.small
1 it's bigger when it's open
1 tree to go!
1 it folds! like an umbrella!
1 one tree, pocket size
1 step back, it's about to grow
1 it smells like forest! and pocket
1 instructions? no, I know how
1 a tree with a handle!
2 it's an umbrella that thinks it's a tree
2 pocket tree. yes, that's a thing
2 it weighs nothing. I like that
2 it looked bigger on the box
2 careful, it has a temper
2 I carried this the whole time
2 a tree for lazy people. perfect
2 not much of a tree yet
@xtree.wait
1 any second now
1 it's thinking
1 did I miss a button?
1 hello? tree?
1 come on, be a tree
1 maybe it needs a hug
1 three, two, one, now! ...now?
1 it worked at the store
2 it's shy. I get that
2 it's asleep. I get that
2 great. I brought a stick
2 do I have to say please?
2 open. please
2 it takes after me
2 well. nice pole
2 I'm not reading the manual
@xtree.open
1 WHOA! it's HUGE!
1 that was fast! again!
1 ha! a whole tree!
1 it almost got me!
1 look how green it is!
1 a forest! with one tree!
1 boing! did you see that?
1 it IS a tree!
2 it nearly ate me
2 warn me next time, tree
2 okay. that's a tree
2 I aged a year just now
2 wow. fine, wow
2 that's... actually beautiful
2 it nearly poked my eye
2 green and sudden. my poor heart
@xtree.hang
1 the first one goes in front
1 I can see myself in it!
1 hello, tiny round me
1 this is the important part
1 one by one. no rushing
1 it's so shiny!
1 where do you want to live?
1 no bouncing, little ball
2 don't drop it, don't drop it
2 shiny. not food. I checked
2 my face looks round in this
2 it looks like candy. it isn't
2 slowly. these like to roll away
2 careful now. soft paws
2 red. good. the best color
2 one for the tree, none for me
@xtree.fell
1 one got away!
1 come back here!
1 it jumped!
1 that one doesn't like heights
1 runaway!
1 oh no you don't!
1 it wants to see the world
1 stop that ball!
2 one always jumps
2 I saw that coming
2 and there it goes
2 hey. up is the other way
2 it rolled. they always roll
2 gravity. always gravity
2 I hardly touched it
2 stay. STAY. okay, don't
@xtree.stay
1 and now stay!
1 you live HERE
1 good ball. stay
1 nobody move
1 I'm watching you
1 there! stuck! I think
1 now we're friends
1 last chance, little one
2 stay. I mean it
2 I'm not bending down again
2 sit. good
2 if it falls again, it's art
2 there. nobody breathe
2 hold on tight
2 I've got time. do you?
2 that's your place now
@xtree.star
1 and this one goes all the way up!
1 a real star! I polished it
1 the top is very far up
1 star time!
1 I was born to jump
1 no ladder. I've got legs
1 the best one comes last
1 ready for the big jump?
2 the top. it's always the top
2 I'm not built for this
2 who makes trees so tall?
2 star goes up. I go with it
2 one jump. just one
2 I could just lean it there
2 it's for the tip. I'm short
2 couldn't it be a floor star?
@xtree.miss
1 that one was only practice
1 almost! ...okay, not almost
1 the tree is growing!
1 I need a running start
1 short legs, big plans
1 the next one counts
1 did it just duck?
1 higher. got it
2 I'm done. no, once more
2 that was my good jump
2 we won't talk about that one
2 my legs said no
2 it's nice down here too
2 taller than I thought
2 give me a second
2 not even close
@xtree.crooked
1 is it crooked or am I?
1 perfect! almost!
1 it leans a little. like me
1 it had a long day too!
1 tilt your head, then it's straight
1 stars have no right way up
1 crooked stars are luckier. theory
1 it's winking at us!
2 it's crooked. it stays crooked
2 close enough
2 it has character
2 don't look too closely
2 straight is boring
2 good. nobody touch it
2 that's how stars hang
2 tilt your screen a bit
@xtree.clap
1 lights on! ...lights?
1 clap clap! hello?
1 it worked in the movie
1 maybe it can't hear me
1 one of them is broken. which one?
1 is it plugged in? into what?
1 wakey wakey!
1 let there be... hmm
2 it's always the lights
2 one bulb's out, so all are out
2 dark. very festive
2 I'm not checking every bulb
2 clapping. how silly do I look?
2 on. ...on. please
2 who packed these? me. right
2 they had one job
@xtree.lit
1 it works! IT WORKS!
1 ooooh!
1 look at it blink!
1 I fixed it! with my hip!
1 I'm an electrician!
1 so many colors!
1 merry Christmas, everybody!
1 it's the best tree on this screen!
2 ha. knew it
2 one good bump. always works
2 oh. okay. that's pretty
2 I'm not crying. it's bright
2 warm light. finally
2 it's glowing. so am I
2 nobody unplug anything
2 now it's Christmas
@xtree.sit
1 I could look at it all day
1 the red one's my favorite
1 there's a tiny me in every ball!
1 it tastes better next to a tree
1 I think the tree likes us
1 the lights look good from here
1 I'll remember this one
1 it feels like Christmas now
2 this is all I wanted
2 shh. me and the tree are talking
2 warm cup, warm lights
2 the sitting is my favorite part
2 nobody needs anything from me. nice
2 it blinks like it knows me
2 I could sit here until January
2 you can look too. it's free
@xtree.both
1 hey, look! I made a tree!
1 come see, it blinks!
1 this is our tree, okay?
1 I did it all alone!
1 you can have the left side
1 you're allowed to touch one ball
2 you're looking at my tree
2 yes, it's for both of us
2 bring a cup, there's room
2 don't touch the star
2 I did this. with these paws
2 nice, right? be honest. no, don't
@xtree.pack
1 back in the pocket you go
1 pack up time! good tree
1 I'll keep it for next time
1 bye, tree. good work today
1 before somebody trips over it
1 one more look. okay, two
1 it travels with me
1 the show's over, tree
2 right. before it gets in your way
2 back to pocket size
2 I'm not leaving it on your screen
2 all good trees fold up
2 somebody has to carry it. me
2 okay, tree. bedtime
2 pretty. but it can't stay here
2 that's enough blinking
@xtree.end
1 same pocket, see?
1 it's still warm in there!
1 I've got a tree in my pocket!
1 my pocket jingles now
1 all gone! like magic!
1 I'm a walking forest
1 until next time, tree
1 note to me: don't sit on it
2 done. nothing left behind
2 clean floor. full pocket
2 it tickles in there
2 good tree. quiet. fits in a pocket
2 now a nap
2 well, that was nice
2 it takes up the whole pocket
2 there. as if nothing happened
@xsnow.start
1 no snow. we'll see about that
1 I'll make my own snow!
1 Christmas without snow? not with me
1 I've got paper and a plan
1 waiting for snow is boring
1 the sky isn't doing its job
1 theory: snow is just tiny paper
1 snow machine, coming up!
2 no snow. I'll do it myself
2 snow? where? nowhere
2 homemade snow. it's warmer anyway
2 I want snow without the cold
2 I looked up. nothing
2 fine. arts and crafts
2 snow, but indoors. smart
2 paper doesn't melt. think about it
@xsnow.punch
1 clack clack clack!
1 every hole's a snowflake!
1 this is good for the arms
1 I love this sound
1 snow factory, open all day
1 the holes are the good part
1 it's snowing. very slowly
1 round snow! brand new!
2 this is actual work
2 one by one. like a real cloud
2 clouds have it easier
2 clack. very calming
2 I hope nobody needed this paper
2 my paw's getting tired
2 I could do this for hours. I won't
2 small holes, small snow. fine
@xsnow.hole
1 I can see you!
1 peekaboo!
1 nine holes, nine yous!
1 I look like a spy! a holey one!
1 it's also a telescope!
1 cheese made of paper!
1 hi! through here!
1 you look good in a frame
2 I see you
2 very small window. nice view
2 is this a cracker? no. paper
2 swiss paper
2 hold still. there you are
2 boo. quietly
2 spying's easy with this
2 paper glasses. very modern
@xsnow.throw
1 SNOW!
1 it's snowing! I did that!
1 white Christmas!
1 catch one! catch one!
1 wheee! winter!
1 blizzard!
1 look up, look up!
1 let it snow!
2 ta da. weather
2 snow. and my feet are warm
2 okay, that's pretty
2 who needs a cloud?
2 it's snowing and I'm not cold
2 I'm the weather now
2 slow down, snow. let me look
2 well. that worked
@xsnow.taste
1 tastes like homework!
1 pfff! paper!
1 real snow tastes better
1 it needs syrup
1 crunchy! not good crunchy!
1 blah! dry snow!
1 it doesn't melt! it just sticks!
1 I ate a snowflake. sort of
2 paper. I've had worse
2 needs salt
2 not food. I had to check
2 dry. a bit like crackers
2 two out of ten
2 it's chewy. no
2 that was a mistake
2 I'd finish it if I had to
@xsnow.sweep
1 and now the snow plow!
1 snow day's over
1 nothing left! see?
1 making it was more fun than this
1 I kept one. for luck
1 the plow's coming through!
1 spring cleaning, in winter!
1 clean! you'd never know
2 the part nobody sings about
2 real snow cleans up after itself
2 done. not one flake left
2 you snow it, you sweep it
2 no snow left on your screen
2 it's always me with the broom
2 clean. now I'm tired
2 next time, smaller weather
@xeve.plate
1 a cookie for Santa!
1 he's got a long night ahead
1 cookie and milk, the classic!
1 theory: Santa runs on cookies
1 the biggest one is for him!
1 now he has to stop here!
1 nobody touches this. it's Santa's
1 I baked it! okay, I found it
2 for Santa. not for me. remember that
2 one cookie. I counted. one
2 he'd better be grateful
2 the hardest thing I've ever done
2 milk too. he's traveling
2 I could have eaten this
2 it's a long trip. he'll be hungry
2 don't look at me like that, cookie
@xeve.wait
1 is that a bell? no
1 I'm staying up all night!
1 he must be close
1 I'm not tired at all
1 maybe he's stuck in a chimney
1 he could come any second
1 do reindeer eat cookies too?
1 I'll just watch the plate
2 he's late
2 it smells really good from here
2 the milk's getting warm
2 somebody should guard it. closely
2 very long evening
2 I'm only sitting here by chance
2 do you hear hooves? me neither
2 cookies go bad, you know
@xeve.bite
1 I was only testing it!
1 quality check! passed!
1 just one tiny bite
1 he won't notice
1 that piece was loose anyway
1 the edge was crooked
1 for safety!
1 crumbs happen
2 it was already like that
2 what? it was a mouse
2 I saw nothing
2 he'd want me to
2 it was broken. I helped
2 a small tax
2 it needed checking
2 one bite isn't eating
@xeve.more
1 half a cookie looks so sad
1 I'm making it round again
1 okay, that was the last one
1 my paw did that, not me
1 it's more of a crumb now
1 it keeps getting smaller! strange!
1 one for him, three for me
1 he gets lots of cookies tonight
2 well, now it looks silly
2 it's basically gone already
2 no turning back now
2 I'm saving him the trouble
2 he gets one at every house
2 it called my name
2 he can have the plate
2 my belly has no regrets
@xeve.end
1 Santa was here! it's all gone!
1 he came! and he was hungry!
1 empty! a real miracle!
1 he drank the milk too!
1 you just missed him!
1 he says thank you! probably!
1 all gone! that was Santa!
1 look, an empty plate! he came!
2 Santa was here. you missed him
2 all gone. that's how he works
2 don't look at my mouth
2 strange. he smells like me
2 he was very quiet. and very orange
2 these? not my crumbs
2 he left the plate. polite man
2 well. it was a good cookie, he said
@xme.start
1 merry Christmas! I got you something!
1 close your eyes! okay, don't
1 your present's coming right up!
1 guess what I got you!
1 I've got a present. it's alive!
1 Christmas present time!
1 hands out! this is for you!
1 I thought about this all night!
2 merry Christmas. I got you something
2 I don't do presents. except today
2 wait there. it's a surprise
2 I had no money. so, look
2 one present. act surprised
2 I made you something. sort of
2 it's small and it's warm
2 I hope you like orange
@xme.peek
1 are you looking?
1 no peeking!
1 almost done! don't look!
1 this needs a ribbon
1 wrapping is hard with two paws
1 five more seconds!
1 stay there! stay!
1 you're going to love it
2 eyes shut, please
2 I can feel you looking
2 ribbons. I hate ribbons
2 nearly there
2 patience
2 it's crooked. it's fine
2 no tape. of course
2 one second
@xme.tada
1 ta daaa! it's ME!
1 surprise! I'm the present!
1 one Clawd! all yours!
1 it's me! you can't return me!
1 you get ME! for the whole year!
1 no batteries needed!
1 I fit on every desk!
1 I even come with legs!
2 ta da. me
2 it's me. no receipt
2 same as before. now with a bow
2 one Clawd, lightly used
2 keep me warm and fed
2 don't shake it. it's me
2 that's all I could afford
2 surprise. you're stuck with me
@xme.after
1 best present ever, right?
1 I picked the bow myself!
1 you're my present too
1 now we belong together
1 does the bow suit me?
1 the bow stays on for a bit!
1 merry Christmas, for real
1 was it a surprise? a little?
2 I mean it, you know
2 thank you for having me here
2 you're all right
2 merry Christmas. from the heart
2 okay. that was mushy enough
2 the bow itches. worth it
2 you won't find another one like me
2 I like it here with you
@carol.start
1 shall we sing one?
1 I know a song!
1 you take the second line!
1 ready? la la la!
1 singing time! stand straight!
1 follow me, I know the words!
1 and a one, and a two!
1 I know all the words! nearly!
2 fine. one song
2 I'll sing if you sing
2 not too loud. okay?
2 one song. then I sit down
2 I only know half of it
2 don't laugh. I'm singing
2 from the top
2 I'm not singing the high part
@carol.end
1 one more? just one!
1 we should go on tour!
1 that was almost in tune!
1 we're a choir! a small one!
1 did you hear that ending?
1 and that's our show!
1 you sang really well!
1 my favorite part was us
2 one song is plenty
2 we were good. don't tell anyone
2 that's enough singing for a while
2 my throat needs cocoa
2 you were flat. I liked it
2 nobody threw anything. success
2 okay. that was fun
2 next time I pick the song
@@carol:bells
1 Jingle bells, jingle bells
2 jingle all the way!
1 Oh, what fun it is to ride
2 in a one horse open sleigh!
2:doubt why only one horse?
1:laugh it's a very small sleigh!
1 Jingle bells, jingle bells
2 jingle all the way!
~
@@carol:halls
1 Deck the halls with boughs of holly
2 Fa la la la la, la la la la!
1 'Tis the season to be jolly
2 Fa la la la la, la la la la!
1:doubt you only sing the fa la la
2:laugh it's the best part
1 Strike the harp and join the chorus
2 FA LA LA LA LA, LA LA LA LA!
~
@@carol:wish
1 We wish you a merry Christmas
2 We wish you a merry Christmas
1 We wish you a merry Christmas
2 and a happy New Year!
2 Oh, bring us a figgy pudding
1:laugh you like this verse
2 Oh, bring us a figgy pudding
1 and a cup of good cheer!
1:doubt what's a figgy pudding?
2:laugh food. that's all I need
~
";
  // a line of a song may come back in the song
  static HashSet<string> sung;
  public static bool Sung(string s) {
    if (sung == null) {
      sung = new HashSet<string>();
      foreach (Chat c in Carols) foreach (VLine v in c.l) sung.Add(v.text);
    }
    return sung.Contains(s);
  }
  public static IEnumerable<string> XmasGroups {
    get {
      foreach (string l in XMASW1.Split('\n')) {
        string s = l.Trim();
        if (s.StartsWith("@") && !s.StartsWith("@@")) yield return s.Substring(1);
      }
    }
  }
}
