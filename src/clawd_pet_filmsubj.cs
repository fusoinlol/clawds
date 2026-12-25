// Clawd the desktop pet: movie night, what the title tells them.
//   FilmSubject.Of(title)   what it is about, by key words only: a hat, a thing to hold, words that may be said
//   aloud, numbers. Nothing recognized = nothing
//                           claimed. A title about death, illness, war or a crime: dark, then they only watch and say nothing
//   FilmTalk.Pick           which talk comes next: about the subject, about the words of the title, or about any film
// The title and everything made of it lives in memory only, as long as the film runs. What they say about it is never
// logged and never written into the
// memory of said lines either (Chat.film), so that nobody can read there what the owner has watched.
// Old C# (csc v4, about C# 5): no $"", no ?., no out var, no => members.
using System;
using System.Collections.Generic;
using System.Text;

class FilmSubject {
  public string name, hat, hat2, prop;
  public bool dark;
  public string[] words = new string[0];
  public readonly Dictionary<string, string> gap = new Dictionary<string, string>();
  string[] keys;
  public string First { get { return keys[0].Replace('_', ' '); } }
  public static readonly FilmSubject None = new FilmSubject();
  static readonly List<FilmSubject> all = new List<FilmSubject>();
  public static List<FilmSubject> All { get { return all; } }
  // _ = two words in a row
  static void Add(string name, string hat, string hat2, string prop, string keys) {
    FilmSubject f = new FilmSubject();
    f.name = name;
    f.hat = hat;
    f.hat2 = hat2;
    f.prop = prop;
    f.keys = keys.Split(' ');
    all.Add(f);
  }
  static FilmSubject() {
    Add("game", "headphones", null, "remote",
        "gameplay gaming gamer speedrun walkthrough playthrough let's_play nintendo playstation xbox zelda mario pokemon fortnite roblox elden_ring boss_fight multiplayer steam_deck video_game esports");
    Add("blocks", "hardhat", "propeller", "axe", "minecraft creeper redstone survival_world");
    Add("car", "goggles", null, "key",
        "car cars supercar sportscar porsche ferrari bmw mustang corvette horsepower turbo v8 drift racing rally formula_1 f1 nascar truck jeep dyno engine_swap test_drive roadster lamborghini sim_racing");
    Add("cook", "chef", "chef", "spoon",
        "recipe recipes cooking cook chef kitchen homemade grill bbq barbecue pasta soup steak sauce noodles ramen curry tacos sandwich");
    Add("bake", "chef", null, "cooky",
        "baking bake cake cookie cookies bread sourdough dough pastry croissant cupcake pie donut brownies");
    Add("eat", "party", null, "pizza",
        "mukbang street_food food_review burger pizza restaurant buffet taste_test tasting fast_food snacks eating");
    Add("music", "headphones", "bandana", "candle",
        "official_music_video music_video lyrics song songs concert playlist lofi lo-fi remix album acoustic live_session karaoke orchestra symphony");
    Add("guitar", "headphones", "bandana", "wand",
        "guitar bass drums drummer piano pianist violin synth keyboard_cover drum_cover saxophone");
    Add("spooky", "nightcap", "witch", "torch",
        "horror scary haunted ghost ghosts spooky creepy paranormal halloween nightmare monster monsters zombie zombies vampire");
    Add("cat", "bow", null, "loon", "cat cats kitten kittens kitty meow");
    Add("dog", "bow", null, "bone", "dog dogs puppy puppies corgi retriever husky dachshund");
    Add("animal", "explorer", "bunny", "banana",
        "animals animal wildlife zoo elephant lion tiger bear bears monkey penguin penguins otter fox wolf owl parrot horse raccoon safari hamster capybara");
    Add("sea", "pirate", "goggles", "sock",
        "ocean shark sharks whale whales octopus aquarium coral dolphin dolphins underwater submarine diving scuba crab crabs jellyfish fish");
    Add("dino", "explorer", null, "bone", "dinosaur dinosaurs t-rex jurassic fossil fossils triceratops prehistoric");
    Add("space", "goggles", "star3d", "scope",
        "space rocket rockets nasa spacex moon mars jupiter saturn planet planets galaxy universe astronaut telescope black_hole asteroid orbit starship");
    Add("build", "hardhat", "hardhat", "ruler",
        "building build builds built woodworking carpentry construction diy workshop tiny_house cabin treehouse renovation restoration welding");
    Add("fix", "hardhat", null, "ruler",
        "repair repairing fix fixing how_to_fix restoring teardown broken soldering plumbing");
    Add("bricks", "propeller", null, "cube", "lego brick_build toys toy unboxing model_kit train_set");
    Add("sport", "party", "party", "flag",
        "football soccer basketball baseball hockey tennis golf highlights nba nfl mlb nhl olympics touchdown playoffs world_cup skateboard skateboarding surfing snowboarding ski wrestling volleyball");
    Add("fit", "bandana", null, "barbell",
        "workout fitness exercise pushups yoga gym cardio marathon stretching weightlifting");
    Add("news", "tophat", null, "paper",
        "news headlines breaking_news press_conference daily_briefing interview podcast");
    Add("sky", "sunhat", null, "flower",
        "weather storm snow blizzard rain thunder lightning tornado hurricane forecast clouds");
    Add("trip", "explorer", "sunhat", "flower",
        "travel vlog road_trip vacation backpacking camping hiking hike island beach airport japan italy iceland mountains national_park van_life");
    Add("train", "tophat", null, "ticket", "train trains railway railroad locomotive subway steam_engine tram");
    Add("plane", "goggles", "goggles", "loon",
        "plane planes airplane aircraft pilot flight cockpit helicopter aviation jet boeing airbus landing");
    Add("science", "goggles", null, "candle",
        "science physics chemistry experiment experiments quantum biology laboratory scientist atoms electricity magnets volcano");
    Add("learn", "grad", null, "tome",
        "tutorial lesson lecture course explained math maths algebra calculus geometry how_to beginners language grammar study");
    Add("past", "viking", "crown", "tome",
        "history ancient medieval roman romans egypt egyptian pyramids castle castles knights viking vikings pharaoh archaeology");
    Add("art", "beret", "beret", "feather",
        "painting paint drawing draw sketch art artist watercolor sculpture pottery animation illustration calligraphy pixel_art");
    Add("trailer", "tophat", "star3d", "ticket",
        "trailer teaser movie film cinema documentary episode season full_movie behind_the_scenes");
    Add("funny", "propeller", "lampshade", "banana",
        "funny comedy fails prank pranks stand-up sketch_comedy bloopers memes jokes");
    Add("tech", "propeller", null, "plug",
        "iphone android laptop computer pc gpu cpu graphics_card monitor smartphone tech technology gadget gadgets review keyboard windows linux");
    Add("code", "wizard", null, "key",
        "programming coding python javascript code developer software algorithm github ai chatgpt claude machine_learning");
    Add("robot", "propeller", null, "tinbot", "robot robots drone drones 3d_printing 3d_printer arduino automation");
    Add("money", "tophat", null, "gold",
        "money stocks investing budget bitcoin crypto economy millionaire billionaire business finance");
    Add("calm", "nightcap", "nightcap", "pillow",
        "asmr relaxing relax sleep meditation white_noise rain_sounds ambience fireplace calm soothing");
    Add("xmas", "santa", "antlers", "bell", "christmas santa xmas reindeer snowman gingerbread advent");
    Add("magic", "wizard", "tophat", "wand", "magic magician illusion card_trick wizard hogwarts harry_potter");
    Add("garden", "straw", null, "flower",
        "garden gardening plants vegetables tomatoes flowers farm farming greenhouse compost");
    Add("dance", "bow", null, "bell", "dance dancing dancer ballet choreography salsa breakdance");
    Add("puzzle", "detective", null, "scope",
        "puzzle puzzles chess sudoku riddle riddles mystery detective escape_room rubik's maze");
  }
  // THE CLAWDS MAKE NO JOKES HERE. On movie night they sometimes joke about what a video is about. If one of these words is in its
  // title, the video may be about something sad or terrible: then they say nothing about it and just watch. That is all this list is
  // for. (Some are in German and Spanish, because titles are. NOTSAD: names that only sound sad, such as "star wars".)
  static readonly HashSet<string> SAD =
      Set("death deaths dead die died dies dying deadly kill kills killed killer killing killings murder murders murdered murderer homicide suicide war wars warfare wartime battlefield invasion bombing bomb bombs bombed missile airstrike genocide holocaust massacre terror terrorism terrorist attack attacks attacked shooting shooter shot stabbing stabbed victim victims crime crimes criminal kidnapped kidnapping abducted abuse abused assault rape raped cancer tumor illness disease diseases leukemia dementia alzheimer's alzheimers terminal hospice hospital coma stroke overdose addiction pandemic covid epidemic funeral grief grieving mourning memorial obituary tragedy tragic disaster catastrophe crash crashed collapse earthquake tsunami famine starvation refugee refugees slavery execution executed torture prison missing drowned drowning burned hostage hostages wildfire wildfires chernobyl titanic hiroshima 9/11 nazi nazis hitler cult depression miscarriage lost_my goodbye rip r.i.p last_words final_moments true_crime cold_case serial_killer passed_away plane_crash car_crash mental_health heart_attack muerte guerra tod krieg mord");
  static readonly string[] NOTSAD = { "star wars", "clone wars", "god of war", "war thunder", "storage wars",
      "red dead redemption", "red dead", "killer whale", "killer whales", "drop dead gorgeous", "tug of war",
      "bath bomb", "bath bombs", "photo shooting", "deadlift", "missing piece", "best shot", "one shot",
      "trick shot", "trick shots", "slap shot", "espresso shot" };
  // WORDS THEY NEVER SAY ALOUD. Now and then they repeat one word of a title. A word that has any of these in it is left out, even
  // if it only looks like one. The list is here so that they can never say them.
  static readonly string[] RUDE = { "fuck", "fuk", "fck", "shit", "sht", "bitch", "cunt", "dick", "cock", "puss",
      "porn", "sex", "nude", "naked", "boob", "tits", "slut", "whore", "nigg", "fag", "retard", "bastard", "damn",
      "hell", "crap", "piss", "ass", "arse", "wank", "twat", "cum", "anal", "anus", "penis", "vagin", "horny",
      "thot", "stfu", "wtf", "lmao", "kys", "hoe", "xxx", "jerk", "suck", "butt", "stupid", "idiot", "moron", "dumb",
      "ugly", "fat", "drug", "weed", "cocain", "meth", "heroin", "gun", "blood", "hate" };
  static readonly HashSet<string> SMALL =
      Set("this that with from your what when where which about have will into their they them then than were been being just like very most more some only over after before under again every these those does doing done make made making best ever part episode video official full free live with here there cannot can't don't won't didn't isn't it's i'm you're we're they're year years minutes minute hours hour days week time times first last next");
  // does it sound like a thing? Endings and a list; a word too few does no harm
  static readonly HashSet<string> NOTHING =
      Set("tiny small little huge giant massive large long short tall fast slow quick easy hard simple deep high full empty good great better worst perfect amazing awesome incredible insane crazy weird strange funny scary beautiful cute cool cold warm fresh real true fake free cheap expensive secret hidden ancient modern young single double entire whole next final total ultimate official classic epic wild dark light bright black white green blue yellow orange purple pink brown grey gray golden happy angry quiet loud soft dead alive open closed right left wrong most least many much more less almost never always often maybe really actually finally exactly explained reacts react learn know knew think thought want wanted need needs come came goes went gone take took taken give gave given find found keep kept look looks watch watched turn turns tried tries survive survived built build builds cook cooks play plays played work works walk walks eats drink says said tell told asked happens happened through across around between without inside outside behind until while because should could would might must anyone everyone someone something anything everything nothing nobody everybody yourself myself himself herself itself themselves also even still yet another other others both each such same different seven eight nine three four five hundred thousand million billion");
  static bool Thing(string l) {
    return !NOTHING.Contains(l) && !l.EndsWith("ing") && !l.EndsWith("ly") && !l.EndsWith("ed") && !l.EndsWith("est")
        && !l.EndsWith("ful") && !l.EndsWith("less") && !l.EndsWith("ous");
  }
  static HashSet<string> Set(string s) { return new HashSet<string>(s.Split(' ')); }
  public static bool Rude(string w) {
    w = w.ToLowerInvariant();
    foreach (string r in RUDE) if (w.Contains(r)) return true;
    return false;
  }
  static List<string> Split(string t) {
    List<string> l = new List<string>();
    StringBuilder b = new StringBuilder();
    foreach (char c0 in t + " ") {
      char c = c0 == '\u2019' ? '\'' : c0;
      if (char.IsLetterOrDigit(c) || (c == '\'' || c == '-' || c == '/' || c == '.') && b.Length > 0) {
        b.Append(c);
        continue;
      }
      if (b.Length > 0) l.Add(b.ToString().TrimEnd('\'', '-', '/', '.'));
      b.Length = 0;
    }
    return l;
  }

