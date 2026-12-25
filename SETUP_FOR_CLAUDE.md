# Set up the Clawds (for an agent)

You are setting up a small desktop program for the person you are talking to: two creatures that walk about on the Windows screen. The source is in `src`, it is built here with the C# compiler of Windows. You need about five minutes. Do the steps in order, and read the output of each one.

## Rules

- No admin rights. If something asks for them, stop and tell the person.
- No antivirus exceptions, and nothing switched off.
- No change to Windows settings. The only entry you may make is "start with Windows", and only if the person says yes. (The installer also puts a shortcut in the Start menu.)
- Upload nothing, download nothing.
- If the person has not looked at the source yet, offer to do it first: read `src/system` and the four scripts (`build.ps1`, `install.ps1`, `uninstall.ps1`, `tests/check-source.ps1`), and say in a few sentences what the program can see and do. Point at the lines.
- Don't end programs that are not `Clawds.exe`.
- Windows only. On a Mac or on Linux: stop, and say that it only runs on Windows 10 or 11. WSL does not count: run the commands in the PowerShell of Windows.

Is this only a trial, and nothing of it should stay or be seen? Then read the last section first and set its two variables before step 3. In a trial the program is in the `app` folder inside `CLAWDS_DATA` and the log is directly in it, so step 6 is `$env:CLAWDS_DATA\app\Clawds.exe` and `$env:CLAWDS_DATA\clawds.log` (in Bash `"$CLAWDS_DATA/app/Clawds.exe"` and `"$CLAWDS_DATA/clawds.log"`). Set both variables again in every new shell, for the uninstall too.

All commands are for PowerShell, in the folder of this file. If your shell is Bash (Git Bash): the lines that start with `powershell` work there as they are, and these replace the others:

    cmd //c ver                                                              # step 1
    ls /c/Windows/Microsoft.NET/Framework64/v4.0.30319/csc.exe               # step 1
    ./build/Clawds.exe selftest | cat                                        # step 4
    "$LOCALAPPDATA/Clawds/app/Clawds.exe" status | cat                       # step 6
    tail -n 12 "$LOCALAPPDATA/Clawds/clawds.log"                             # step 6
    "$LOCALAPPDATA/Clawds/app/Clawds.exe" > /dev/null 2>&1 &                 # start it again after quit

If your tools are not allowed to run `powershell`, don't look for another way: ask the person to allow it.

## 1. Check the PC

    [Environment]::OSVersion.Version
    Test-Path "$env:windir\Microsoft.NET\Framework64\v4.0.30319\csc.exe"

The first number has to be 10 (Windows 11 says 10, too) and the second line `True`. If it is `False`, try `Framework` in place of `Framework64`; `build.ps1` looks in both. If neither is there, stop and tell the person that the .NET Framework 4 compiler is missing.

## 2. Ask two things

1. "What should they call you?" (up to 16 letters; nothing is fine too)
2. "Should they start by themselves with Windows? You can change that later." (yes or no)

Wait for the answers. If nobody can answer, take no name and no.

## 3. Build

    powershell -ExecutionPolicy Bypass -File build.ps1

The last line has to be `BUILT ...\build\Clawds.exe`. It takes a few seconds.

## 4. Self-test

    & .\build\Clawds.exe selftest | Out-Host

Keep the `| Out-Host`: without a pipe PowerShell does not wait for the program and shows nothing. It plays through made-up desktops for up to a minute; nothing appears on the screen. Then the test that reads the source and the built program:

    powershell -ExecutionPolicy Bypass -File tests/check-source.ps1

The last line of both has to be `ALL PASS`. If a line says `FAIL`, don't install: show the person that line.

## 5. Install and start

Put in the answers of step 2. Leave out `-Name` if there is no name, and `-StartWithWindows` if the answer was no. (No name and no start with Windows: just `-File install.ps1`.)

    powershell -ExecutionPolicy Bypass -File install.ps1 -Name "Sam" -StartWithWindows

To copy without starting, add `-NoStart`.

## 6. Check that both really come up

Wait 45 seconds, then:

    & "$env:LOCALAPPDATA\Clawds\app\Clawds.exe" status | Out-Host
    Get-Content "$env:LOCALAPPDATA\Clawds\clawds.log" -Tail 12

