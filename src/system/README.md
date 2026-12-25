# src/system: everything that touches Windows

These files are the only ones that call Windows for the screen, the mouse, keys, other windows, sound, the registry, files and other programs. The rest of the source asks here. `tests/check-source.ps1` proves it.

Read them in this order, it takes about ten minutes:

| File | What is in it |
|---|---|
| `Allowed.cs` | **the switches.** What is off, stays off here |
| `Calls.cs` | the complete list of Windows functions |
| `Typing.cs` | THAT a key was pressed. Which one is used to count a held key once, and is not kept (off at first) |
| `ScreenPictures.cs` | looking at pixels, in memory only (off at first) |
| `Browser.cs` | movie night: is it a YouTube video, and where is it (off at first) |
| `InCall.cs` | is a microphone or camera in use (off at first) |
| `Sound.cs` | how loud the PC plays, and the beat |
| `OtherWindows.cs` | where windows are, so that they can climb on them |
| `Desktop.cs` | monitors and the mouse |
| `Files.cs` | the one folder they write in |
| `Programs.cs` | the parts of the program start each other |
| `StartWithWindows.cs` | the one entry in the registry |
| `OwnWindows.cs` | their own small windows, and the icon next to the clock |
| `Bitmaps.cs` | their own drawings |