  public static FilmSubject Of(string title) {
    if (string.IsNullOrEmpty(title) || title[0] == Owner.MARK) return None;
    FilmSubject r = new FilmSubject();
    List<string> w = Split(title), low = new List<string>();
    foreach (string x in w) low.Add(x.ToLowerInvariant());
    HashSet<string> said = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
    foreach (string x in w) if (x.Length > 3 && !SMALL.Contains(x.ToLowerInvariant())) said.Add(x);
    string clean = " " + string.Join(" ", low.ToArray()) + " ";
    foreach (string n in NOTSAD) clean = clean.Replace(" " + n + " ", " ");
    string[] cw = clean.Trim().Split(' ');
    for (int i = 0; i < cw.Length; i++)
      if (SAD.Contains(cw[i]) || cw[i].EndsWith("'s") && SAD.Contains(cw[i].Substring(0, cw[i].Length - 2)) || i > 0
          && SAD.Contains(cw[i - 1] + "_" + cw[i]))
        r.dark = true;
    if (r.dark) {
      r.words = new List<string>(said).ToArray();
      return r;
    }
    // the subject: the one with the most words of its own. Two that are level: the one that is named first
    HashSet<string> have = new HashSet<string>(low);
    for (int i = 1; i < low.Count; i++) have.Add(low[i - 1] + "_" + low[i]);
    int top = 0, at = 999;
    FilmSubject best = null;
    foreach (FilmSubject f in all) {
      int n = 0, a = 999;
      foreach (string k in f.keys)
        if (have.Contains(k)) {
          n += k.IndexOf('_') > 0 ? 2 : 1;
          int p = low.IndexOf(k.Split('_')[0]);
          if (p >= 0) a = Math.Min(a, p);
        }
      if (f.name == "learn") n = Math.Min(n, 1);
      if (n > top || n == top && best != null && best.name == "learn" || n == top && n > 0 && a < at) {
        top = n;
        at = a;
        best = f;
      }
    }
    if (best != null) {
      r.name = best.name;
      r.hat = best.hat;
      r.hat2 = best.hat2;
      r.prop = best.prop;
    }
    // words with a sound of their own, for the gaps
    List<int> good = new List<int>();
    for (int i = 0; i < w.Count; i++) {
      bool abc = w[i].Length > 3 && w[i].Length < 13;
      foreach (char c in w[i]) if (!(c >= 'a' && c <= 'z' || c >= 'A' && c <= 'Z')) abc = false;
      if (abc && !SMALL.Contains(low[i]) && !Rude(low[i])) good.Add(i);
    }
    // x = the longest one, a thing if there is one. y = a second one, only when both are things ("rocket and moon", never "building and tiny")
    List<int> things = good.FindAll(delegate(int i) { return Thing(low[i]); }), from = things.Count > 0 ? things
        : good;
    if (from.Count > 0) {
      int b = from[0];
      foreach (int i in from) if (w[i].Length > w[b].Length) b = i;
      r.gap["x"] = low[b];
      foreach (int i in things)
        if (i != b && low[i] != low[b] && low[i] + "s" != low[b] && low[b] + "s" != low[i]) {
          r.gap["y"] = low[i];
          break;
        }
    }
    foreach (int i in good)
      if (w[i].Length > 3 && w[i] == w[i].ToUpperInvariant() && title != title.ToUpperInvariant()) {
        r.gap["caps"] = w[i];
        break;
      }
    for (int k = 1; k < good.Count; k++)
      if (good[k] == good[k - 1] + 1) {
        string a, b;
        if (Swapped(low[good[k - 1]], low[good[k]], out a, out b)) {
          r.gap["sx"] = a;
          r.gap["sy"] = b;
          said.Add(a);
          said.Add(b);
          r.gap["px"] = low[good[k - 1]];
          r.gap["py"] = low[good[k]];
          break;
        }
      }
    for (int i = 0; i < w.Count; i++) {
      int n;
      string d = w[i].Replace(",", "");
      if (!int.TryParse(d, out n) || n < 2) continue;
      string z = i + 1 < low.Count ? low[i + 1] : "";
      if (z.StartsWith("minute") && n > 9 && n < 600) r.gap["min"] = "" + n;
      else if ((z == "hours" || z == "hour") && n < 100) r.gap["hrs"] = "" + n;
      else if (d.Length == 4 && n > 1000 && n < 2100) r.gap["year"] = "" + n;
      else if (n < 1000000 && !r.gap.ContainsKey("n")) r.gap["n"] = "" + n;
    }
    if (title.IndexOf('?') >= 0) r.gap["ask"] = "";
    if (title.IndexOf('!') >= 0) r.gap["loud"] = "";
    if (w.Count > 11) r.gap["long"] = "" + w.Count;
    if (w.Count < 3) r.gap["short"] = "";
    r.words = new List<string>(said).ToArray();
    return r;
  }
  // "tiny house" read too fast: "hiny touse"
  static bool Swapped(string a, string b, out string x, out string y) {
    int i = Head(a), j = Head(b);
    x = y = null;
    if (i == 0 || j == 0 || i >= a.Length - 1 || j >= b.Length - 1 || a.Substring(0, i) == b.Substring(0, j))
      return false;
    x = b.Substring(0, j) + a.Substring(i);
    y = a.Substring(0, i) + b.Substring(j);
    return !Rude(x) && !Rude(y) && x != a && x != b;
  }
  static int Head(string s) {
    int i = 0;
    while (i < s.Length && "aeiouy".IndexOf(s[i]) < 0) i++;
    return i;
  }
  // the talk with its gaps filled, or null when the title does not have what it needs
  public Chat Filled(Chat c) {
    Chat r = new Chat();
    r.name = "about it";
    r.hash = c.hash;
    r.film = true;
    foreach (string need in c.chk) if (!gap.ContainsKey(need)) return null;
    foreach (VLine v in c.l) {
      string t = v.text;
      foreach (KeyValuePair<string, string> g in gap) if (g.Value != "") t = t.Replace("{" + g.Key + "}", g.Value);
      foreach (string g in GAPS) if (t.Contains("{" + g + "}")) return null;
      VLine n = new VLine();
      n.who = v.who;
      n.text = t;
      n.ges = v.ges;
      n.key = v.key;
      n.hash = v.hash;
      r.l.Add(n);
    }
    return r;
  }
  public static readonly string[] GAPS = { "x", "y", "caps", "sx", "sy", "px", "py", "min", "hrs", "year", "n",
      "long" };
}

