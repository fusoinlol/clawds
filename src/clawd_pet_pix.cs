// Clawd the desktop pet: the pixel pictures. The pet is only about 24 screen pixels wide (the size of a Clawd on the
// host keys), so everything it wears, holds or finds is drawn pixel by pixel here, one letter per pixel ('.' = empty),
// instead of being shrunk from something bigger. Colours are Ink.PAL. "name ax ay" = where the hand holds it (or, for a
// hat, the pixel that sits in the middle of the head's top edge). Old C# (csc v4).
using System;
using System.Collections.Generic;

class Pic {
  public string rows;
  public int ax, ay, w, h;
}
static partial class Art {
  static readonly Dictionary<string, Pic> all = new Dictionary<string, Pic>();
  public static Pic Get(string n) {
    Pic p;
    return all.TryGetValue(n, out p) ? p : null;
  }
  public static bool Has(string n) { return all.ContainsKey(n); }
  public static IEnumerable<string> Names { get { return all.Keys; } }
  static Art() {
    Add(HATS);
    Add(HELD);
    Add(EYES);
    Add(WORLD);
    More();
  }
  // clawd_pet_pix2.cs
  static partial void More();
  static void Add(string data) {
    Pic p = null;
    string name = null;
    List<string> rows = new List<string>();
    foreach (string raw in (data + "\n\n").Split('\n')) {
      string l = raw.TrimEnd('\r', ' ');
      if (l == "") {
        if (p != null && rows.Count > 0) {
          p.rows = string.Join("/", rows.ToArray());
          foreach (string r in rows) p.w = Math.Max(p.w, r.Length);
          p.h = rows.Count;
          all[name] = p;
        }
        p = null;
        rows.Clear();
        continue;
      }
      if (p == null) {
        string[] a = l.Split(' ');
        p = new Pic();
        name = a[0];
        p.ax = int.Parse(a[1]);
        p.ay = int.Parse(a[2]);
      } else rows.Add(l);
    }
  }