`status` should say `on the screen` for Peepers and for Squinty. The log should have the lines `Peepers is up` and `Squinty is up`. If only Peepers is there, wait another 30 seconds and look again: the second one takes his time on the first day, and he waits while something is full screen. Then ask the person whether they see two small orange creatures at the bottom of the main screen.

## 7. Tell the person

In your own short words:

- They live next to the clock: the little orange Clawd (maybe behind the small arrow `^`). Click it to send them up or home, pause, quit, and for the settings.
- **Ctrl+Alt+F8** opens the toy box (if `status` shows `toy box key: none`, another program has these keys: open it from the menu, or change `toyBoxKey`). Toys can be dragged and thrown, the Clawds too. Right click on one for more.
- They go home by themselves after a while and come back later. That is normal.
- They know where windows are, where the mouse is and how loud the PC plays. Nothing leaves the PC. The whole list is in `README.md` under "Is this safe?".
- More is possible, but **off** until they switch it on in the menu under Settings: noticing THAT somebody types, movie night with YouTube, sitting on the message box of the Claude app, a picture of the screen for the flash of the green toy, waiting while they are in a call, taking the mouse. Don't switch any of it on yourself unless they ask you to.
- How to take them off: step 9.

## 8. If something is wrong

**"running scripts is disabled on this system".** Start the script the way it is written above, with `powershell -ExecutionPolicy Bypass -File ...`. That is for this one run only. Don't use `Set-ExecutionPolicy`. If it is still refused, the PC is managed by somebody else: stop and say so.

**The program disappears after building, or "access denied" when it starts.** Probably the antivirus: the program is brand new, was built on this PC and has no signature. Make no exception and switch nothing off. Tell the person what the antivirus says and let them decide.

**Too small, too big, or blurred.** They measure in millimetres, and some screens tell Windows a wrong size. In `%LOCALAPPDATA%\Clawds\settings.json` set `sizeMm` (how wide a Clawd is) and `bigMm` (how wide he gets when he is out), for example 8 and 12, save, and send them home and up again. After a change of the scaling in Windows, quit and start the program again.

**Two monitors, and they are on the wrong one.** They come up on the main monitor of Windows and walk over to the others. To choose another one, set `monitor` in `settings.json` to 0, 1 or 2 (-1 = the main one), then `quit` and start again.

**They don't dance.** They dance once a clear beat has gone on for about ten seconds, not to talking and not to every song. They listen to the standard output of Windows: if the sound goes to another device, they hear nothing. The switch is "They dance to the beat" in the settings. With no sound device at all they simply don't dance.

**Nobody comes up.** Look at the last lines of `clawds.log`. `another one is still there`: `quit`, wait 15 seconds, start again. `it stopped by itself`: show the person the lines above it. While a game or a film fills the screen nobody new comes up.

Other commands: `Clawds.exe up`, `home`, `toys`, `pause`, `resume`, `quit`, `name "Sam"`, `autostart on` or `off`, always with `| Out-Host`. To start it again after `quit`: `Start-Process "$env:LOCALAPPDATA\Clawds\app\Clawds.exe"`, or "Clawds" in the Start menu.

## 9. Take them off

    powershell -ExecutionPolicy Bypass -File uninstall.ps1 -KeepMemories

Ask first whether their toys and paintings should go, too. If the person says yes: `-DeleteMemories` instead of `-KeepMemories`. Without either one the script asks by itself, and you can't answer that. It deletes only the Clawds' own files, and the folder if nothing else is left in it.

## Trying it out without touching anything

Set these in the same PowerShell first (the folder is made if it is not there), and everything lives in that one folder, without a Start menu entry and without the start with Windows:

    $env:CLAWDS_DATA = "C:\some\empty\folder"
    $env:CLAWDS_HIDDEN = "1"      # nothing is shown on the screen, no icon, no keys

In Bash: `export CLAWDS_DATA='C:\some\empty\folder' CLAWDS_HIDDEN=1`, in every new shell.

The program and the log are then in that folder instead of `%LOCALAPPDATA%\Clawds`. `status` and the log say the same as in real life (`on the screen`, `Squinty is up`), although there is nothing to see: the log is the proof. `toy box key` is `none`, and with `-StartWithWindows` you see `starts with Windows: no`, because a trial never touches that entry. Uninstall works the same way, with the variables still set.