static class FilmTalk {
  // a talk about the subject or the title while there is one that was not told lately, else about any film. said = kept only in memory
  public static Chat Pick(PetBrain K, FilmSubject s) {
    Movie m = K.Film;
    List<Chat> about = new List<Chat>(), gen = new List<Chat>();
    int least = 999999;
    foreach (Chat c in Voice.Films) {
      if (c.l.Exists(delegate(VLine v) { return m.Odd(v.text); })) continue;
      int p = c.name.IndexOf('.');
      string g = p < 0 ? "" : c.name.Substring(0, p);
      if (g == "gen") {
        int n = K.Words.Round(1, "chat", c.hash);
        if (n < least) {
          least = n;
          gen.Clear();
        }
        if (n == least && !m.said.ContainsKey(c.hash)) gen.Add(c);
      } else if ((g == "title" || g == s.name) && !m.said.ContainsKey(c.hash)) {
        Chat f = s.Filled(c);
        if (f != null) about.Add(f);
      }
    }
    Chat r = null;
    if (about.Count > 0 && (gen.Count == 0 || K.rnd.NextDouble() < 0.6)) r = about[K.rnd.Next(about.Count)];
    else if (gen.Count > 0) r = gen[K.rnd.Next(gen.Count)];
    if (r == null) {
      m.said.Clear();
      return null;
    }
    m.said[r.hash] = K.tNow;
    if (r.film) foreach (VLine v in r.l) m.mum.Add(v.text);
    return r;
  }
}