  // ---------- hats: facing right; the anchor pixel lies on the first row of the head ----------
  const string HATS = @"
santa 7 6
.........rrrr...
......rrrrrrRr..
....rrrrrrrRRrr.
...rrrrrrrR...ww
..rrrrrrrR....ww
.wwwwwwwwwwwww..
.WWWWWWWWWWWWW..

party 4 7
...yy...
...pp...
..ppcp..
..pppp..
.yppppy.
.ppppcp.
yyyyyyyy

crown 4 5
y...y...y
yy.yyy.yy
yyyyryyyy
yryyyyyry
YYYYYYYYY

flower -2 4
.mm.
mmym
mymm
.mm.
.N..

bow 4 4
mm...mm
mmmMmmm
mmmMmmm
mm...mm

beanie 7 7
......ww......
......ww......
....cccccc....
...cccccccc...
..cCccCccCcc..
.CCCCCCCCCCCC.
.CCCCCCCCCCCC.

tophat 6 7
...kkkkkk...
...kkkkkk...
...kkkkkk...
...rrrrrr...
...kkkkkk...
.kkkkkkkkkk.

pumpkin 6 7
......N.....
.....NN.....
..xhxxxhxx..
.xxkxxxkxxx.
.xxkxxxkxxx.
.xxxkkkxxxx.
..xxxxxxxx..

nightcap 7 6
.....vvvv.....
...vvvvvvvv...
..vvvvvvvvvvv.
.bbbbbbbbbbb.v
.bbbbbbbbbbb.ww
.............ww

hardhat 7 5
.....yyy......
...yyylyyy....
..yyyylyyyy...
..yyyylyyyy...
.YYYYYYYYYYYYY

headphones 11 3
...KKKKKKKKKKKKKKKK...
..KK..............KK..
.KK................KK.
.kk................kk.
kkr................rkk
kkr................rkk
kkr................rkk
.kk................kk.

earmuffs 11 2
...rrrrrrrrrrrrrrrr...
..rr..............rr..
.rr................rr.
mmm................mmm
mfm................mfm
mfm................mfm
mmm................mmm

explorer 7 6
.....sss......
...sssssss....
..ssssssssss..
..dddddddddd..
SSSSSSSSSSSSSS

chef 6 7
..wwwwwww...
.wwwwwwwww..
.wwWwwWwww..
..wwwwwww...
..wwwwwww...
..WWWWWWW...

cowboy 8 6
.....tt.tt......
....ttttttt.....
....ttttttt.....
t...ddddddd....t
tttttttttttttttt
..TTTTTTTTTTTT..

witch 8 8
.........vv.....
.......vvv......
......vvvv......
.....vvvvvv.....
.....yyyyyy.....
.....vvvvvvv....
vvvvvvvvvvvvvvvv

bunny 5 6
.ww....ww.
.wfw..wfw.
.wfw..wfw.
.wfw..wfw.
.wfw..wfw.
..ww..ww..

antlers 8 5
T..T......T..T
TT.T......T.TT
.TTT......TTT.
...TT....TT...
....T....T....

pirate 7 6
....kkkkkk....
..kkkwwwwkkk..
.kkkkwkkwkkkk.
.kkkkkwwkkkkk.
kkkkkkkkkkkkkk

viking 8 6
w.............ww
ww..gGGGGGg..ww.
.wwgGGGGGGGgww..
..wgGGGGGGGgw...
...YYYYYYYYY....
...YYYYYYYYY....

grad 7 5
......kkk.......
..kkkkkkkkkkk...
kkkkkkkkkkkkkkk.
...kkkkkkkkk..y.
...kkkkkkkkk..y.

wizard 7 8
........ii.....
......bbb......
.....bbbb......
.....bybbb.....
....bbbbbb.....
...bbbbbbybb...
BBBBBBBBBBBBBBB

straw 8 5
.....ssssss.....
....ssssssss....
....rrrrrrrr....
SsSsSsSsSsSsSsSs

propeller 6 5
......k.....
...bbbyyy...
..bbbbyyyy..
..rrrrnnnn..
..rrrrnnnnkk

detective 7 6
.....tTtT.....
...TtTtTtTt...
..tTtTtTtTtT..
..TtTtTtTtTt..
TTT........TTT

beret 6 5
.......k......
..iiiiiiiii...
.iiiiiiiiiiii.
.iiiiiiiiiii..
..kkkkkkkk....

bandana 9 2
.rrrrrrrrrrrrrrrr.
rrwrrrwrrrwrrrwrrr
rrrrrrrrrrrrrrrrrr
..................
R.................
RR................

halo 4 6
.yyyyyy.
y......y
.yyyyyy.
........
........
........

sprout 3 5
nn...nn
nnn.nnn
.nnNnn.
...N...
...N...

leafhat 4 3
...xx...
.xxxxhx.
xxhxxxxx
.....T..

snowcap 7 4
.....wwww.....
..wwwwwwwwww..
wwwwwwwwwwwwww
WW.WWWW.WWW.WW

cone 6 9
.....xx.....
.....xx.....
....xxxx....
....wwww....
....xxxx....
...xxxxxx...
...wwwwww...
...xxxxxx...
..xxxxxxxx..
xxxxxxxxxxxx

lampshade 6 7
...ssssss...
...ssssss...
..slslslss..
..ssssssss..
.sslslslsss.
.ssssssssss.
SSSSSSSSSSSS

bucket 6 5
..gGGGGGGg..
..gGGGGGGg..
..gGGGGGGg..
.gGGGGGGGGg.
.gggggggggg.

pot 6 5
.....kk.....
..GGGGGGGG..
..gggggggg..
kkggggggggkk
..gggggggg..

nest 6 4
....n.b.....
.TtTbbTtTt..
.tTtTtTtTT..
..TtTtTtT...

sunhat 9 5
......yyyyyy......
.....yyyyyyyy.....
.....mmmmmmmm.....
yyyyyyyyyyyyyyyyyy
..YYYYYYYYYYYYYY..

goggles 9 -2
KKKKKKKKKKKKKKKKKK
KKcccccKKKcccccKKK
..cwccc...cwccc...
..KKKKK...KKKKK...

leprechaun 6 7
...nnnnnn...
...nnnnnn...
...nnnnnn...
...kkyykk...
...nnnnnn...
.NNNNNNNNNN.

turkey 7 7
..x..r..y..r..
.xx.rrr.yy.rr.
..xxrrryyyrr..
...xxrryyrr...
....TTTTTT....
....TTTTTT....

star3d 9 3
......y.y.y.......
.kkkkkkkkkkkkkkkk.
..................

birthday 5 7
...x..x...
...y..y...
...w..w...
.mmmmmmmm.
.wmwwmwwm.
.wwwwwwww.
.mmmmmmmm.
";

