<p align="center">
  <picture>
    <source media="(prefers-reduced-motion: reduce)" srcset="docs/pictures/banner.png">
    <img src="docs/pictures/banner.gif" width="100%" alt="Two small orange creatures on the word CLAWDS. One walks off the end, a mouse pointer catches him and throws him back across the picture. The other one sits there with a rubber duck and watches.">
  </picture>
</p>

# Clawds

Two small orange creatures that live at the bottom of your Windows screen. Peepers has tall eyes and is excited about everything, Squinty squints and has seen it all, and neither of them helps you with your work.

*A fan project, not made or approved by Anthropic. Clawd is Anthropic's character.*

## What they do

<table align="left"><tr><td align="center">
  <picture><source media="(prefers-reduced-motion: reduce)" srcset="docs/pictures/toys.png"><img src="docs/pictures/toys.gif" width="380" alt="The toy box slides up. The mouse hands one of them a jetpack, he flies out of the picture and drops back down."></picture>
  <br>Hand them a toy.
</td></tr></table>
<table align="left"><tr><td align="center">
  <picture><source media="(prefers-reduced-motion: reduce)" srcset="docs/pictures/window.png"><img src="docs/pictures/window.gif" width="380" alt="Both sit on the edge of a window. The mouse drags the window about and they ride along."></picture>
  <br>Move a window, they ride.
</td></tr></table>
<table align="left"><tr><td align="center">
  <picture><source media="(prefers-reduced-motion: reduce)" srcset="docs/pictures/dance.png"><img src="docs/pictures/dance.gif" width="380" alt="Music plays in a small window and both dance to the beat, first jumping, then in sunglasses."></picture>
  <br>Music on? They dance.
</td></tr></table>
<table align="left"><tr><td align="center">
  <picture><source media="(prefers-reduced-motion: reduce)" srcset="docs/pictures/paint.png"><img src="docs/pictures/paint.gif" width="380" alt="One paints the other one as a king at a small easel, then wipes it off and starts again."></picture>
  <br>They paint each other.
</td></tr></table>
<table align="left"><tr><td align="center">
  <picture><source media="(prefers-reduced-motion: reduce)" srcset="docs/pictures/heli.png"><img src="docs/pictures/heli.gif" width="380" alt="One hovers past in a little red helicopter while the other one ducks under it."></picture>
  <br>Walking is optional.
</td></tr></table>
<table align="left"><tr><td align="center">
  <picture><source media="(prefers-reduced-motion: reduce)" srcset="docs/pictures/button.png"><img src="docs/pictures/button.gif" width="380" alt="One sits on a big green thing and lowers his paw toward its red button. The other one sweats."></picture>
  <br>Nobody knows what it does.
</td></tr></table>
<br clear="all">

- They walk along the bottom of the screen, climb on your windows and ride along when you move one.
- They talk, nap, argue, paint each other, bake pancakes, build a seesaw and fall off it.
- They dance when music plays.
- You can pick them up, throw them, stroke them, and hand them things from the toy box. One of the things is big and green and has a red button. Nobody knows what it does.
- They come up by themselves now and then, go home when they have had enough, and remember their days.

## Start

You need Windows 10 or 11. No admin rights, and nothing else to download: the compiler is part of Windows.

1. **Download** this repository (green button **Code**, then **Download ZIP**) and unpack it.
2. **Build:** open PowerShell in that folder and type

       powershell -ExecutionPolicy Bypass -File build.ps1

3. **Install:**

       powershell -ExecutionPolicy Bypass -File install.ps1

The first one comes up after a few seconds, the other one follows. `-ExecutionPolicy Bypass` is needed because Windows does not run downloaded scripts by default. It counts for that one command only and changes no setting. The scripts are short, have a look at them first.

You can add `-Name "Sam"` (what they call you) and `-StartWithWindows` to the last command. Both can be changed later in the menu.

**Set it up with Claude Code:** open Claude Code in this folder and say: *Read SETUP_FOR_CLAUDE.md and do it.*

