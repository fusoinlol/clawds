// Clawd the desktop pet: what they say in the new things (the format is explained in clawd_pet_talk.cs). Few words: most need none.
static partial class Voice {
  static partial void MoreLines() {
    Read(RIDES);
    Read(PLAYW1);
    Read(PLAYW2);
    Read(PLAYW3);
    Read(PLAY2);
  }
  public static bool Ride(string k) { return k == "down.ride" || k.StartsWith("up.") && Read1(RIDES, k); }
  static bool Read1(string all, string k) { return all.Contains("@" + k + "\n"); }
  // he comes up from the place below the screen by helicopter, balloon ... (said while he flies in; the hero and the
  // mole have just landed or looked out),
  // down.ride = he is about to leave, with any of them
  const string RIDES = @"
@up.heli
1 permission to land?
1 make room! helicopter coming in!
1 flight one from the little screen has arrived!
1 I took the helicopter! stairs are for others!
1 clear the runway! is there a runway?
1 hello, big screen! watch your heads!
1 look who's flying in!
1 hold on to your icons! it's windy!
1 I have a license! sort of!
1 landing in three, two, somewhere!
1 first class! and I'm the pilot, too!
1 did you hear me coming? of course you did!
1 special delivery! it's ME!
2 the taxi was cheaper
2 I hate parking
2 it was this or walking
2 sorry about the noise
2 I brought a helicopter. it was on sale
2 arriving in style. I wanted arriving in silence
2 nobody stand under me
2 the stairs were too far
2 hello. I'm the loud thing
2 I'll land somewhere soft
2 it looked quieter in the picture
2 I came by air. still late, though
2 where do I put this down
@up.hotair
1 captain Clawd, reporting!
1 up, up, and here I am!
1 rising like the sun! same color, too!
1 hello up here! I came by balloon!
1 slow and fancy! that's how I travel!
1 look! a balloon! with ME in it!
1 no engine! no ticket! just hot air!
1 the elevator was full! so, balloon!
1 good wind today! it dropped me right here!
1 wave back! come on! wave back!
1 all the way up from the little screen!
1 balloon delivery! one hero!
1 did somebody order a view?
2 no steering. great
2 slow is good
2 I'm floating in. no rush
2 I let the wind decide. it decided you
2 it goes up by itself. like laundry prices
2 quietest way to travel. I approve
2 here I come. eventually
2 the basket smells like a picnic
2 no walking, no climbing. just rising
2 I meant to go somewhere else. this is fine
2 I'm not late. I'm drifting
2 hello. mind the balloon
2 the view got better. and there you are
@up.hero
1 never fear! your pet is near!
1 up from the little screen! in one jump!
1 super Clawd has landed!
1 I heard trouble! or a snack bag!
1 cape on! chin up! hello!
1 no time for stairs! heroes FLY!
1 what's the emergency?! none? I'll wait!
1 straight up and over the edge! ta-daaa!
1 I left my other job for this!
1 that landing! ask anybody!
1 big screen, your hero has arrived!
1 small cape! big entrance!
1 the little screen is safe! now THIS one!
2 it was on my way
2 no autographs
2 I came as fast as I wanted to
2 I flew. don't get used to it
2 hero service. only until lunch
2 the cape was itchy the whole way up
2 you looked like you needed company
2 that's my landing pose. I'm stuck in it
2 saving the day. which day is it
2 I took the direct way. up
2 it's not a costume. yes, it's a costume
2 a big entrance. for a small me
2 okay, who needs me. anyone. no
@up.jetpack
1 how do I turn this OFF?!
1 I read half the manual!
1 five seconds from the little screen! new record!
1 whoosh! did you see that?!
1 rocket Clawd is in the building!
1 I pressed ONE button!
1 hello! can't stop! hello!
1 upstairs, please! FAST!
1 my back is on fire! on purpose!
1 zero to you in three seconds!
1 my own elevator! it smokes a little!
1 I'm here! my tummy comes later!
1 make room! I can't steer this!
2 this seemed calmer online
2 I wanted to walk. it wanted this
2 I'd like to come down now
2 fast. too fast. hello
2 I blinked and I was upstairs
2 this was the last time. until tomorrow
2 does anyone have a landing
2 my back is warm and I'm worried
2 it's very good at up
2 I came in a hurry. I regret the hurry
2 next time I'm taking the rope
2 the jetpack says hi. loudly
2 I think my breakfast is still downstairs
@up.glide
1 I folded it myself!
1 paper airlines! flight number one!
1 look out below! and above!
1 I came by plane! a PAPER plane!
1 one sheet of paper and a lot of courage!
1 whee! straight from the little screen!
1 no fuel! no noise! all style!
1 coming in! mind the pointy end!
1 best use of a letter ever!
1 smooth! so smooth! hello!
1 up the edge and over! YES!
1 captain and passenger! both me!
1 special paper delivery!
2 economy class
2 it's paper. don't breathe on it
2 I flew up on a sheet of paper. don't ask
2 very light luggage. me
2 no snacks on this flight. I complained
2 it's quieter than you'd think
2 I hope I folded it right
2 somewhere a printer is missing a page
2 hello. I'm stationery now
2 one gust and I'm a flyer
2 the wind did most of it
2 this is the thinnest chair I've ever had
2 landing soon. with luck
@up.carpet
1 the carpet picked me up! literally!
1 look! a flying carpet! and ME!
1 I said please! and here I am!
1 magic way up! no stairs!
1 hello from up here! hello from a rug!
1 soft seat! great view! hi!
1 prince Clawd has arrived!
1 all the way up on a carpet! beat that!
1 make way! royal rug coming through!
1 cozy AND fast! who knew?!
1 up, up and a rug!
1 no ticket! just good manners!
1 door to door! rug to rug!
2 it does what it wants. same
2 I sat down on a rug. now I'm here
2 best way up. no legs involved
2 I didn't climb. I was carried
2 mind the fringe
2 hello. I brought my own floor
2 it knew the way. I didn't
2 somebody downstairs is missing a rug
2 warm, soft, punctual. unlike me
2 I could arrive like this every day
2 don't get up. I didn't
2 it flies. I sit. fair deal
2 smooth ride. no crumbs. almost
@up.bubble
1 don't sneeze! don't sneeze!
1 look! I'm in a bubble!
1 bubble delivery! do not poke!
1 up I float! hello up here!
1 the cleanest way up!
1 I blew one too big! now look!
1 no needles, please!
1 round trip! get it? round?
1 so light! so shiny! so ME!
1 I'm the prize inside!
1 who needs stairs when you have soap?!
1 careful! fragile! that's me!
1 floating in! slowly! wave at me!
2 quiet in here. nice
2 I'd come out, but it's cozy
2 don't touch the wall. it's all wall
2 so thin. so high up. hm
2 I came by soap
2 nobody move a finger
2 I'm coming up like a good idea
2 it smells clean. for once, so do I
2 slow. round. I like this elevator
2 put the pin down, whoever you are
2 I arrive in one piece. that's the plan
2 I'll be a bit damp when I get there
2 my umbrella broke. so, this
@up.pigeon
1 his name is Kevin!
1 up we go! good bird! GOOD bird!
1 I came by pigeon! nobody else does that!
1 flap, flap, hello!
1 two cookies for the pilot!
1 make room! bird coming in!
1 it was his idea! and mine!
1 nonstop from the little screen!
1 coo! that means hello up here!
1 he takes passengers! who knew?!
1 front row! feathers everywhere!
1 my own airline! one bird big!
1 don't show him any bread!
2 paid in crumbs
2 he was going this way anyway
2 the driver is a pigeon. don't stare
2 soft seat. strong smell
2 he doesn't use the stairs either
2 I asked for a chair. I got a bird
2 we stopped twice for bread
2 hello. he does the flapping
2 don't mention food. we're in the air
2 good bird. bumpy bird
2 I hold on. he doesn't notice
2 he only looks lazy
2 half taxi, half pillow
@up.hopper
1 boing, boing, all the way up!
1 one BIG bounce from the little screen!
1 up! I made it! one more! up!
1 BOING! hello!
1 who needs a ladder?! not me!
1 it only goes up! and down! mostly up!
1 special delivery! bouncing!
1 hold on, ears! here we come!
1 ten little hops and one GIANT one!
1 I'm the elevator now!
1 look at me bounce! LOOK!
1 straight over the edge! BOING!
1 ta-daaa! on a ball!
2 this has no steering either
2 my lunch got here before me
2 up. down. hello. down
2 I came by ball. don't laugh
2 one good bounce saves a hundred steps
2 everything jiggles. hello
2 the ball wanted to come up here
2 I'm only here half the time
2 stop the ball. I've arrived
2 it's a chair with ambitions
2 that was a big one. no more today
2 the stairs laughed at me. so I did this
2 hello. hello. one for every bounce
@up.mole
1 took a wrong turn!
1 surprise! from BELOW!
1 I dug all the way up! by PAW!
1 is this the big screen? YES!
1 knock knock! coming through the floor!
1 shortest way up! through the dirt!
1 phew! light! I missed you!
1 I dug a tunnel! it goes home!
1 hello! don't step on me!
1 excuse the mess! I'm in a hurry!
1 up I pop! like toast!
1 no stairs! no rope! just shovel!
1 am I in the right place? close enough!
2 who puts a screen here
2 I was looking for the kitchen
2 don't mind the hole. it's mine
2 wrong exit. I'll take it
2 up through the floor. as one does
2 so this is where the tunnel ends
2 I met three worms. they say hi
2 fresh air. and you. good
2 I followed the warm spot
2 a bit dusty down there
2 sorry about your floor
2 the stairs were busy
2 hello. dirt and all
@down.ride
1 bye! I know the way!
1 this one goes down!
1 next stop, the little screen!
1 I'm off! don't touch my stuff!
1 I'll be back! in something bigger!
1 all aboard! destination, downstairs!
1 my ride is here! bye!
1 wave! come on! wave at me!
1 no walking for heroes!
1 so long, big screen!
1 I'm leaving in STYLE!
1 downstairs! and step on it!
1 watch this exit!
2 back before I get hungry
2 no walking today
2 I'm taking the easy way down
2 wake me when we get there
2 bye. keep my spot warm
2 one for downstairs, please. me
2 I could walk. I could also not
2 don't miss me too much. a little is fine
2 time to go. my ride is waiting
2 I'll be on the little screen. knock first
2 goodbye. this way I don't need legs
2 down we go. gently, I hope
2 it's faster than the rope. I checked
";
  // short lines of stories that are not finished yet (none at the moment).
  const string PLAY2 = @"
";
}