  // ---------- things it holds; the anchor is its hand ----------
  const string HELD = @"
cup 0 3
ddddd..
wwwwwww
wwwww.w
wwwwwww
wwwww..

cup2 0 2
.ww....
dwwww..
dwwwwww
.wwww.w
..ww.ww

phone 1 5
kkkk
kcck
kcck
kcck
kcck
kkkk

cookie 2 4
.ttt.
ttdtt
tttTt
tdttt
.ttt.

cookie2 2 4
.tt..
ttdt.
ttt..
tdttt
.ttt.

cookie3 1 2
tt.
ttt
.tt

carrot 1 2
n.n
.n.
hhh
xhx
.h.
.h.

book 5 4
wwwww.wwwww
wGGGwRwGGGw
wwwwwRwwwww
wGGwwRwGGww
rrrrrRrrrrr
.RRRR.RRRR.

bookshut 3 5
rrrrrr
rylyyr
rrrrrr
rrrrrr
wwwwww

note 2 5
llllll
lSSSSl
llllll
lSSSll
llllll

letter 3 4
wwwwwwww
wGwwwwGw
wwGwwGww
wwwrrwww
wwwwwwww

photo 3 6
wwwwwwww
wiiiiiiw
wioooiiw
wokokiiw
wioooiiw
wwwwwwww
wwwwwwww

hammer 3 7
.ggggg.
gGGGGGg
.ggggg.
...T...
...T...
...T...
...T...
...T...

plank 9 1
tttttttttttttttttt
ttTttttttTttttttTt
TTTTTTTTTTTTTTTTTT

net 2 12
....KKKKK..
...K.w.w.K.
...Kw.w.wK.
...K.w.w.K.
....K.w.K..
....TKKK...
....T......
...T.......
...T.......
..T........
..T........
.T.........
.T.........

scope 1 6
.........yy
........yyY
......yyyY.
....YyyyY..
...yyyY....
.TTyY......
TTT........

clock 4 7
rr.....rr
rrrrrrrrr
.rwwwwwr.
rwwwkwwwr
rwwwkkwwr
rwwwwwwwr
.rwwwwwr.
..rrrrr..
.k.....k.

camera 3 4
..kkk....
kkkkkkkkk
kgkccckrk
kkcwcckkk
kkkccckkk

can 1 3
..CCC......
.C...C....c
CCCCCC..cc.
CCCCCCccc..
CCCCCCc....
CCCCCC.....

broom 2 4
....T.
....T.
...T..
...T..
...T..
..T...
..T...
.YYY..
yyyyy.
yYyYyy
yYyYyy

snowball 2 2
.ww.
wwww
wwwW
.WW.

present 5 7
..yy...yy..
...yy.yy...
eeeeeyeeeee
nnnnnynnnnn
nnnnnynnnnn
yyyyyyyyyyy
nnnnnynnnnn
nnnnnynnnnn
nnnnnynnnnn

bug 3 3
..pPp..
.pPpPpk
pPpPpkk
.k.k.k.

bug2 3 3
..pPp..
.pPpPpk
pPpPpkk
k.k.k..

plane 4 2
ww........
.wwwww....
..wwwwwwww
..GGGw....
..GG......

rod 1 11
...........T
..........T.
.........T..
.......TT...
......T.....
.....T......
...TT.......
..T.........
.TT.........
KT..........
KK..........

map 5 6
ssssssssss
sSssSssrrs
ssnssSsrrs
snnssSssss
ssnsSSsSSs
sssssssSss
ssssssssss

egg 3 3
..ll..
.llll.
lllcll
llllll
lcllll
.llll.

lantern 2 1
..k..
.k.k.
kkkkk
kylyk
kyyyk
kylyk
kkkkk

kite 4 8
....r....
...rrb...
..rrrbb..
.rrrrbbb.
yyyyynnnn
.yyyynnn.
..yyynn..
...yyn...
....y....

cake 5 7
...x..x....
...y..y....
...w..w....
.mmmmmmmmm.
.mwmmwmmwm.
.ttttttttt.
.ttttttttt.
GGGGGGGGGGG

bottle 1 5
.t.
.z.
.z.
zzz
zlz
zlz
zlz
zzz

seed 1 2
.T.
TTt
TTT
.T.

apple 2 3
...N.
..T..
rrrrr
rwrrr
rrrrR
.rrR.

leaf 2 3
...xx.
.xxhx.
xxhxx.
xhxxx.
Txxx..

key 1 1
.yy.....
y..yyyyy
y..y.y.y
.yy.....

bone 4 2
w.......w
wwwwwwwww
wwwwwwwww
w.......w

popcorn 3 6
.wwyw.
wywwyw
rwrwrw
rwrwrw
rwrwrw
.wrwr.

cane 1 7
.rww.
r...r
w...w
r....
r....
w....
r....
r....

drum 5 2
wwwwwwwwwww
rrryrrryrrr
rryryryryrr
rrryrrryrrr
WWWWWWWWWWW

horn 2 3
........y
......yyy
yyyyyyyyy
YyyyyyyYy
......yyy
........y

fish 6 3
....CC.......
..ccCcccc..c.
.cckcccccccc.
cccccccccccC.
..CccccCc..C.
....CC.......

sock 2 5
rrr..
www..
bbb..
bbb..
bbbbb
.bbbb
.rrr.

star 3 4
...y...
...y...
yyyyyyy
.yylyy.
.yy.yy.
.y...y.

pencil 0 6
.....mm
....ymm
...yyy.
..yyy..
.yyy...
syy....
ks.....

heart 3 5
.rr.rr.
rwrrrrr
rrrrrrr
.rrrrr.
..rrr..
...r...

flagm 1 9
Tooooooo
Tookookoo
Tookooko.
Toooooooo
Toooooo..
T........
T........
T........
T........

icecream 1 6
.mm..
mmmm.
fmmm.
.lll.
.sSs.
..s..
..s..

magnet 3 5
rr..rr
rr..rr
rr..rr
rrrrrr
.rrrr.
GG..GG

chick 4 7
...yyy..
..yykyh.
..yyyyhh
yyyyyyy.
.yYYyyy.
.yyyyyy.
..yyyy..
...h.h..

fossil 4 4
..ssss...
.sTTTTs..
sTssssTs.
sTsTTsTs.
sTssTsTs.
.sTTTsTs.
..sssss..

umb0 1 11
..K..
.rrr.
.rRr.
.rRr.
.rRr.
.rRr.
.rRr.
..r..
..K..
..K..
..K..
..K..
..K.K
..KKK

umb1 5 15
......K......
.....rrr.....
....rrlrr....
...rrlllrr...
...rrlllrr...
..rrrlllrrr..
..rr.lKl.rr..
..r...K...r..
......K......
......K......
......K......
......K......
......K......
......K......
......K......
......K.K....
......KKK....

umb2 9 14
..........K..........
.......rrrlrrr.......
....rrrrrlllrrrrr....
..rrrrrrlllllrrrrrr..
.rrrrrrrlllllrrrrrrr.
rrrrrrrlllllllrrrrrrr
rr.rrr.lll.lll.rrr.rr
r...r...l.K.l...r...r
..........K..........
..........K..........
..........K..........
..........K..........
..........K..........
..........K..........
..........K..........
..........K.K........
..........KKK........

balloon 4 11
..mmmmm..
.mmmmmmm.
mmwwmmmmm
mmwmmmmmm
mmmmmmmmm
mmmmmmmmm
mmmmmmmmm
.mmmmmMm.
..mmmMm..
...mMm...
....M....
....G....

pack 6 6
..nnnn.
.nnnnnn
.nNNNNn
nnnnnnn
nNnnnnN
nNnnnnN
.nnnnnn

guitar 5 5
..............tt
............TTtt
..........TTT...
..tt.....TTT....
.tttt.ttTTT.....
tttttttTt.......
ttkkttttt.......
.tkkttttt.......
.ttttt.tt.......
..ttt...........

board 11 1
c....................c
.cccccccccccccccccccc.
..CCCCCCCCCCCCCCCCCC..
....kk..........kk....
....kk..........kk....

snowboard 11 1
r....................r
rrrrrrrrrrrrrrrrrrrrrr
.RRRRwwRRRRRRRRwwRRRR.

sled 12 6
...................T....
.rrrrrrrrrrrrrrrrrrrT...
.RRRRRRRRRRRRRRRRRRR.T..
...T.......T.....T...T..
...T.......T.....T..T...
TTTTTTTTTTTTTTTTTTTT....

boat 13 9
.w......................w.
.www..................www.
.wWWww..............wwWWw.
..wWWWww..........wwWWWw..
..wWWWWWwwwwwwwwwwWWWWWw..
...wWWWWWWWWWWWWWWWWWWw...
...wWWWWWWWWWWWWWWWWWWw...
....wWWWWWWWWWWWWWWWWw....
.....wwwwwwwwwwwwwwww.....

boxcar 12 9
tttttttttttttttttttttttt
tTtttttttttttttttttttTtt
tttttttttttttttttttttttt
rrrrrrrrrrrrrrrrrrrrrrrr
tttttttttttttttttttttttt
tttKKKttttttttttttKKKttt
ttKgggKttttttttttKgggKtt
..KgggK..........KgggK..
...KKK............KKK...

tub 13 9
wwwwwwwwwwwwwwwwwwwwwwwwww
WWWWWWWWWWWWWWWWWWWWWWWWWW
.wwwwwwwwwwwwwwwwwwwwwwww.
.wwwwwwwwwwwwwwwwwwwwwwww.
.wwwwwwwwwwwwwwwwwwwwwwww.
..wwwwwwwwwwwwwwwwwwwwww..
...WWWWWWWWWWWWWWWWWWWW...
...YY..............YY.....
...Y................Y.....

ring 12 6
..mmmwwwmmmmmmmmwwwmmm..
.mmmmwwwmmmmmmmmwwwmmmm.
mmmmmwwwmmmmmmmmwwwmmmmm
.MMMMWWWMMMMMMMMWWWMMMM.
..MMMWWWMMMMMMMMWWWMMM..

canoe 14 6
d..........................d
dT........................Td
.TTTTTTTTTTTTTTTTTTTTTTTTTT.
..TtttttttttttttttttttttTT..
...TTTTTTTTTTTTTTTTTTTTTT...
....dddddddddddddddddddd....

snowglobe 3 6
..WWWW..
.WcwccW.
WccnccwW
WwcnnccW
WcnnnnwW
.WwwwwW.
.TTTTTT.
.dddddd.
";