## Is this safe?

It is right to ask. A program that knows where your windows are and follows the mouse looks like malware from the outside. So here is everything it can see, and where to read it in the source. All of it is in one small folder, [`src/system`](src/system), which you can read in about ten minutes.

**Off until you switch it on**, in the menu of the little Clawd next to the clock:

| What | Why | File |
|---|---|---|
| THAT a key was pressed, and where the text cursor is. Windows says which key it was; the program uses that only to count a held key once, forgets it when the key is let go, and tells nobody | they sit still and watch while you type | [`Typing.cs`](src/system/Typing.cs) |
| the titles of your browser windows, from the front one to the back, until one is a YouTube video. The others are dropped at once, and of that one only a number made from its title is kept, to notice when the next video starts. Also a copy of the screen where that window is, to find the edge of the player. In Firefox it also asks for the place of the player the way a screen reader does | movie night: they sit down and watch along | [`Browser.cs`](src/system/Browser.cs), [`ScreenPictures.cs`](src/system/ScreenPictures.cs) |
| the title of that video | they make a remark about what it is about | [`Browser.cs`](src/system/Browser.cs) |
| a copy of a strip of the screen where the Claude app is | to find its message box and sit on it | [`ScreenPictures.cs`](src/system/ScreenPictures.cs) |
| one still picture of the screen | the flash of the big green toy | [`ScreenPictures.cs`](src/system/ScreenPictures.cs) |
| whether some program uses the microphone or camera (from a list Windows keeps; neither is ever opened) | the green toy waits until your call is over | [`InCall.cs`](src/system/InCall.cs) |
| moving your mouse pointer | now and then one of them takes it for a walk | [`Desktop.cs`](src/system/Desktop.cs) |

**On from the start:**

| What | Why | File |
|---|---|---|
| where windows are, how big, and which program they belong to. Not their titles, not what is in them. To get the name of a program it asks Windows for the smallest right there is on it | to climb on them, and to make room for a game | [`OtherWindows.cs`](src/system/OtherWindows.cs) |
| where the mouse is and whether a button is down, and how long ago somebody last used mouse or keyboard | to look at it, to be picked up, to nap when you are gone | [`Desktop.cs`](src/system/Desktop.cs) |
| how loud the PC plays, and the beat in it. For the beat it listens to everything the speakers play, turns that into two numbers a hundred times a second, and forgets it. Nothing is recorded, and the microphone is never opened | to dance. The listening for the beat has a switch: "They dance to the beat" | [`Sound.cs`](src/system/Sound.cs) |

**What else you may want to know**

