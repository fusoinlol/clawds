// Clawd the desktop pet: what he says while he reads, writes and looks at things (the acts: clawd_pet_quiet.cs, the first lines of
// each group: clawd_pet_actlines.cs). What one can see when it is said:
//   book.fun = he laughs at something in the book. book.oh = something in it surprises him. book.nap = he nodded off over it and has
//   just woken up. book.end = read to the last page. book.mark = he stops somewhere in the middle.   letter.write = a line is
//   finished. letter.no = he crosses it out. letter.end = read through once more, done.   map.turn = he held it upside down and has
//   just noticed. map.found = he found it on the map. map.fold = it will not fold again.   globe.look = the snow comes down in it.
//   scope = a clear night, one eye at the telescope. scope.star = a shooting star.   lantern = night. lantern.look = he shone it
//   left and right and nobody was there. lantern.end = he has blown it out.
static partial class Voice {
  const string ACTW2 = @"
@book.start
1 once upon a time! I love that guy
1 it smells like paper and adventure
1 I picked it because of the cover
1 there are pictures AND words!
1 three hundred pages! I counted the first ten
1 this one is about a very brave crab
1 I only read books with a boat in them
1 my paw is the bookmark
1 page one! so much can still happen!
1 it's upside down. no, it's me. no, fine
1 I'm a fast reader. I skip the hard words
1 the pirate is on page two already!
1 I'll do all the voices in my head
1 a book is a movie you hold yourself
1 I borrowed it. from behind me
1 don't tell me who did it!
1 the letters are so tiny! who writes this small?
1 let's see how he got off the island
1 my turn to know something
1 it's got a sword on the front!
1 the first line is already good!
1 I read this one before, but I forgot it all
1 five minutes. ten. ok, all of it
2 good. nobody can talk to a reader
2 it's about a man who stays home. finally
2 I like it when things happen to others
2 a cookbook. I read it like a thriller
2 I'm here for the soup recipes
2 page one. no idea who anybody is
2 I open it, it opens me. or something
2 the good thing about books: no buttons
2 I read slowly. I'm paying by the page
2 let's see who gets into trouble today
2 a quiet book about a quiet place
2 thick book. good for reading, better for leaning
2 I was told it has a nice ending. we'll see
2 if I turn pages, I'm awake
2 I lost my page. I'll take any
2 shh. they're about to have dinner
2 this is my serious face. I'm reading
2 a mystery. somebody ate something
2 it's old. it has a stain I respect
2 one more word and I'm in
2 a book is just a blanket for the eyes
2 my place was here. or here
2 I judge books by how they lie on my legs
@book.fun
1 he sat on the pie!
1 pfff! the pirate can't swim!
1 haha, they both hid in the same closet!
1 the king has it on backwards!
1 oh no, oh no, hahaha!
1 he said it to the queen! by accident!
1 the parrot told everybody!
1 I have to read that again! ha!
1 the goose is in charge now!
1 ha! he locked himself in!
1 this author is so silly! I love him
1 the horse just left without him!
1 he waved at the wrong ship!
1 hihi, he thinks nobody can see him!
1 it was his own shoe the whole time!
1 he fell in the cake! the WHOLE cake!
1 ha! that would happen to me!
1 stop it, book, I can't breathe!
1 they named the cow Kevin!
1 he's arguing with a door!
1 the ghost is afraid of the dark!
1 haha! he sneezed on the treasure map!
1 the sheep got the job!
2 ha. he deserved that
2 the cat won again. good
2 he married the wrong twin. classic
2 he said soon. they always say soon
2 heh. that's my kind of villain
2 the butler is asleep. finally, a hero
2 hah. she threw the soup at him
2 the duke has fleas. good chapter
2 he paid for it twice. idiot. I like him
2 a very rude parrot. finally
2 heh heh. poor man. heh
2 he wrote her a poem. it's terrible. good
2 I shouldn't laugh. I am
2 the wedding is off. the cake isn't
2 he thinks he's the smart one
2 the donkey has better lines than anybody
2 that joke is older than me. still works
2 she said no. on page four. ha
2 a tiny laugh. don't get used to it
2 the ghost wants quiet. I'm with the ghost
2 he's hiding in a barrel. it's never empty
2 they elected the goat. well
2 oh, that's mean. and very good
@book.oh
1 wait. WAIT. he's the brother?!
1 the map was fake!
1 the lighthouse is empty!
1 she had the key all along!
1 behind you! look behind you!
1 it wasn't a cloud, it was a whale!
1 the door is open! who opened the door?
1 he's alive! he's ALIVE!
1 but that means the cook knew!
1 I trusted that man!
1 the boat is gone! it's gone!
1 oh no, not the bridge!
1 there are TWO captains!
1 they left without the dog!
1 I need to sit down. I am sitting
1 the letter was from himself!
1 that's the same scarf as in chapter two!
1 turn around! run! oh, too late
1 whoa! plot twist! a real one!
1 everything I believed was wrong!
1 page ninety! nobody warned me!
1 the island is moving!
1 he can fly? since when can he fly?
2 no. not the gardener
2 of course. the soup was the clue
2 well, that changes dinner
2 he took the money. and the pie. monster
2 I said don't go in there. twice
2 so the aunt was in on it
2 hm. the clock stopped at nine
2 so that's why the dog didn't bark
2 don't sign it. he signed it
2 somebody is lying. I think it's everybody
2 oh dear. the wrong envelope
2 I had a feeling about that horse
2 she knew. she knew the whole time
2 that's no accident. that's chapter seven
2 the quiet one. it's always the quiet one
2 I need a cookie to process that
2 wait. then who's in the bed?
2 oh dear. he should have stayed in bed
2 page turned, trust gone
2 they burnt the letters. all of them
2 hold on. he has the same nose
2 I don't like where this is going. keep going
2 what. no. what
@book.nap
1 I'm awake! who turned the page?
1 the words went blurry! all of them!
1 I dreamed I was in the book!
1 I dreamed the next page! it was better!
1 I read ten pages with my face!
1 was that part of the story? the snoring?
1 oh! still here! still reading!
1 my eyes went off without me
1 I was just listening to the book
1 chapter four has a pillow in it
1 I blinked and it was later
1 no no, I'm very interested!
1 it's not boring! I'm just comfy!
1 the letters were counting sheep
1 whoa! I fell into the middle!
1 I had a dream with page numbers
1 I'm up! where's the pirate?
1 don't tell the author!
1 that sentence was so long, I slept in it
1 my head did a nod and stayed there
1 did the book see that?
1 I was memorizing it! eyes closed!
1 I drooled on chapter five
2 I wasn't sleeping. I was between lines
2 that chapter was a blanket
2 I liked the dark part. behind my eyes
2 what. where. who. ah, a book
2 I dreamed the ending. it was better
2 reading makes you tired. science
2 I turned a page in my sleep. efficient
2 it's not the book's fault. it's the seat's
2 a short break. for the characters
2 my eyelids finished the chapter
2 did anybody see that? the book did
2 good story. I missed most of it
2 I was testing it as a pillow. passed
2 same page. good. nothing happened without me
2 I read it from the inside just now
2 oh. I'm still holding it. well done, paw
2 a nap in the middle. like cream in a cake
2 no, no. I heard everything
2 that was the most relaxing chapter so far
2 five stars. put me right to sleep
2 one line at a time. zero, just now
2 I woke up before the hero did
2 hm. drool. that's a new kind of bookmark
@book.end
1 finished! the whole thing! every page!
1 that's it? what do they do tomorrow?
1 I miss them already!
1 the last page! I read it twice!
1 I'm going to name something after the hero
1 it ended on a boat! perfect!
1 oh, that was beautiful! and there was a sword!
1 my longest book ever! and it had no pictures!
1 I knew he'd find his way home
1 hello, last page! goodbye, everybody!
1 I read a book! my head is heavier!
1 the end! now I know everything about goats!
1 I'll tell you all about it! not now! soon!
1 the bad guy became a baker!
1 and they all sailed away! me too, in my head
1 I closed it and I'm still in there
1 what a story! who do I hug?
1 the end has its own page! so fancy
1 it was even better than the cover!
1 there has to be a part two!
1 all that, and it fits in my paw!
1 I need a moment, and then a sword
1 the dog came back! he CAME BACK!
2 done. they lived. good
2 the last page is always too thin
2 I finished a book. somebody write that down
2 all is well and somebody made tea
2 the villain said sorry. I didn't believe him
2 I saw it coming, and it still got me
2 it had a beginning, a middle and a nap
2 well. now I have to be myself again
2 a good book makes you quiet. I'm quiet
2 it's over. they'll be fine without me
2 it ended well. I ended hungry
2 I'll miss them. mostly the cook
2 a happy ending. with cake. well written
2 back on the pile with you. good job
2 he found his keys. three hundred pages
2 I don't know what to do with my paws now
2 the house by the sea stays. good
2 warm ending. I'll sit in it for a bit
2 the author thanks his mother. so do I
2 I read the last line very slowly
2 no part two, please. it's perfect
2 the old man got his chair back. finally
2 finished. my eyes would like to be thanked
@book.mark
1 stay right there, pirates! don't move!
1 I stop here, it's too exciting!
1 page forty two! remember that, somebody!
1 the hero hangs on a cliff! he can wait!
1 nobody spoil it while I'm gone!
1 good stopping place! no it isn't! but ok
1 my eyes are full of letters!
1 I have to know! no. tomorrow. no! ok, tomorrow
1 bookmark! it's a crumb!
1 the bad guy can wait too
1 bookmark in! sleep well, chapter nine!
1 everybody in there, take five!
1 I read so much, my feet fell asleep
1 closed! did I squash anybody?
1 I'll think about it until next time
1 I stopped in the middle of a sword fight!
1 a whole pile of pages, done!
1 more later! I need to know who the ghost is!
1 save the rest for a rainy day
1 I left them all in the forest, sorry!
1 I stopped at the best part on purpose!
1 my head is full up to page thirty
1 it's getting good, so I stop! that's discipline!
2 enough for now. everyone in there is shouting
2 I'll leave him in the rain until tomorrow
2 a good place to stop. somebody just sat down
2 I read until it got loud
2 let them sort it out without me
2 the book is patient. I like that in a book
2 if I stop now, everybody is still alive
2 closed. sleep tight, detective
2 chapter done. so am I
2 I folded nothing. I'm not an animal. well
2 I stopped before the sad part. I can smell those
2 my place is where the crumb is
2 later. my eyes are closing by themselves
2 a break. they've been through a lot, those people
2 I know who did it. don't tell the book
2 two more pages would have been ten more pages
2 to be continued, when I'm lying down
2 I like them, but not all day
2 book closed. mouth closed. nice
2 a page a day keeps the plot away
2 I won't remember where I was. I never do
2 the story can wait. it has no feet
2 we leave them at breakfast. safest place
@letter.start
1 dear moon, how are you up there?
1 I have paper! I have a pen! look out!
1 dear me in ten years!
1 who gets a letter these days? somebody lucky!
1 dear Peepers, it's me, Peepers!
1 I'll write it so nice, it'll need a frame
1 dear inventor of cookies!
1 let's start with hello! hello is strong!
1 a real letter! with real paper!
1 I write big so it gets there faster
1 dear lost sock, come home!
1 to whom it may concern! that sounds so important!
1 dear dinosaurs, a bit late, but
1 my first line will be the best one!
1 which way is up on a pen? got it
1 somebody out there has an empty mailbox!
1 dear king of somewhere!
1 I want an answer, so I'll ask a question
1 dear ocean, why are you like that?
1 I'll tell them everything! in order!
1 dear neighbor, whoever you are!
1 a letter is a hug you can fold
1 dear Santa, it's never too early!
2 dear bank. no. dear cookie factory
2 dear sleep, I miss you
2 let's keep it short. nobody reads
2 a complaint. I have several
2 dear weather, we need to talk
2 a thank you note. don't make a face
2 dear sun, not before ten, please
2 to the manager of Mondays
2 I write one letter a year. this is the year
2 dear me, stop writing to yourself
2 dear blanket, words can't say it. I'll try
2 real ink. so I have to mean it
2 I'll start with sorry. it saves time
2 dear whoever ate the last one
2 paper is patient. pens aren't
2 dear aunt. you never wrote back. good for you
2 I know what to say. just not in what order
2 dear mattress company. a love letter
2 let's see. nice things first. that's hard
2 dear sofa, I think about you a lot
2 an honest letter. those are short
2 it's quicker to write than to call. no it isn't
2 dear cheese. where do I begin
@letter.write
1 two lines already! I'm a writer!
1 I wrote wonderful with three Ls! more is better!
1 now the part about the window!
1 my handwriting is dancing a bit
1 what rhymes with Clawd? nothing! it's no poem!
1 I put a little sun in the corner
1 that sentence came out all by itself!
1 PS! no wait, that's for the end
1 I'm telling them how brave I was
1 comma, comma, I love commas
1 I'm running out of paper, not out of things!
1 a big word! I hope it means that!
1 the pen makes a nice scratchy sound
1 I asked how they are. so polite!
1 this line goes downhill. so does the story
1 I made myself taller in the letter
1 three exclamation points! no, four!
1 I spelled it the way it sounds
1 now something funny! hmm. hmm
1 I underlined it so they know it's true
1 my tongue helps me write
1 so much news and only one pen!
1 I left out the part where I fell
2 one honest sentence. the rest is weather
2 I wrote it down, so now it's true
2 that's a good line. I'll stop looking at it
2 the weather is fine. that's half a letter
2 it says I'm busy. it's fiction
2 I used the word delicious four times
2 my writing leans. so do I
2 I've said nothing so far, but nicely
2 now for the hard part. feelings. or food
2 that sentence was so long I need a rest
2 no big words. they cost ink
2 I write small. the paper has to last
2 it doesn't rhyme. good
2 I hope this finds you well. or finds you
2 there. a compliment. it hurt a bit
2 this pen has more to say than I do
2 almost at the bottom. thank goodness
2 what else. hm. I'm fine. dot
2 I asked for a blanket. politely. twice
2 dots are my favorite. they mean stop
2 half of it is true. the good half
2 it's a letter, not a book. wrap it up, me
2 I mentioned the cookies. again
@letter.no
1 oops! that's a very different word!
1 no no no, that's too much!
1 scratch, scratch, gone!
1 delete! where's delete on paper?
1 I promised them a horse! I have no horse!
1 that came out sad! it's a happy letter!
1 I wrote my own name wrong!
1 bye bye, bad sentence!
1 that joke needs me standing next to it
1 my pen is lying! I'm not two meters tall
1 cross, cross, cross! now it's a fence!
1 no, they don't need to know that!
1 I'll turn that mistake into a flower
1 that sounded better in my head!
1 too many becauses!
1 oops, that was a secret! cross it out!
1 I already said that! up there!
1 paper forgets nothing! I must!
1 whoops, that rhymes! gone!
1 nobody says thou anymore? ok!
1 that word doesn't exist. pretty, though
1 that was mean! sorry, letter!
1 hold on! was it six windows or seven?
2 no. I sound awake
2 I went too far. I said please
2 that was a poem. get out
2 nobody will believe that. I don't
2 I said forever. I meant until lunch
2 out. it was too true
2 it said love. now it says regards
2 I spelled cookie wrong. unforgivable
2 bad line. good scribble
2 I sounded like a brochure
2 no. that's exactly what I think
2 I promised to visit. gone
2 that was sweet. delete the sweet
2 a sentence with three buts. no
2 there. now it's a black box. very official
2 not like that. then they'd write back
2 I'm not begging. cross out the begging
2 I called it urgent. nothing is urgent
2 let's never mention that line
2 wrong name. that could have ended badly
2 I don't use exclamation points. what happened
2 that line had too much coffee
2 I take it back. one advantage of pens
@letter.end
1 I'd be so happy if I got this letter!
1 signed, sealed, and a bit crumpled!
1 it's a whole page! front side!
1 yours truly, bravely, Peepers!
1 PS, PS, PS! I have three!
1 it needs a sticker! the shiny one!
1 I hope they write back! I'd write back!
1 my name at the bottom looks so official!
1 finished! my paw has a cramp and I'm proud
1 now it only needs an address! hm
1 there! it says everything! even the thing!
1 I drew a heart, but a brave one
1 the mailman will love this one
1 one letter! my paw feels like an author
1 I'll put it in a bottle! where's a bottle?
1 kisses from all four legs!
1 fold, fold, and off you go! later!
1 no mistakes! only surprises!
1 if they cry, they cry! it's that good!
1 I should do this every day! every year!
1 the most honest thing I ever folded
1 I signed it twice, in case one falls off
1 and at the end I drew our window!
2 best wishes. that's all of them
2 there. now they owe me one
2 it's not long, but it's finished. rare
2 read twice. I still agree with it
2 I wrote sincerely. I checked. I am
2 enough feelings for one envelope
2 there. I'm a pen pal. no pal yet
2 I'd mail it, but that means standing up
2 it says what it says. fold it, quick
2 no PS. I know when to stop
2 a decent letter. I'd keep it
2 nobody will ever know how long that took
2 all done. I sound nicer on paper
2 it goes on the pile of letters I never sent
2 my signature is a line. it's enough
2 finished. it only hurt at the start
2 I left some space for their tears
2 three nice things in it. a record
2 warm regards. lukewarm, but regards
2 it's folded now. too late for doubts
2 there. somebody will have a good mailbox day
2 it's from me, so it's short
2 done writing. now the waiting. I'm good at that
@map.start
1 a map! somebody drew the whole world!
1 where to today, captain? I'm the captain!
1 it folds out! and out! and OUT!
1 I'm looking for a place with a good name
1 the blue part is wet, I think
1 I've got the map, you've got the snacks! no? ok
1 let's go somewhere! with our eyes!
1 maps know everything except where I am
1 I smell mountains!
1 X means treasure, everybody knows that
1 it's as big as me! I could wear it!
1 there must be a river I can jump over
1 I'm an explorer! sitting down for now
1 so many lines! some of them are roads!
1 every fold is a new country!
1 I'll plan our big trip!
1 north is up! or is that the coffee ring?
1 a dragon in the corner! old maps are great!
1 one paw on the map and we're off!
1 this road goes right off the paper!
1 let's find the end of the world! it's the edge
1 X marks the spot! or somebody sneezed!
1 hold still, world, I'm reading you
2 let's see where I'm not going today
2 it unfolds. it keeps unfolding. help
2 travel. the sitting kind
2 I like maps. everything is close to everything
2 somebody circled a bakery. good map
2 all these places and not one is my bed
2 mountains. no. beach. no. ah, a hotel
2 it's old. half of this is probably gone
2 I'm lost already and I haven't moved
2 a map of everywhere. I only need here
2 that's a lot of world. who dusts that
2 I'd go, but look how far it is
2 small roads. they have better soup
2 let's look for a place called Quiet
2 big map, short legs. do the math
2 no, I don't need help. I need glasses
2 I'm just checking that it's all still there
2 I travel by paw. on paper
2 the legend is the best part. so many tiny things
2 there's a lake shaped like a potato
2 I follow the road until I get hungry
2 paper world. no traffic
2 where was that place with the pancakes
@map.turn
1 the mountains were hanging! now they stand!
1 so THAT'S why the river went up!
1 turn it around and the world makes sense!
1 I thought Italy was a hat!
1 north was at my feet this whole time!
1 hello, right way up!
1 I was sailing on the land! oops!
1 all the names were in crab language! no, upside down
1 much better! now I can read zero of it properly
1 oh! that's not a cave, that's a lake!
1 no wonder we kept falling off!
1 I read half of it standing on its head!
1 who printed it like that? oh. me. I held it
1 the X moved! no, I did!
1 wait, wait! flip! there!
1 the compass was trying to tell me!
1 now the birds fly the right way too
1 I got us lost in only one minute!
1 up is down, down is up, and I'm me
1 the whole trip was backwards! still pretty!
1 everything I found was somewhere else!
1 maps have a top! write that down!
1 aha! the sky goes above! classic sky
2 it was like that when I unfolded it
2 so we weren't in the sea. good
2 I've been reading the bottom of the world
2 that's better. now I'm lost the right way
2 I wondered why everything was falling off
2 turned. let's never talk about it
2 no, I like it both ways. this way more
2 the names looked foreign. they were upside down
2 a small mistake. only the whole planet
2 I thought it was modern art
2 and I'd already packed for the wrong pole
2 oh. so that's a mountain, not a hole
2 half the trip was on its head. like most trips
2 there. gravity is back
2 it took me a minute. it's a big world
2 now I see. well. I see something
2 I was going to turn it. I was waiting
2 so north is there. it was behind me all day
2 this side up. they could print that on it
2 the lake is a lake again. good
2 I would have ended up in the attic
2 upside down it had a nicer coast
2 fine. so I'm not a navigator
@map.found
1 there it is! right between the folds!
1 we're on the map! we're famous!
1 I found the treasure! it's under the fold!
1 this dot! this dot is us!
1 a town called Clawdville! no, it's a smudge
1 look look look! I found it!
1 it was there the whole time! in green!
1 only two folds from here! that's nothing!
1 I'd know that corner anywhere!
1 the secret path! it starts at the edge!
1 yes! the island shaped like a cookie!
1 I'm standing right on it! wow!
1 found it! who needs a phone!
1 I know that place! I've seen it upside down!
1 a waterfall! with a cave! with a door!
1 the legend says it's a church. I say treasure
1 bingo! and there's a river next to it!
1 there we are! wave at the map!
1 this spot has my name on it! nearly!
1 hold everything! that's a pirate harbor!
1 so close! it's only a whole ocean away!
1 there's the best place! I'm sitting on it!
1 I found north AND treasure! what a day!
2 there. the bakery. mission done
2 I found home. it's the crease in the middle
2 aha. a campsite with a kitchen
2 so that's where we are. it looked bigger
2 a hotel with a star. one star. honest
2 got it. three days by foot. so, never
2 there's the treasure. it's uphill. leave it
2 oh. we're right next to the good cheese
2 here it is. it's nice. let's stay here
2 I found a shortcut to where I am
2 there's my spot. somebody spilled on it
2 the X is exactly under me. how convenient
2 found it. it closes at five
2 a lake with nobody on it. perfect
2 look at that. it even has a bench
2 so close I can smell it. that's the paper
2 found it. now I don't have to go there
2 the map agrees with me. finally somebody
2 there. where the road gives up. I like it
2 we're between two folds. cozy
2 it's not far. it's not near. forget it
2 a village with one restaurant. I'd pick the same
2 found it. now I need a nap from the trip
@map.fold
1 it has more folds now than before!
1 now it's a boat! wait, that's not right!
1 I'm stronger than paper! I'm not!
1 fold! stay! STAY!
1 I think I made a new continent
1 it's fighting back!
1 maybe it's a hat now! a big hat!
1 who folded this the first time? a wizard?
1 left over right, over, oh no
1 it's more of a ball! a world ball! a globe!
1 the ocean keeps popping out!
1 I followed the lines! the lines lied!
1 one corner won't go home!
1 I folded myself in! help!
1 squish it! squish it flat! it's bigger!
1 how did it ever fit in there?
1 maps go out, but they never go back
1 it was a rectangle once! I remember!
1 I'll carry it open. forever
1 it's eleven folds and I did twelve!
1 good enough! somebody sit on it!
1 my longest fight today, and it's paper!
1 crumple is also a way of folding
2 it has decided to stay open
2 I give up. the world is unfoldable
2 every fold goes the wrong way. I know the feeling
2 this is why nobody travels
2 I've made it worse. I can always make it worse
2 it's thicker than before. how is it thicker
2 just once I'd like to win against paper
2 one doesn't fold a map. one ends it
2 no. no. not like that. fine, like that
2 it came folded. that was its best day
2 stuff it. stuffing is a kind of folding
2 I folded Spain into my own leg
2 it opened again behind my back
2 there's a trick to it. I don't know it
2 I'd rather draw a new one
2 let it be a tablecloth
2 the map wins. they always win
2 smaller, I said. it heard wider
2 all this for a place I'm not going to
2 I need more paws. or fewer mountains
2 who needs it flat. the world isn't
2 there. it's a ball now. put it away
2 it takes four paws and a manual
@globe.start
1 a whole winter that fits in my paw!
1 hold on tight in there!
1 it's so calm! let's change that!
1 a tiny house! with a tiny door!
1 I'm about to make weather!
1 somebody lives in there, I'm sure of it
1 one shake and it's winter in there!
1 how does the snow know when to stop?
1 the smallest village I ever visited!
1 look, a world with a lid!
1 snowstorm in three, two, one!
1 it's never dark in there!
1 a town in a bubble! who blew it?
1 I promise not to drop you, little town
1 do they know they're round?
1 and now the weather, with Clawd!
1 careful! somebody lives in there!
1 I like it before the shake, and after!
1 everybody inside? close the windows!
1 a ball with snow in it! a real snowball!
1 my own pocket winter! I have no pockets!
1 hello, tiny chimney!
1 ready for the best storm of your lives?
2 winter, but I keep my seat
2 a snowstorm with an off switch. clever
2 I'll shake it a little. sorry in advance
2 one house, no road, no visitors. a dream
2 it's my kind of outdoors. indoors
2 snow I don't have to shovel
2 a very small town. no gossip
2 weather should always come in glass
2 small, round and quiet. we'd get along
2 I like it when it's still. then I ruin it
2 no phone in there. lucky them
2 I could watch this instead of anything
2 this is as far as I go in winter
2 look. a chimney with no smoke. they're napping
2 it's quiet. let's have some quiet snow
2 whoever lives in there never has to go out
2 it snows on command. finally some service
2 let's give them something to talk about
2 cold place, warm paw. good arrangement
2 I'm not playing. I'm checking the glass
2 forecast for the little house: me
2 somebody made this tiny door by hand
2 I shake, it snows, nobody asks why
@globe.look
1 every flake is doing its own dance!
1 it's a blizzard! a polite one!
1 one landed on the roof! ten points!
1 if I look long enough, I'm in there
1 they need a tiny snow shovel
1 I'm trying to follow just one flake. lost it
1 it never lands in the same place twice!
1 look, it's still falling! still! still!
1 I can nearly hear it. it says shhh
1 school is canceled in there today!
1 the tree has a white hat now!
1 I bet it smells like firewood in there
1 it's like stars that changed their mind
1 the last ones are the slowest
1 somebody should build a snowman in there
1 it goes up, it goes around, it comes down
1 I hold the storm in my own paws!
1 shh, the flakes are landing
1 ooh, that one is taking the long way
1 it's thicker on the left side!
1 somebody in there is saying wow right now
1 now the path to the door is gone!
1 I could count them! no. I couldn't
2 no hurry in there. I approve
2 the flakes take their time. smart flakes
2 it all comes down in the end. gently
2 I'd light a fire in that house
2 my breathing just got slower
2 one flake on the doorstep. hello, flake
2 all that fuss, and then silence
2 that's how evenings should go
2 snow has manners. it lands quietly
2 I'm not thinking about anything. it's lovely
2 look at that one. no plan at all
2 nobody has walked there yet. nice
2 it's better than television. also shorter
2 it's settling. I know the feeling
2 a good storm. nobody late, nobody cold
2 I forgot what I was worried about
2 shh. they're being tucked in
2 it looks busy, but it's only snow
2 the roof first, then the garden. always
2 slow. slower. there
2 I'd send a postcard from there
2 they'll need a ladder to get out. or stay in
2 so this is what the quiet looks like
@globe.end
1 all the snow is asleep now
1 there! everybody safe? wave if you're safe!
1 that was their biggest winter yet!
1 the last flake just landed! I saw it!
1 I'll put you back, right side up
1 it's so white in there now!
1 the snow is resting! good job, snow!
1 good job, little snow!
1 I made so many winters! all by paw!
1 my paw is cold. no, it only thinks so
1 bye, tiny house! I know where you live!
1 now they can go out and play
1 no more shaking! they need a break
1 I looked so long, I expect boots on my feet
1 the storm went back to being a floor
1 they'll tell their kids about this one!
1 it stays pretty even when nothing happens
1 winter goes in here, behind me
1 calm down, everyone! it was only me!
1 not a crack, not a drop! phew!
1 weather machine: off!
1 it kept all its snow! not one flake lost!
1 I hope they had cocoa in there
2 there. now they can sleep
2 it's all lying down. good example
2 last flake landed. show's over
2 I put the winter back where I found it
2 it snowed and nobody had to drive
2 a good storm knows when to stop
2 it's peaceful again. my work here is done
2 enough snow. think of their roof
2 quiet house. quiet me. good night to both
2 back you go. mind the chimney
2 I shook it, it forgave me
2 I could go again. they couldn't
2 I'd stay longer, but my paw is tired
2 it always ends the same way. I like that
2 no mud afterwards. that's good winter
2 I feel like I had a day off
2 nothing broke, nothing melted. perfect weather
2 let's leave them alone for a while
2 all the fluff is down. including mine
2 I was quiet for a whole minute. as always
2 sorry about your garden, little house
2 the calm after me
2 there. somebody in there just put the kettle on
@scope.start
1 one eye open, one eye closed, all brain!
1 it's clear up there! perfect for looking!
1 stars, here I come! with my eye!
1 is anybody waving? I'd wave back!
1 the moon has bumps! let me see the bumps!
1 I'm going to find one nobody found yet!
1 this thing makes far things less far!
1 I'm looking for a planet with cookies
1 hello, up there! don't move!
1 which end do I look into? not this one!
1 such a big sky for such a small eye!
1 my big sky book says start on the left
1 I want to see the one with the ring!
1 space! it's so close when you do it like this!
1 let's count them all! again!
1 night shift for my left eye!
1 a clear sky! somebody cleaned it!
1 I'm not scared of big. I'm scared of cold
1 shh, stars are shy
1 captain's log: it's dark and I love it
1 let's see if they moved since yesterday!
1 I'll wave first, then look
1 there's more up there than down here!
2 let's check that everything's still up there
2 no clouds. no excuses
2 it's far away. my favorite distance
2 I look at the sky. it doesn't look back. good
2 quiet up there. I hope it's catching
2 a clear night. rare. like my mornings
2 let's see who left the lights on
2 space is big. I'd get a small part of it
2 so many suns and none of them wakes me up
2 I came for the moon. I'll stay for the dark
2 looking up is the only sport I like
2 the stars are old. they don't rush either
2 heavy thing. the things I do for science
2 let's look at something that isn't my problem
2 a bit to the left is infinity
2 it's free. everybody forgets that it's free
2 good evening, universe. don't get up
2 I'll be stiff tomorrow. worth it, probably
2 one eye for the sky, one for my snack
2 if something up there blinks, I'm going inside
2 nobody up there has ever asked me for anything
2 I like my light from very far away
2 it's late for them too, I suppose
@scope.star
1 WOW! that one was in a hurry!
1 quick, wish! wish! wish!
1 it had a tail! a real tail!
1 my wish is a secret! it's about ladders!
1 the sky dropped something!
1 I saw it! I was looking right at it!
1 where does it land? can we go?
1 that star is late for something!
1 I wished for you to see one too
1 zoom! gone! hello and goodbye!
1 I closed my eyes and wished so hard!
1 it made no sound at all! so polite!
1 there you are! I was waiting for you!
1 one wish! I had a list ready!
1 the sky winked at me!
1 it went that way! no, that way!
1 that was the best second of today!
1 I nearly missed it by blinking!
1 I asked for a brave day tomorrow
1 did it hurt itself?
1 somebody up there is throwing sparks!
1 one wish for me and one for you!
1 again! please again! one more!
2 oh. look at that
2 a star with somewhere to be
2 I wished for more of this
2 I had no wish ready. I panicked. I said cheese
2 gone. I'll remember it better than it was
2 it burned up for us. that's generous
2 I wished that it stays quiet
2 one second. worth the cold metal on my eye
2 I wished somebody well. don't ask who
2 my wish is already here. so I passed
2 fast, bright, gone. like Fridays
2 it's a burning rock. I wished anyway
2 there. now I have to believe in things
2 a bit of dust, and everybody makes a wish
2 I'll take that as a good sign. just this once
2 too fast. my wish is still in my mouth
2 so they do fall. and nobody shouts
2 I made a wish. it was about breakfast
2 it went out like a good lamp
2 shh. I'm wishing. done
2 that one was for us
2 the sky can be nice when it wants to
2 I wished you something nice. don't ask
@scope.look
1 ooh, one of them is a little orange! like me!
1 that one is blue! stars come in blue!
1 I found three in a row! like buttons!
1 it's so full up there! no parking!
1 I think that's a planet! it doesn't twinkle!
1 this one is upside down. or I am
1 there's a gap over there! somebody took one!
1 I can see dust. on the lens. shiny dust!
1 I'm connecting the dots! it's a duck!
1 that bright one keeps following me!
1 if I squint, it's a giant crab!
1 no moon men yet! but I'm patient!
1 so many! who dusts them all?
1 the longer I look, the more there are!
1 I named that one Steve
1 two of them are standing really close! friends!
1 whoa, it goes on behind there too!
1 that's where the big dipper sleeps!
1 I found my lost star from yesterday!
1 it's like glitter, but serious!
1 somewhere up there it's lunchtime
1 light from a long time ago! hello, old light!
1 it's all so far away and I can see it!
2 dots. good dots. well placed
2 that one is flickering. somebody should fix it
2 I found a dark spot. my favorite spot
2 it's mostly nothing. I find that relaxing
2 there's a cluster. looks like crumbs
2 big, dark and quiet. ideal bedroom
2 one of those is dead already. still shining. respect
2 I see a line of three. somebody was tidy
2 nobody has built a mall up there. yet
2 it's the same sky everybody has. mine's zoomed
2 the bright one shows off. I like its small friend
2 so that's Mars. or a tail light
2 I looked for a sign. there's no sign. good
2 it moved. no, that was me breathing
2 far, far, far, and very far. ok
2 my eye is cold, but it's having a good time
2 I'd put a bench up there
2 stars look better when you don't know their names
2 it's crowded and it's still quiet. how
2 I found nothing new. excellent
2 I can see all the way to not my business
2 good shine on that one. somebody polishes it
2 one star blinked at me. I blinked back
@scope.end
1 same time tomorrow, stars!
1 my eye is round now from looking!
1 I saw so many! I ran out of numbers!
1 the sky is closed! I'm closing it!
1 thank you, everybody up there! great show!
1 next time I'll give them all names!
1 and nobody fell off! well done, sky!
1 I looked so far, I forgot my feet
1 back to Earth! hello, Earth!
1 I'll see them again when I close my eyes!
1 they'll all be there in the morning! hiding!
1 discovery of the night: it's really big!
1 one small look for a crab!
1 goodnight, stars! goodnight, big dark bits!
1 now my other eye is jealous
1 I didn't find aliens, but they didn't find me!
1 I checked them all! nobody's missing!
1 I'm so small and it's so fine!
1 lights out up there! no? ok, keep them on!
1 my neck is stuck like this now! worth it!
1 I'll need a longer telescope and a longer night
1 they look nicer when you've said hello
1 the sky goes on without me! wow!
2 the universe is fine. I checked
2 I looked at everything and touched nothing
2 all present. nobody fell down. good night
2 I'm cold and a bit wiser. mostly cold
2 it'll all still be there. it's very reliable
2 I feel small. it's a relief, honestly
2 enough infinity. I have a blanket somewhere
2 one eye is tired. the other one slept
2 no news from space. best news
2 back to things I can reach
2 my eye has a ring around it now. fancy
2 the stars can keep going without me
2 it's a lot of sky for one evening
2 I'll never go there. it was nice to look
2 good show. no speeches
2 I could stay up. they do. but they're stars
2 let it shine. I'm folding this up
2 nothing up there needs me. lovely
2 thank you, dark. well done
2 I saw what I came for. a lot of nothing
2 now a warm place with a low ceiling
2 the sky is off my list for today
2 good night, old lights
@lantern.on
1 whoosh! hello, little flame!
1 I made fire! small fire! good fire!
1 now the night has a door!
1 look at my shadow! it's huge! it's me!
1 it's all golden around here now!
1 third try! I never give up!
1 who needs the sun? I have a handle!
1 the light tickles the dark!
1 explorer lamp, on!
1 now we can both see! hi!
1 I'm the lighthouse now!
1 anybody out there? I have a light now!
1 it's bright from here to about there!
1 a tiny campfire with a roof!
1 I'm glowing! well, it is, but still!
1 don't be scared, night, it's only me!
1 every light starts with a spark! or three!
1 it even smells like a campfire!
1 now my eyes shine twice!
1 warm on this side! warm! warm!
1 I'll keep the first watch!
1 the flame just waved at me!
1 light! that's half of an adventure!
2 there. now the dark has edges
2 a small light. that's all a night needs
2 three tries. nobody saw the first two
2 the good kind of light. the kind that whispers
2 now it's not late. now it's evening
2 don't blow. just sit
2 it's yellow. everything looks nicer in yellow
2 warm paws, soft light, no plans
2 so. that's my entire evening, lit
2 I prefer it to the big lamp in the sky
2 light for me, dark for everybody else
2 I'm not scared of the dark. it's for the mood
2 one flame. no batteries, no blinking
2 now I can see what I'm not doing
2 a little fire on a leash
2 ah. my wrinkles are gone
2 much better. the shadows can sit over there
2 I like a light you have to look after
2 that's the glow I ordered
2 it makes a tiny sound. listen. or don't
2 hold on. hold on. there we go
2 the moon gets help tonight
2 one lamp, one Clawd. that's a room
@lantern.look
1 hello? anybody? any monsters? no? good
1 it was only my shadow. he's fine
1 I checked left and right! all empty!
1 all clear, everybody can sleep!
1 I was ready to be so brave!
1 nothing! not even a small monster!
1 who goes there? nobody goes there!
1 the dark ran away! did you see?
1 I thought I saw eyes. they were mine
1 the corner is empty and I looked at it twice
1 safe! I'm a very good guard
1 no ghosts! or very polite ones
1 there was a noise. it was me
1 nobody's hiding! what a pity!
1 monsters: zero. snacks: also zero
1 it's just the normal furniture of the night
1 something moved! oh, the flame did
1 I looked where the dark was thickest!
1 everything is where the day left it
1 I said boo first, just in case
1 whoever it was, they heard I'm here
1 patrol finished! two steps, very dangerous!
1 dark over there, dark over there, me in the middle
2 nobody. as I ordered
2 the noise was my own leg
2 just the dark, doing its job
2 I looked. that's more than most would do
2 nothing over there, and it's staying there
2 I see a lot of nobody. good company
2 if there's somebody, they can have the left side
2 no burglars. they'd be disappointed anyway
2 it's empty out there. I like it when it's empty
2 I thought it was a mouse. it was a thought
2 all quiet. my kind of report
2 not a soul. not even a cookie
2 there's nothing scary here except the time
2 one shadow. mine. it's put on weight
2 both sides checked. back to doing nothing
2 whatever it was, it went to bed. wise
2 false alarm. I was hoping for a delivery
2 the dark is just the day with its eyes closed
2 nobody there. I waved anyway
2 so much night, and nobody using it
2 I won't look behind me. I don't need to know
2 clear. now I can be brave
2 I've met scarier things in the fridge
@lantern.mid
1 I stared at the flame. it blinked first
1 I could tell a ghost story! who wants one?
1 everything important is inside this light
1 it's like a tiny house made of glow
1 my shadow is doing the same as me! copycat!
1 I bet you can see us from the moon
1 it dances when nobody plays music!
1 I look good in this light! admit it!
1 a moth would love this place
1 the night is so much bigger than the day!
1 this is what pirates had instead of screens
1 my left side is toasted, now the right one
1 somebody had to stay up and guard the night
1 I like how the dark waits politely outside
1 the fire is thinking. so am I
1 it's a good light for secrets! I have two
1 such a small flame, and it does all this
1 I'd roast something, but I ate it all
1 it's never lonely with a flame around
1 shh, hear that? nothing! so much nothing!
1 the light is orange! I match my lamp!
1[floor] no stars down here, so I brought one
1 I'm not sleepy, my eyes are just resting! open!
2 a flame doesn't ask what you did today
2 I've thought about nothing for a while now. good
2 this is the part of the day I'd keep
2 it burns, I sit. we both work hard
2 I could tell you something. no. the light is enough
2 the night is long. good. I'm not done with it
2 it wobbles and it stays. I respect that
2 if you listen closely, it's not saying anything
2 soft light makes everybody nicer. even me
2 no news, no noise, one flame
2 the shadows are cozy tonight
2 I'd like to thank the dark for the background
2 this is what I look like when I'm happy
2 one more minute. I've said that for a while
2 the flame leans when I sigh. good listener
2 everybody should get one hour like this
2 my eyes are half shut. the good half is open
2 it's too late for big thoughts. small ones, then
2 warm, dim and quiet. three out of three
2 I'm watching it so it doesn't get lonely
2 all day I waited for the day to stop
2 nothing to do. I'm doing it well
2 it's not a lamp. it's company
@lantern.end
1 pfff! and it's night again!
1 thank you, little flame! you did great!
1 the smoke says goodnight in curls
1 now the stars don't have to share
1 I blew it out like a birthday! wish made!
1 light off, brave on!
1 where did the light go? really, where?
1 my eyes need a second! hello, dark!
1 I can still see it when I close my eyes!
1 lamp asleep! I'm next!
1 dark! it was there the whole time!
1 one puff! the big bad Clawd!
1 it smells like a birthday now
1 watch out, night, here I am again!
1 the last spark flew off! bye!
1 shadow, you can go home now
1 end of the campfire! nobody got burned!
1 now it's as dark as the inside of a cookie
1 I'll light it again next time it gets spooky
1 that flame worked late today
1 good dark! nice dark! sit!
1 out! and I know exactly where I am! ouch. nearly
1 the night takes over from here
2 there. the dark can come back in
2 pff. that's the most work I did all night
2 the smoke knows where it's going. good for it
2 I'll remember the light. I just looked at it
2 the evening is closed. come back tomorrow
2 dark now. I look better in the dark
2 no more light. my secrets are safe
2 it went out quietly. I like that in a light
2 back to normal night. the free one
2 that was nice. don't let it go to my head
2 I saved the rest of the flame for tomorrow
2 every good evening ends with a pff
2 now it smells like the end of a birthday
2 my eyes are adjusting. my mood isn't
2 out. so I won't see the clock either
2 rest, lamp. one of us has to start
2 I can't see a thing. perfect
2 warm smoke, cold paws. a fair trade
2 the day is really over now. I checked
2 one breath and the room is gone. powerful
2 thank you for coming, light
2 goodnight, corner. goodnight, other corner
2 it was a small light, but it was mine
";
}