  // ---------- eyes: the left one; the right one is its mirror image when the name ends with a minus ----------
  const string EYES = @"
tall 1 2
kk
kk
kk
kk

big 1 2
wkk
kkk
kkk
kkk

squint- 2 2
kk..
.kk.
..kk
.kk.
kk..

strain- 1 1
kk..
.kkk
kk..

closed 2 0
kkkk

shut 1 0
kkk

half 1 1
kk
kk

sleep 2 0
k..k
.kk.

star 2 2
..y..
yyyyy
.yyy.
.y.y.

x 2 2
k..k
.kk.
.kk.
k..k

sad- 2 2
..kk
kk..
.kk.
.kk.
.kk.

grumpy- 2 2
kk..
.kkk
.kk.
.kk.

sleepy 2 1
kkkk
.kk.
.kk.

sly 2 1
kkkk
.kk.
.kk.

love 2 2
r.r
rrr
rrr
.r.

swirl0 2 2
kkkk.
k..k.
k.kk.
k....
.kkk.

swirl1 2 2
.kkk.
....k
.kk.k
.k..k
.kkkk

dot 1 0
kk
kk

wet 1 2
kk.
kk.
kkc
kcc

mo 1 1
kk
kk

mopen 2 1
kkkk
kmmk

mtalk 1 0
kkk

mtalk2 1 1
kk
kk

myawn 2 2
.kk.
kkkk
kmmk
.mm.

msmile 2 1
k..k
.kk.

mgrin 2 1
kkkk
kwwk

mflat 1 0
kkk

mtongue 1 1
kkk
.mm
.mm

mwobble 2 0
k.k.
.k.k

shades 8 1
kkkkkkkkkkkkkkkk
.kwkkkk..kwkkkk.
.kkkkkk..kkkkkk.
..kkkk....kkkk..
";

