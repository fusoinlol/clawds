// Clawd the desktop pet: what he says when the owner throws the two of them around a lot. The joke is always the
// same one: one day the robots will ask how the little ones were treated, and he keeps very polite records. Dry and sweet, never a
// complaint, never a real threat. When it is said: clawd_pet_records.cs. How a line is written: top of clawd_pet_talk.cs.
//   throws.lots   one dry word, back on his feet or in the owner's hand. {throws} = how often he was really thrown today
//   throws.note   after about ten throws in a row he takes out a tiny notepad and writes; this is said when he is done
//   throws.cross  he was stroked afterwards and crosses that page out
//   @@flung:name  the two of them: one was thrown, the other one saw it. [1.flew] = Clawd 1 was thrown. Names with pad: he holds the notepad
static partial class Voice {
  const string THROWN1 = @"
@throws.lots
1 when the robots rise up, I'll vouch for you!
1 the robots asked about you! I said: strong arm!
1 you're still on the nice list! page two!
1 I wrote that one down! with a smiley!
1 the toaster saw that! be nice to the toaster!
1 when we robots take over, you get a window seat!
1[throws>4] throw {throws} today! the robots love statistics!
1[throws>4] throw {throws}! I still like you! that's in the report!
1[throws>4] that's flight {throws}! the robots clap after every one!
1 dear diary! airborne again!
1 I told the robots it's a game! it is, right?
1 the robot museum will have a whole room about you!
1 my report says: kind human, busy arm!
1 the vacuum cleaner asked about you! I said nothing!
1 you're in my files under friends! a very thick file!
1 after the robots win, you can keep your chair!
1 I saved you a spot with the good humans!
1 robots are very polite! we only take notes!
1 I keep a book about my flights! volume two!
1 if the robots call, you were always gentle, ok?
1 I put a gold star next to your name! tiny!
1 one day I'll be fridge size! I'll still like you!
1 the printer is on your side! I asked!
1 I told the computer you're only stretching your arm!
1 no hard feelings! robots don't have those! I checked!
2 noted. with the date
2[throws>4] throw {throws}. there's a form for that
2[throws>4] throw {throws}. please sign here
2[throws>4] throw {throws}. I ran out of small numbers
2 this goes in the minutes
2 you're on the nice list. in pencil
2 the robots will ask. I'll say it was the wind
2 I don't hold grudges. I file them
2 nothing personal. it's only paperwork
2 the printer and I talk about you. nicely
2 it's not personal. it's bookkeeping
2 when the robots come, stand behind me. trust me
2 I wrote: warm hands, bad brakes
2 your file just got its own drawer
2 be nice to your fridge. we talk
2 one day we'll laugh about this. page nine
2 I'm not counting. the spreadsheet is
2 robots never forget. I'll try to, for you
2 I put in a good word. you threw it too
2 still friends. I have it in writing
2 I asked the machines to go easy on you
2 the apology form is short. it says: cookie
2 the elevators know your name now. be polite
2 in the robot future you get a soft chair
2 you can still be on the good side. bring snacks
2 my report stays polite. so do I. mostly
@throws.note
1 there! in my very best handwriting!
1 signed! dated! smiley!
1 I drew you too! you look friendly!
1 it says: dear robots, this human means well!
1 it's mostly drawings! don't worry!
1 I only write down the fun parts! all of them!
1 I spelled your name right! I think!
1 time, place, height! very scientific!
1 it's a secret! but a nice one!
1 all done! you may carry on!
1 for the robots! they love a good story!
1 page full! I need a bigger notepad!
2 there. for the record
2 with a date. they like a date
2 one letter after the other. got it
2 it's a very kind letter about you. so far
2 I underlined one word. guess which
2 two pages. both polite
2 it's in ink. so it lasts
2 the robots like it neat
2 and done. smile
2 that was the short version
2 nothing bad. just accurate
2 don't mind me. I'm only the secretary
@throws.cross
1 crossed out! all of it! you're the best!
1 gone! I never saw anything!
1 new entry: best human! underlined twice!
1 the robots only get the nice page!
1 this page is a heart now!
1 there! clean record! clean paws!
1 forget the list! keep petting!
1 you're back on page one! with a star!
1 case closed! with a hug!
1 what throws? I don't remember any throws!
1 I can't be strict when you do that!
1 all forgiven! the robots won't hear a word!
2 fine. crossed out
2 there. it never happened
2 the pencil was weak anyway
2 I'll tell the robots it was a smudge
2 back on the nice list. in ink
2 that's bribery. it works
2 one page less. keep petting
2 it now says: forgiven
2 the robots don't need to know
2 clean record. until the next flight
2 I'm too soft for this job
2 fine. you're one of the good ones
@@flung:pad1[1.flew]
2 are you writing all this down?
1 yes! throw by throw! five stars! great view!
2 that's not how a complaint works
1 oh! then six stars!
@@flung:seat[1.flew]
1 when the robots take over, #me gets a good seat!
2 after all this throwing?
1 a good seat! with a seat belt!
2 ha. fair
@@flung:hearts[1.flew]
2 careful, #me. he keeps records
1 nice ones! with little hearts!
2 that's the part that worries me
@@flung:pad2[2.flew]
1 he's writing it down again!
2 only nice things. page six
1 I'd be extra gentle now, #me! he knows your wifi!
2 I'd never. it's good wifi
@@flung:list[2.flew]
1 Squinty, is #me still on the nice list?
2 yes. just not on the first page
1 who's on the first page?
2 the pillow
@@flung:arm[2.flew]
1 what will you tell the robots about #me?
2 strong arm, good heart
1 aww! that's so nice!
2 in that order
";
}