- **It never goes online.** There is no network code in it, and no update check. Try it: block `%LOCALAPPDATA%\Clawds\app\Clawds.exe` in the Windows firewall, and nothing changes. Or look, while it runs, with `Get-NetTCPConnection -OwningProcess (Get-Process Clawds).Id` in PowerShell: it finds nothing, which PowerShell reports as an error.
- **No picture of your screen is ever saved** or sent. They are in memory only, for a moment, and are blanked or given back to Windows after use.
- **No admin rights**, no driver, no service, no keyboard hook. (With "They notice THAT you type" on, Windows tells the program about every key in every program, through what is called raw input. It counts them, and that is all.)
- **It writes in one folder**, `%LOCALAPPDATA%\Clawds`: the program, the settings, what they remember, and `clawds.log`. It is all plain text, have a look. What they remember is mostly their own days, toys and paintings, but also a little about yours: when they were out with you, for example late at night, and the file names of programs (such as `chrome`) whose windows they like to sit on or that were in front for a long time. The log can name programs whose windows they were on or that covered the whole screen, never the title of a window.
- **One key combination** of the whole PC is theirs: Ctrl+Alt+F8 for the toy box. You can change it.
- **Two entries outside of that folder:** the Start menu, and, only if you want it, "start with Windows" in the registry of your user.
- **It goes away completely.** See [Take them off](#take-them-off).

### Don't trust me, check it

Before you build it, open the folder in Claude Code or another assistant and say:

> Read this repo before I run it. Look for network access, keylogging, saved screenshots, hidden downloads, autostart and obfuscated code. Show me the lines.

Or let the test in here do the first round. It only reads:

    powershell -ExecutionPolicy Bypass -File tests\check-source.ps1

It looks for anything that could use the network, checks that only `src/system` touches Windows, that each thing in there is in the one file meant for it, that only the Windows functions on a fixed list are called, and that nothing is packed or already built. It is a help for reading, not a guarantee: it comes from the same people as the program.

Things that look strange at first and are harmless:

- **Long strings of letters** like `wwwwGGGGwww` or `..oo..oo..` are drawings, one letter for each pixel.
- **A list of terrible words** in `clawd_pet_filmsubj.cs`: if one of them is in the title of a video, they make no jokes about it.
- **`CLAWDS_HIDDEN`** is a variable for tests: the program then runs without showing anything. Nobody sets it but you, or a test.
- **It runs in up to three parts:** the icon with the menu starts one that shows them and one that listens for the beat. `Clawds.exe up`, `quit` and so on talk to the running one through two small text files in its folder. Other programs of yours could do that as well: all they can say is what is in the menu.
- **It knows the names of many screenshot tools** (`clawd_pet_still.cs`), so that they stand still while you take a picture. It hides nothing from them.
- **One inner function of Windows Forms** is called by its name, so that a left click opens the menu too (end of `OwnWindows.cs`).
- **It ends a process** only if that is one of these parts.

### Programs built by GitHub

There is no finished program in this repository. GitHub can build one from the source, in the open: [`.github/workflows/build.yml`](.github/workflows/build.yml) does it for every change, runs the tests, and keeps `Clawds.exe` with its SHA-256 under **Actions** (you have to be signed in to GitHub to download it). For the branch `main` GitHub also signs which commit it was built from. With the [GitHub CLI](https://cli.github.com) you can check that:

    gh attestation verify Clawds.exe --repo OWNER/REPOSITORY

That shows where the file comes from. It does not show that the source is good: for that, read it.

The program has no paid signature, so an antivirus or Windows SmartScreen may warn about it. If yours does, make no exception because a README tells you to. Read the source and decide.

## Living with them

**The little Clawd next to the clock** (maybe behind the small arrow there) has the menu: send them up or home, toy box, pause, settings, quit.

**The toy box** opens from there or with **Ctrl+Alt+F8**. Drag a thing out, throw it, put it on a window, give it to one of them. What you don't want any more goes into the trash can on the box.

**A right click on one of them** shows what he remembers.

**Settings** are in the menu. Some more are in `%LOCALAPPDATA%\Clawds\settings.json`, which is read again while they run:

| Name | What it is |
|---|---|
| `sizeMm`, `bigMm` | how wide they are in millimetres, at home and when they are out |
| `name1`, `name2`, `owner` | what they are called, and what they call you |
| `toyBoxKey` | the keys for the toy box |
| `monitor` | the screen they come up on: 0, 1, 2, or -1 for the main one (quit and start them again after changing it) |
| `eventMinutes` | how often something bigger happens |

While a game fills the screen they sit quietly at its edge, or hide if you switch that on.

## Take them off

    powershell -ExecutionPolicy Bypass -File uninstall.ps1

They go home, and the program, the Start menu entry and the start with Windows are removed. It asks before it deletes what they remember. If you say yes, the folder `%LOCALAPPDATA%\Clawds` is gone too (unless you have put files of your own in it: those stay). To answer beforehand, add `-DeleteMemories` or `-KeepMemories`. If you no longer have this folder here, the same script is in `%LOCALAPPDATA%\Clawds\app`.

## Known limits

- Windows 10 and 11 only. No Mac, no Linux.
- It has been used day to day on Windows 10 only. Windows 11 has the same parts and should work, but nobody has checked yet.
- One, two and three screens, also with different scalings, are played through in the self-test. Real screens sometimes tell Windows a wrong size: then set `sizeMm`.
- Movie night works best with Firefox. In Chrome, Edge, Brave and Vivaldi the player is found by its edge alone, and that misses sometimes.
- They dance to a clear beat. Quiet or very free music leaves them cold.
- They can't be on top of a game that has the screen for itself.
- They speak English only.
- They use about 60 MB of memory and a few percent of one processor core while they are up.

## How it's built

C# for the compiler that comes with Windows (C# 5, so no `$""`, no `?.`), WinForms, no libraries, no project file.

| Where | What |
|---|---|
| `src/system/` | everything that touches Windows |
| `src/clawds_host.cs` | the icon next to the clock and its menu. It starts the part that shows them |
| `src/clawd_pet.cs` | the brain: what each of them does next. It only knows the interface `IWorld`, so it runs the same on a real desktop and on a made-up one |
| `src/clawd_pet_body.cs`, `clawd_pet_limbs.cs`, `clawd_pet_draw.cs` | the body: springs, legs, drawing |
| `src/clawd_pet_more.cs` | the list of the acts, and when each can happen |
| `src/clawd_pet_solo*.cs`, `clawd_pet_two*.cs`, `clawd_pet_quiet.cs`, `clawd_pet_play.cs` | the acts themselves |
| `src/clawd_pet_words*.cs`, `clawd_pet_*lines*.cs` | what they say. How a line is written is at the top of `clawd_pet_talk.cs` |
| `src/clawd_pet_toy*.cs` | the toy box |
| `src/clawds_selftest.cs`, `tests/`, `scenes/` | tests and made-up desktops |

In the comments, "the owner" is whoever sits at the PC, "the place below the screen" is where they live when they are not up, and "the green one" is the thing with the red button.

### Add an act

1. Make a new file, `src/clawd_pet_myact.cs`. An act is a method that says step by step what he does. `yield return 1.2f` waits 1.2 seconds, the fields of `P` are his pose:

   ```csharp
   using System.Collections;

   partial class Buddy {
     // he stretches as high as he can, looks around proudly, and is himself again
     public IEnumerator S_Stretch() {
       if (!OnSurf) yield break;
       P.turn = 0;
       P.a0 = P.a1 = 2.4f;               // both arms straight up
       P.hip = 5;                        // on the tips of his feet
       P.eyes = "happy";
       yield return 1.2f;                // wait 1.2 seconds
       Say(who == 1 ? "I'm a tower!" : "taller. for a moment");
       yield return For(1.5, delegate(float k) { P.lx = Sin2(k * 6.28); });   // k goes from 0 to 1
       P.a0 = P.a1 = 0;
       P.hip = 3;
       P.eyes = null;
       P.lx = 0;
       yield return 0.4f;
     }
   }
   ```

2. Put it on the list, in `MoreInit` in `src/clawd_pet_more.cs`: name, size (1 small, 2 middle, 3 big), how often, where it can happen, what to do.

   ```csharp
   One("stretch", 1, 1.0, Anywhere, delegate(Buddy b) { return b.S_Stretch(); });
   ```

3. Look at it without waiting for it. Copy `scenes\hello.txt` to `scenes\mine.txt`, write `force 9 x.stretch` in place of `force 9 x.pancake`, build again, and draw it:

       & .\build\Clawds.exe scene scenes\mine.txt | Out-Host

   It says where the pictures are. More about scenes: [scenes/README.md](scenes/README.md).

### Run the tests

    & .\build\Clawds.exe selftest | Out-Host
    powershell -ExecutionPolicy Bypass -File tests\check-source.ps1

The self-test plays through made-up desktops in quick motion, half of the time with everything switched on. Nothing is shown, and nothing real is looked at. `selftest 10` goes on for ten minutes. (Without the `| Out-Host`, PowerShell does not wait for it.)

## Licence

[MIT](LICENSE). It covers the code, not Anthropic's character. What else is in here and what isn't: [THIRD_PARTY.md](THIRD_PARTY.md). Found a security problem? [SECURITY.md](SECURITY.md).
