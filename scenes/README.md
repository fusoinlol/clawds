# Scenes

A scene is a text file that describes a made-up desktop and what happens on it. The program plays it and draws every picture into a file. Nothing is shown on your screen, and nothing of your real desktop is in it.

    & .\build\Clawds.exe scene scenes\hello.txt | Out-Host

The pictures are then in `%LOCALAPPDATA%\Clawds\scenes\hello`, together with `trace.txt` (what they did and said, and when) and `path.txt` (where they were). The same scene with the same `seed` gives the same pictures.

One line is one thing. Times are in seconds, places in pixels, `#` starts a comment.

| Line | What it does |
|---|---|
| `screen 0 0 1600 900`, `work 0 0 1600 860` | the screen, and the part of it above the taskbar |
| `screen2 1600 0 1920 1080` | a second screen |
| `size 4` | how many pixels one of his own pixels is |
| `seed 7`, `end 60`, `fps 20` | the dice, how long, how many pictures a second |
| `life new` | what they remember: `none`, `new`, `day3` or `rich` |
| `date 2026-06-02 15:00` | which day it is there. Try December 24 |
| `appear 0`, `x0 700`, `trip 1 combo jump` | when, where, who and how the first one comes up (1 = Peepers, 2 = Squinty) |
| `visit 3 400` | the other one is there at second 3, 400 pixels to the right |
| `window notes 0 99 180 420 460 330 "Notes" dark` | a window: name, from, to, left, top, width, height, title |
| `movewin notes 10 2 300 200` | it moves: when, how long, how far |
| `cursor 0 1300 200`, `move 9 1 420 480` | the mouse: where at first, then when, how long, where to |
| `click 12`, `down 14 16` | a click, and the button held down from 14 to 16 |
| `type 20 25 6` | somebody types, six keys a second |
| `music 18 40 112` | music with 112 beats a minute |
| `force 9 x.pancake` | he does this now. The names are in `src/clawd_pet_more.cs` (put `x.` in front) |
| `cmd 5 toys open` | what the menu would send: the toy box opens |
| `cfg "movies": true` | a setting, like in `settings.json` |
| `camera 0 200 1600 700` | which part of the desktop is in the picture |
| `clean` | without the line of text at the top |

The rest is in `Parse` in `src/clawd_pet_host.cs`.