  // ---------- things standing, lying or flying about ----------
  const string WORLD = @"
hook 4 6
.GGG....
Gg.gG...
G...G...
g...G...
....G...
....G...
....G...
....gG..
...sts..
...tst..
...sts..

ladder 12 0
.t.....................t.
tTd...................tTd
tTd...................tTd
tTdStttttttttttttttttTtTd
tTdTTTTTTTTTTTTTTTTTTdtTd
tTdd..................tTd
tTd...................tTd
tTd...................tTd
tTdStttttttttttttttttTtTd
tTdTTTTTTTTTTTTTTTTTTdtTd
tTdd..................tTd
tTd...................tTd
tTd...................tTd
tTdStttttttttttttttttTtTd
tTdTTTTTTTTTTTTTTTTTTdtTd
tTdd..................tTd
tTd...................tTd
tTd...................tTd
tTdStttttttttttttttttTtTd
tTdTTTTTTTTTTTTTTTTTTdtTd
tTdd..................tTd
tTd...................tTd
tTd...................tTd
tTdStttttttttttttttttTtTd
tTdTTTTTTTTTTTTTTTTTTdtTd
tTdd..................tTd
tTd...................tTd
tTd...................tTd
tTdStttttttttttttttttTtTd
tTdTTTTTTTTTTTTTTTTTTdtTd
tTdd..................tTd
tTd...................tTd
tTd...................tTd
tTdStttttttttttttttttTtTd

heart7 3 3
.11.11.
1111111
1111111
.11111.
..111..
...1...

heart5 2 2
11.11
11111
.111.
..1..

note8 2 8
..11..
..1.1.
..1..1
..1...
111...
111...

note16 3 8
..11111
..1...1
..1...1
..1...1
111.111
111.111

spark5 2 2
..1..
..1..
11.11
..1..
..1..

spark3 1 1
.1.
111
.1.

zz5 2 2
11111
...1.
..1..
.1...
11111

zz4 2 2
1111
..1.
.1..
1111

bang 2 9
kkkkk
kyyyk
kyyyk
kyyyk
kyyyk
kkkkk
kyyyk
kyyyk
kkkkk

ball0 4 7
..www..
.wkkww.
wwkkwwk
wwwwwkk
kwwkwww
.wwkkw.
..www..

ball1 4 7
..kww..
.wwwwk.
wwkkwww
wkkkkww
wwkkwww
.kwwww.
..wwk..

crab 5 5
r.......r
rr.....rr
.rrwrwrr.
.rrkrkrr.
rrrrrrrrr
.r.r.r.r.

pigeon 5 8
...ggg....
..ggkgY...
..gggg....
..NpGg....
.GGGGGg...
.GgggGGGgg
..GGGGGg..
...x.x....

mouse 5 5
.ff......
fggf.....
ggkggggg.
mggggggggf
..f...f..

cat0 9 11
.k...k............
.kk.kk............
.kkkkk............
.kykyk...........k
.kkmkk..........k.
..kkkkkkkkkkkk.kk.
...kkkkkkkkkkkkk..
...kkkkkkkkkkkk...
...kk.kk..kk.kk...
...k...k..k...k...
...k...k..k...k...
";
}