static partial class Voice {
  // @@film:name, on the couch
  static readonly List<Chat> films = new List<Chat>();
  public static List<Chat> Films {
    get {
      Init();
      return films;
    }
  }
  const string FILM3 = @"
@@film:title.sx
1 it is called {sx} {sy}
2 {px} {py}
1:shy I read fast
2 that is one word for it
@@film:title.sx2
2 {sx} {sy}. never heard of it
1 it says {px} {py}!
2 mine was better
@@film:title.x
1:tilt what does {x} mean?
2 it is a kind of soup
1 it is not
2 prove it
@@film:title.x2
1 I like the word {x}
2 say it ten times
1 {x}, {x}, {x}
2:dizzy stop. it is no word anymore
@@film:title.x3
2 when does the {x} come?
1 maybe it was there already
2 I was chewing
1 then we watch for it now
@@film:title.x4
1 I would call my pet {x}
2 you are a pet
1:gasp then call me {x}
2 no
@@film:title.x5
1:secret I think {x} is a secret code
2 for what?
1 I do not know. it is secret
2 good code
@@film:title.xy
1 {x} and {y}, in one film!
2 one would have been enough
1 which one?
2 the shorter one
@@film:title.xy2
2 I came for the {y}
1 I came for the {x}
2 and I stay for the popcorn
1 me too
@@film:title.end
1:think I bet at the end it is about {y}
2 I bet it is about {x}
1 loser gives a popcorn
2 deal. I win both ways
@@film:title.caps
1:shout {caps}!
2 why do you yell?
1 it is written that way
2 then read it with small letters
@@film:title.caps2
2 {caps}, in big letters
1 it must be important
2 or the key was stuck
@@film:title.caps3
1 why is {caps} so big?
2 it had a good breakfast
1 can I be big too?
2 eat your popcorn
@@film:title.min
1 {min} minutes!
2 I brought snacks for 20
1 then chew slowly
2 I do not know how
@@film:title.min2
2 {min} minutes. how much popcorn is that?
1:count two per minute, so a lot
2 I do ten per minute
1:gasp then we need a bigger bucket
@@film:title.hrs
1 {hrs} hours!
2 now I need a second blanket
1 and a third snack
2:nod you understand me
@@film:title.n
1 {n}! I can count to {n}
2 please do not
1 one, two, three
2:sigh here we go
@@film:title.n2
2 why {n}?
1 because {n} minus one was taken
2 that makes sense at night
@@film:title.year
1 {year}! were we there?
2 I was asleep
1 the whole year?
2 it was a good year
@@film:title.ask[ask]
1 the title is a question!
2 I hope they know the answer
1 what if they ask us?
2 we say: pie
@@film:title.ask2[ask]
2 if the title asks, the answer is no
1 is that a rule?
2 is it?
1:dizzy no. yes. what?
@@film:title.loud[loud]
1 it has one of these: !
2 so somebody is excited
1:bounce me too!
2 I noticed
@@film:title.long[long]
1 the title has {long} words
2 I fell asleep at the fifth
1 the end was good
2 it always is
@@film:title.short[short]
2 short title. I like it
1 do you want to know what it means?
2 no. that would make it longer
@@film:game.a
1 let me play! let me play!
2 you have paws like spoons
1 spoons can press buttons
2 all of them at once, yes
@@film:game.b
2 I would sit at the save point
1 and do what?
2 save. my energy
@@film:game.c
1 I would have jumped there
2 you jump everywhere
1:wiggle see!
2 sit. you are on my popcorn
@@film:blocks.a
1 everything is made of squares
2 look at us
1:gasp we fit right in
2 we could live there. with bread
@@film:blocks.b
2 do not dig straight down
1 why not?
2 the couch is up here
@@film:car.a
1:wiggle vroom!
2 I like the one with the seats
1 they all have seats
2 then I like them all
@@film:car.b
1 how fast does our couch go?
2 downhill or uphill?
1 downhill!
2 let us not find out
@@film:car.c
2 does it have a cup holder?
1 it has so many horses in it!
2 and where do they put the cup?
@@film:cook.a
2:star now we are talking
1 you woke up!
2 I was never asleep. I was hungry
@@film:cook.b
1 I could cook that
2 you burned a glass of water once
1 it was very hot water
2 it was crunchy
@@film:cook.c
2:sigh why can I not smell it?
1 it is behind glass
2 that is cruel
1 here, smell the popcorn
@@film:bake.a
2 I would marry that
1 you say that about all dough
2 I have a big heart
1 it is a big belly
@@film:bake.b
1 how do the holes get in?
2 I put them there. with my teeth
1 that explains the last one
@@film:eat.a
2 look how much food
1 and we have popcorn
2:roll look how little food
1 it is more if you chew longer
@@film:eat.b
2 this is my favorite sport
1 eating is no sport
2 I train every day
@@film:music.a
1:wiggle my feet hear it too
2 your feet are on my side
1 they are dancing
2 let them dance over there
@@film:music.b
1 should we sing along?
2 do you know the words?
1:wiggle la la
2 those are the words. well done
@@film:guitar.a
1 I could do that with one paw
2 with which one?
1:think the other one
2 that is the one everybody uses
@@film:guitar.b
2 how do they not get tired?
1 practice!
2 I practice not getting up
1 you are very good at it
@@film:spooky.a
1:shiver I am not scared
2 then give me my arm back
1 in a minute
2 keep it. it is warm
@@film:spooky.b
2 do not go in there
1 can they hear you?
2 no. they never listen
1:peek I can not look
@@film:spooky.c
1 what if one lives under our couch?
2 there are crumbs down there
1 so?
2 then it is not hungry
@@film:cat.a
1:love it has tiny paws!
2 you have tiny paws
1 but it has fur on them
2 show off
@@film:cat.b
2 that one understands me
1 because it sleeps all day?
2 and gets fed for it
@@film:dog.a
1:wiggle good dog! good dog!
2 it can not hear you
1 it wagged!
2 it always wags
@@film:dog.b
1 can we have one?
2 it would eat our popcorn
1 only half
2 then no
@@film:animal.a
1 what sound does it make?
2 chewing
1 that is you
2 oh. then I do not know
@@film:animal.b
2 I like the slow ones
1 I like the ones that jump
2 one of us will be happy
@@film:sea.a
1 can you hold your breath?
2 why would I
1 it is under water!
2 we are on a couch
@@film:sea.b
1:wiggle I would swim with them
2 you float like a cork
1 a brave cork
2 a cork
@@film:dino.a
1:gasp they were so big!
2 and now they are chicken
1 really?
2 more or less. tasty news
@@film:dino.b
1 what did they eat?
2 the ones who asked too much
1:shy oh
@@film:space.a
1:star I want to go there
2 there is no snack bar in space
1 how do you know?
2 I would have heard of it
@@film:space.b
1 how far is it?
2 farther than the kitchen
1 that far?
2 I would not walk it
@@film:space.c
2 in space nobody can hear you chew
1 that sounds lonely
2:wiggle that sounds perfect
@@film:build.a
1 we built things too!
2 we built a couch dent
1 with our own bodies
2:proud good solid work
@@film:build.b
2 I would have hired somebody
1 who?
2 you
1:proud I am in!
@@film:build.c
1 measure twice, cut once
2 sit twice, get up never
1 that is not the saying
2 it is mine
@@film:fix.a
1 which screw is left over?
2 the important one
1 how do you know?
2 it is always that one
@@film:fix.b
2 have they tried hitting it?
1:tap like this?
2 yes. see, you work again
@@film:bricks.a
1 how many pieces is that?
2 one less. I am sitting on it
1:gasp where?
2 I would rather not move
@@film:bricks.b
1 I want to open it!
2 it is open already
1 then I want to open it again
@@film:sport.a
1:nod go, go, go!
2 for which side?
1 the one that runs!
2 they all run
@@film:sport.b
2 I get tired from watching
1 you ate a whole bucket
2 athletes need that
1 you are sitting
@@film:sport.c
1 what are the rules?
2 the loud man knows
1 he is very loud
2 he has many rules
@@film:fit.a
1:stretch come on, we join in!
2 I am lifting popcorn
1 how many?
2 I do not count. it is a lifestyle
@@film:fit.b
2 I feel stronger already
1 you did nothing
2 I watched very hard
@@film:news.a
2 they talk a lot
1 it is their job
2 I could do that sitting
1 they are sitting
@@film:news.b
1 and now the news from the couch
2 the popcorn is low
1 and the weather?
2 warm under the blanket
@@film:sky.a
1 is that coming here?
2 we live in a computer
1 so it is always dry?
2 until you spill your drink
@@film:sky.b
2 good weather for a couch
1 you say that about all weather
2 I have been right every time
@@film:trip.a
1 we should go there!
2 we just sat down
1 after the film?
2 after the nap after the film
@@film:trip.b
2 looks far
1 looks beautiful!
2 from here it is both. and warm
@@film:train.a
1:wiggle choo choo!
2 tickets, please
1 I ate mine
2 then you walk
@@film:train.b
2 it is a couch that goes places
1 a very long couch
2:love with a snack car
@@film:plane.a
1 we flew here too
2 do not remind me
1 it was great!
2 my popcorn looked down
@@film:plane.b
2 window or aisle?
1 window!
2 good. I take the snacks
@@film:science.a
1 I understood all of that
2 what was it?
1:think there was a lot of it
2 good summary
@@film:science.b
1 we should try that at home
2 we are at home
1:wink yes
2 no
@@film:learn.a
1:chew I am taking notes
2 what do you have?
1 a drawing of you
2 is it good? I want it
@@film:learn.b
2 is there a test at the end?
1 I hope so!
2 I hope there is cake
@@film:past.a
1 they had no computers!
2 where did we live then?
1:gasp nowhere?
2 how sad. more popcorn
@@film:past.b
2 I would have been a king
1 of what?
2 of one chair
@@film:art.a
1 I see a boat
2 I see a sandwich
1 it is a face, I think
2 a face with a sandwich
@@film:art.b
1 I could paint you
2 sitting?
1 do you have another pose?
2 lying down
@@film:trailer.a
1:wiggle a film about a film!
2 so we sit twice?
1 we sit once, but double
2 I can do that
@@film:trailer.b
2 do they have good seats in there?
1 not as good as ours
2 then we won already
@@film:funny.a
1:laugh I laughed before it happened
2 you always do
1 I like to be early
@@film:funny.b
2 I do not get it
1 you are smiling
2 my face got it
@@film:tech.a
1 is that where we live?
2 ours is nicer
1 does theirs have a couch?
2 no. poor thing
@@film:tech.b
2 what does it do?
1 everything, but faster
2 does it make toast?
1 no
2:shrug not everything, then
@@film:code.a
1 I know that language!
2 what does it say?
1 many brackets
2 deep
@@film:code.b
2 somebody forgot a dot somewhere
1 how do you know?
2 somebody always does
@@film:robot.a
1 do they have feelings?
2 ask the toaster
1 we have no toaster
2 now you hurt it
@@film:robot.b
1 beep boop
2 do not start
1:wiggle beep
2 boop. now stop
@@film:money.a
1 how much do we have?
2 one bucket of popcorn
1 are we rich?
2 until you came, yes
@@film:money.b
2 I put everything in snacks
1 is that safe?
2 it is all in here now
@@film:calm.a
2:sleepy this is my kind of film
1 nothing happens
2 exactly
@@film:calm.b
1:yawn I am not tired
2 nobody said you were
1:sleepy good. because I
2 good night
@@film:xmas.a
1:star it is all sparkly!
2 and full of cookies
1 one is for santa
2 he knows me. it is fine
@@film:xmas.b
1 have you been good?
2 I have been sitting
1 does that count?
2 nothing broke
@@film:magic.a
1 how did they do that?
2 with the other hand
1 which other hand?
2:think they have more than we do
@@film:magic.b
2 I can make popcorn vanish
1 show me!
2 done
@@film:garden.a
1 it grows so fast!
2 is it ripe?
1 it is a flower
2 I did not ask what it is
@@film:garden.b
2 so much work for a salad
1 but it is their own salad
2 I also like other people's salad
@@film:dance.a
1:wiggle I can do that!
2 not on the couch
1:bounce especially on the couch
2 my popcorn is dancing too
@@film:dance.b
2 their knees must hurt
1 we have no knees
2 one worry less
@@film:puzzle.a
1:think I know it! no. yes! no
2 take your time
1 I had it, and then you talked
2 it is my hobby
@@film:puzzle.b
2 I know who did it
1:gasp who?
2 the one with the crumbs
1 that is you
2 case closed
";
}
