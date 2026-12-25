# Reads the source and checks what the README says about it:
#   1. nothing in it can use the network
#   2. everything that touches Windows (screen, keys, other windows, sound, registry, files, programs) is in src\system
#   3. in there, each of these things is only in the file that is meant for it
#   4. nothing is packed, hidden or already built
#   5. the built program, if there is one, says the same
#
#   powershell -ExecutionPolicy Bypass -File tests\check-source.ps1 [-Program build\Clawds.exe]
#
# It is a help for reading, not a guarantee: somebody who wants to hide something and knows this test can try to get
# around it. So have a look at src\system yourself, too.
#
# It only reads. The last line is ALL PASS, or the number of checks that failed.
param([string]$Program)
$ErrorActionPreference = 'Stop'
$root = Split-Path -Parent (Split-Path -Parent $MyInvocation.MyCommand.Path)
$script:failed = 0

function Report([string]$what, $found) {
  $found = @($found | Where-Object { $_ })
  if ($found.Count -eq 0) { Write-Host "  ok    $what"; return }
  $script:failed++
  Write-Host "  FAIL  $what"
  $found | Select-Object -First 12 | ForEach-Object { Write-Host "          $_" }
}

# ----- the files -----
$all = @(Get-ChildItem -LiteralPath $root -Recurse -File -Force | Where-Object {
  $_.FullName.Substring($root.Length) -notmatch '^\\(\.git|build)\\'
})
$cs = @($all | Where-Object { $_.Extension -eq '.cs' })

# A C# file in three parts: the code without comments and without texts, the texts, and all of it.
# The line ends stay where they are, so that a line number can be given.
$pieces = [regex]'(?s)@"(?:[^"]|"")*"|"(?:\\.|[^"\\\r\n])*"|''(?:\\.[0-9a-fA-F]*|[^''\\\r\n])''|//[^\r\n]*|/\*.*?\*/'
$source = foreach ($f in $cs) {
  $text = [IO.File]::ReadAllText($f.FullName)
  $texts = New-Object Collections.Generic.List[string]
  $code = $pieces.Replace($text, [Text.RegularExpressions.MatchEvaluator]{
    param($m)
    if ($m.Value[0] -ne '/') { $texts.Add($m.Value) }
    '""' + ("`n" * ($m.Value.Split("`n").Count - 1))
  })
  [pscustomobject]@{
    Name = $f.FullName.Substring($root.Length + 1)
    System = $f.FullName.StartsWith((Join-Path $root 'src\system\'))
    Code = $code; Texts = $texts; Raw = $text; Lines = $text.Split("`n")
  }
}

# where a pattern is found in the code: "file:line  what"
function Find([string]$pattern, $files) {
  foreach ($s in $files) {
    foreach ($m in [regex]::Matches($s.Code, $pattern)) {
      $line = $s.Code.Substring(0, $m.Index).Split("`n").Count
      '{0}:{1}  {2}' -f $s.Name, $line, $m.Value.Trim()
    }
  }
}
function FindText([string]$pattern, $files) {
  foreach ($s in $files) { foreach ($t in $s.Texts) { if ($t -match $pattern) { '{0}  {1}' -f $s.Name, $t.Substring(0, [Math]::Min(80, $t.Length)) } } }
}
function Except([string[]]$names) { $source | Where-Object { $names -notcontains (Split-Path -Leaf $_.Name) -or -not $_.System } }

$outside = @($source | Where-Object { -not $_.System })
$system = @($source | Where-Object { $_.System })
Write-Host "$($source.Count) C# files, $($system.Count) of them in src\system"
Report 'the files are there' $(if ($outside.Count -lt 100 -or $system.Count -lt 10) { 'too few files: is this the whole folder?' })

# ----- 1. the network -----
$net = 'System\.Net|\bWebClient\b|\bHttp\w*|\bSocket\w*|\bTcp\w+|\bUdp\w+|\bDns\b|\bWebRequest\b|\bWebBrowser\b|\bFtp\w+|\bSmtp\w*|\bNamedPipe\w+|System\.ServiceModel|System\.Web'
Report 'no network class anywhere' (Find $net $source)
$netDll = '(?i)System\.(Net|Web)|WebClient|ws2_32|wsock32|wininet|winhttp|urlmon|webio|dnsapi|iphlpapi|https?:|ftp:|WinHttp|XMLHTTP|\\\\\\\\\w'
Report 'no network library of Windows and no web address in any text' (FindText $netDll $source)

Report 'no name is written in code numbers (\u0053ocket)' (Find '\\[uU][0-9a-fA-F]{4}' $source)

# ----- 2. Windows is only touched in src\system -----
$touch = [ordered]@{
  'calls into Windows'  = 'DllImport|\bextern\b|ComImport|InteropServices|\bMarshal\b|\bunsafe\b|\bfixed\s*\('
  'the list of Windows functions (Calls.cs)' = '\bCalls\s*\.'
  'the registry'        = 'Microsoft\.Win32|\bRegistry\w*'
  'files'               = '\b(File|Directory)\s*\.|\b(FileStream|FileInfo|DirectoryInfo|DriveInfo|StreamReader|StreamWriter|FileSystemWatcher|IsolatedStorage\w*)\b|\bPath\s*\.\s*GetTemp\w+|\.Save\s*\([^)]*ImageFormat'
  'pictures of the screen' = '\bCopyFromScreen\b|\bBitBlt\b|\bPrintWindow\b|\bGetPixel\w*\s*\(\s*IntPtr'
  'other programs'      = '\bProcess(StartInfo|es)?\b\s*[.(]|\bnew\s+Process|\bProcessStartInfo\b'
  'mouse and monitors'  = '\bCursor\s*\.\s*(Position|Clip)|\bScreen\s*\.\s*(AllScreens|PrimaryScreen|From\w+)|\bSystemInformation\b'
  'clipboard and keys'  = '\bClipboard\b|\bSendKeys\b|\bControl\s*\.\s*(ModifierKeys|MouseButtons)|\bIsKeyLocked\b|\bKeyboard\b'
  'the environment'     = '\bGetEnvironmentVariable\w*|\bGetFolderPath\b|\bEnvironment\s*\.\s*(UserName|MachineName|UserDomainName|GetCommandLineArgs)'
  'code made or loaded while it runs' = 'System\.Reflection|\bAssembly\b|\bActivator\b|\bCSharpCodeProvider\b|\bCodeDom\b|\bInvokeMember\b|\bGetMethods?\b|\bType\s*\.\s*GetType|\bGetType\s*\(\s*[^)\s]|\bDynamicMethod\b|\bdynamic\b'
}
foreach ($k in $touch.Keys) { Report "outside src\system: $k" (Find $touch[$k] $outside) }

# ----- 3. inside, each thing has one place -----
Report 'DllImport only in Calls.cs' (Find '\bDllImport\b|\bextern\b' (Except 'Calls.cs'))
# the complete list of Windows functions. A new one has to be written down here, too
$known = @'
AccessibleObjectFromWindow BitBlt ClientToScreen CloseHandle CreateCompatibleDC CreateDC
CreateDIBSection DeleteDC DeleteObject DestroyIcon DwmFlush DwmGetWindowAttribute EnumWindows
GdiFlush GetAsyncKeyState GetClassName GetClientRect GetCursorInfo GetCursorPos GetDC GetDeviceCaps
GetForegroundWindow GetGUIThreadInfo GetLastInputInfo GetRawInputData GetTickCount64 GetWindowLong
GetWindowPlacement GetWindowRect GetWindowText GetWindowTextLength GetWindowThreadProcessId
IsHungAppWindow IsIconic IsWindow IsWindowVisible IsZoomed OpenProcess PatBlt PostMessage
QueryFullProcessImageName RegisterHotKey RegisterRawInputDevices ReleaseDC SelectObject SetCursorPos
SetProcessDPIAware SetWindowDisplayAffinity SetWindowLong SetWindowPos ShowWindow
SHQueryUserNotificationState timeBeginPeriod timeEndPeriod UnregisterHotKey UpdateLayeredWindow
'@ -split '\s+' | Where-Object { $_ }
$calls = $source | Where-Object { $_.Name -eq 'src\system\Calls.cs' }
Report 'only the Windows functions on the list are called, under their own names' $(
  $names = [regex]::Matches($calls.Code, '\bextern\s+[\w.]+\s+(\w+)\s*\(') | ForEach-Object { $_.Groups[1].Value }
  $names | Where-Object { $known -cnotcontains $_ }
  if (@($names).Count -ne [regex]::Matches($calls.Code, '\bextern\b').Count) { 'a line with extern that this test cannot read' }
  Find '\bEntryPoint\b' $source
)
Report 'they are in user32, gdi32, dwmapi, kernel32, shell32, oleacc and winmm' $(
  $dlls = [regex]::Matches($calls.Raw, 'DllImport\s*\(\s*"([^"]*)"') | ForEach-Object { $_.Groups[1].Value }
  $dlls | Where-Object { $_ -notmatch '^(user32|gdi32|dwmapi|kernel32|shell32|oleacc|winmm)\.dll$' }
  if (@($dlls).Count -ne [regex]::Matches($calls.Code, '\bDllImport\b').Count) { 'a DllImport that this test cannot read' }
)
Report 'objects of Windows only in Sound.cs and Browser.cs' (Find '\bComImport\b|\bGetTypeFrom\w+|\bGetActiveObject\b' (Except 'Sound.cs', 'Browser.cs'))
Report 'inner parts of .NET only for the built-in pictures (Files.cs) and the menu (OwnWindows.cs)' $(
  Find '\bReflection\b|\bAssembly\b|\bGetMethods?\b|\bInvokeMember\b' (Except 'Files.cs', 'OwnWindows.cs')
  Find '\bAssembly\s*\.\s*(?!GetExecutingAssembly)\w+|\bActivator\b|\bType\s*\.\s*GetType|\bCodeDom\b|\bGetDelegateFor\w+' $source
  if ([regex]::Matches(($system | Where-Object { $_.Name -like '*OwnWindows.cs' }).Code, '\bGetMethod\b').Count -gt 1) { 'OwnWindows.cs: more than the one for the menu' }
)
Report 'the state of a key or button is asked only in Desktop.cs, for the three mouse buttons' $(
  Find '\bGetAsyncKeyState\b' (Except 'Desktop.cs', 'Calls.cs')
  Find '\bGetAsyncKeyState\s*\((?!Left\)|button\))' ($system | Where-Object { $_.Name -like '*Desktop.cs' })
)
Report 'the registry only in StartWithWindows.cs and InCall.cs' (Find '\bRegistry\w*' (Except 'StartWithWindows.cs', 'InCall.cs'))
Report 'the registry is written only in StartWithWindows.cs' (Find '\b(SetValue|CreateSubKey|DeleteValue|DeleteSubKey\w*)\b' (Except 'StartWithWindows.cs'))
Report 'files only in Files.cs (and the lines between its own parts in Programs.cs)' (Find $touch['files'] (Except 'Files.cs', 'Programs.cs'))
Report 'programs are started only in Programs.cs' (Find '\bProcess\s*\.\s*Start\b|\bShellExecute\w*|\bCreateProcess\w*|\bWinExec\b' (Except 'Programs.cs'))
Report 'the programs that are started: this one and the Explorer' (($source | Where-Object { $_.Name -eq 'src\system\Programs.cs' }).Texts |
  Where-Object { $_ -match '(?i)\.(exe|cmd|bat|ps1|vbs|js|msi)\b|cmd|powershell' -and $_ -ne '"explorer.exe"' })
Report 'pictures of the screen only in ScreenPictures.cs' (Find '\bCopyFromScreen\b|\bBitBlt\b|\bPrintWindow\b' (Except 'ScreenPictures.cs', 'Calls.cs'))
Report 'ScreenPictures.cs saves nothing' (Find '\bFiles\b|\bSave\b|\bWrite\w*\b|\bPipe\b' ($system | Where-Object { $_.Name -like '*ScreenPictures.cs' }))
Report 'key presses only in Typing.cs' (Find '\b(RegisterRawInputDevices|GetRawInputData)\b' (Except 'Typing.cs', 'Calls.cs'))
Report 'Typing.cs writes and tells nothing' (Find '\bFiles\b|\bSave\b|\bWrite\w*\b|\bPipe\b|\bLog\b' ($system | Where-Object { $_.Name -like '*Typing.cs' }))
Report 'the title of a window only in Browser.cs' (Find '\bGetWindowText\b' (Except 'Browser.cs', 'Calls.cs'))
Report 'every switch is asked in the file it belongs to' $(
  $asks = 'Typing.cs Typing', 'ScreenPictures.cs FlashPicture', 'Desktop.cs ClaudeWindow', 'OtherWindows.cs ClaudeWindow',
    'OtherWindows.cs Typing', 'Browser.cs Movies',
    'Browser.cs VideoTitles', 'InCall.cs CallCheck', 'Desktop.cs MoveMouse', 'Sound.cs Beat'
  foreach ($a in $asks) {
    $file, $switch = $a.Split(' ')
    if (-not (Find "\bAllowed\s*\.\s*$switch\b" ($system | Where-Object { (Split-Path -Leaf $_.Name) -eq $file }))) { "$file does not ask Allowed.$switch" }
  }
  # a ScreenPiece asks before every look, and whoever makes one has to say which switch that is
  if (-not (Find '\bif \(!allowed\(\)\) return null;' ($system | Where-Object { $_.Name -like '*ScreenPictures.cs' }))) { 'ScreenPiece does not ask' }
  Find '\bnew\s+ScreenPiece\s*\((?!delegate \{ return Allowed\.(Movies|ClaudeWindow); \}\))' $source
)
$first = [regex]::Match(($source | Where-Object { $_.Name -eq 'src\clawd_pet.cs' }).Code, '(?s)public bool grabCursor.*?;').Value
Report 'a fresh copy starts with all of them off' $(
  foreach ($k in 'readTyping', 'chatBar', 'movies', 'videoTitles', 'flashPicture', 'callCheck', 'grabCursor') { if ($first -notmatch "\b$k\s*=\s*false\b") { "$k is not off" } }
)
Report 'never: keyboard hooks, pressing keys, the memory of other programs, the clipboard' `
  (Find '\b(SetWindowsHook\w*|SendInput|keybd_event|mouse_event|ReadProcessMemory|WriteProcessMemory|OpenProcessToken|VirtualAlloc\w*|CreateRemoteThread|GetClipboardData|OpenClipboard|GetKeyboardState|GetKeyState)\b' $source)

# ----- 4. nothing opaque -----
$kinds = '.cs', '.ps1', '.md', '.txt', '.yml', '.png', '.gif', '.gitignore', '.gitattributes', ''
Report 'only source, texts and pictures' ($all | Where-Object { $kinds -notcontains $_.Extension } | ForEach-Object { $_.FullName.Substring($root.Length + 1) })
Report 'no program under another name' ($all | Where-Object { $_.Length -gt 1 } | ForEach-Object {
  $s = [IO.File]::OpenRead($_.FullName); $a = $s.ReadByte(); $b = $s.ReadByte(); $s.Dispose()
  if (($a -eq 0x4D -and $b -eq 0x5A) -or ($a -eq 0x50 -and $b -eq 0x4B) -or ($a -eq 0x1F -and $b -eq 0x8B)) { $_.FullName.Substring($root.Length + 1) }
})
Report 'every .png is a picture and nothing else: no texts, no other data in it or behind it' ($all | Where-Object { $_.Extension -eq '.png' } | ForEach-Object {
  $b = [IO.File]::ReadAllBytes($_.FullName); $good = $b.Length -gt 60 -and $b[0] -eq 0x89 -and $b[1] -eq 0x50; $at = 8; $kind = ''
  while ($good -and $at + 12 -le $b.Length) {
    $size = ([long]$b[$at] -shl 24) + ([long]$b[$at + 1] -shl 16) + ([long]$b[$at + 2] -shl 8) + $b[$at + 3]
    $kind = [Text.Encoding]::ASCII.GetString($b, $at + 4, 4); $at += 12 + $size
    if ('IHDR', 'PLTE', 'IDAT', 'IEND', 'tRNS', 'sRGB', 'gAMA', 'pHYs' -cnotcontains $kind) { $good = $false }
    if ($kind -eq 'IEND') { break }
  }
  if (-not $good -or $kind -ne 'IEND' -or $at -ne $b.Length) { $_.FullName.Substring($root.Length + 1) }
})
Report 'every .gif is a moving picture and nothing else: no texts, no other data in it or behind it' ($all | Where-Object { $_.Extension -eq '.gif' } | ForEach-Object {
  $b = [IO.File]::ReadAllBytes($_.FullName); $good = $b.Length -gt 60 -and [Text.Encoding]::ASCII.GetString($b, 0, 6) -ceq 'GIF89a'; $at = 13; $end = $false
  if ($good -and ($b[10] -band 128)) { $at += 3 * [Math]::Pow(2, ($b[10] -band 7) + 1) }
  while ($good -and -not $end -and $at -lt $b.Length) {
    if ($b[$at] -eq 0x3B) { $end = $true; $at++; break }
    if ($b[$at] -eq 0x2C) {
      # one picture: its place, maybe its own colors, then the picture itself
      if ($b[$at + 9] -band 128) { $at += 3 * [Math]::Pow(2, ($b[$at + 9] -band 7) + 1) }
      $at += 11
    } elseif ($b[$at] -eq 0x21 -and $b[$at + 1] -eq 0xF9 -and $b[$at + 2] -eq 4 -and $b[$at + 7] -eq 0) {
      # how long a picture stays
      $at += 2
    } elseif ($b[$at] -eq 0x21 -and $b[$at + 1] -eq 0xFF -and $b[$at + 2] -eq 11 -and $b[$at + 14] -eq 3 -and $b[$at + 18] -eq 0 -and
        [Text.Encoding]::ASCII.GetString($b, $at + 3, 11) -ceq 'NETSCAPE2.0') {
      # "start again at the end"
      $at += 2
    } else { $good = $false; break }
    while ($at -lt $b.Length -and $b[$at] -ne 0) { $at += 1 + $b[$at] }
    $at++
  }
  if (-not $good -or -not $end -or $at -ne $b.Length) { $_.FullName.Substring($root.Length + 1) }
})
Report 'no encoded data (long texts of letters and numbers; the drawings made of a few letters are none)' $(foreach ($s in $source) {
  foreach ($t in $s.Texts) { foreach ($m in [regex]::Matches($t, '[A-Za-z0-9+/=_-]{160,}')) {
    $different = @($m.Value.ToCharArray() | Select-Object -Unique).Count
    if ($different -gt 36 -or ($m.Value -match '^[0-9a-fA-F]+$' -and $m.Value -match '[0-9]' -and $different -gt 12)) { '{0}  {1}...' -f $s.Name, $m.Value.Substring(0, 60) }
  } }
})
Report 'no long rows of numbers, which could be a program' (Find '(?:(?:0x[0-9a-fA-F]+|\d+)\s*,\s*){300}' $source)
Report 'the scripts and the GitHub build fetch nothing, switch nothing off and hide nothing' $(
  $bad = '(?i)Invoke-WebRequest|Invoke-RestMethod|\biwr\b|\birm\b|\bcurl\b|\bwget\b|WebClient|BitsTransfer|DownloadString|DownloadFile|Invoke-Expression|\biex\b|https?:|FromBase64|EncodedCommand|MpPreference|Set-ExecutionPolicy|RunAs|WindowStyle|schtasks|ScheduledTask|New-Service|secrets\.'
  foreach ($f in $all | Where-Object { '.ps1', '.yml' -contains $_.Extension -and $_.Name -ne 'check-source.ps1' }) {
    $n = 0
    foreach ($l in [IO.File]::ReadAllLines($f.FullName)) {
      $n++
      if ($l -match $bad) { '{0}:{1}  {2}' -f $f.Name, $n, $l.Trim() }
      if ($l -match '^\s*(-\s*)?uses:' -and $l -notmatch 'uses: actions/[\w-]+@[0-9a-f]{40}\b') { '{0}:{1}  not fixed to one commit: {2}' -f $f.Name, $n, $l.Trim() }
    }
  }
)
Report 'nothing is unpacked or decoded' (Find 'FromBase64\w*|\bDeflateStream\b|\bGZipStream\b|System\.IO\.Compression|\bCryptoStream\b|System\.Security\.Cryptography' $source)
Report 'src\system can be read: no line over 150 signs, one statement a line' $(foreach ($s in $system) {
  for ($i = 0; $i -lt $s.Lines.Count; $i++) { if ($s.Lines[$i].TrimEnd().Length -gt 150) { '{0}:{1} is {2} long' -f $s.Name, ($i + 1), $s.Lines[$i].Length } }
  $n = 0
  foreach ($l in $s.Code.Split("`n")) { $n++; if ($l -notmatch '\bfor\s*\(|^\s*(void \w+\(\); ?)+\s*$' -and [regex]::Matches($l, ';').Count -gt 3) { '{0}:{1} has too much in it' -f $s.Name, $n } }
})

# ----- 5. the built program -----
if (-not $Program) { $Program = Join-Path $root 'build\Clawds.exe' }
if (Test-Path -LiteralPath $Program) {
  $bytes = [IO.File]::ReadAllBytes((Resolve-Path -LiteralPath $Program).ProviderPath)
  $refs = [Reflection.Assembly]::ReflectionOnlyLoad($bytes).GetReferencedAssemblies() | ForEach-Object { $_.Name }
  Report 'the program uses only: mscorlib, System, System.Core, System.Drawing, System.Windows.Forms' `
    ($refs | Where-Object { 'mscorlib', 'System', 'System.Core', 'System.Drawing', 'System.Windows.Forms' -notcontains $_ })
  # names are in there with one byte a letter, texts with two
  $text = [Text.Encoding]::GetEncoding(28591).GetString($bytes) + [Text.Encoding]::Unicode.GetString($bytes) + [Text.Encoding]::Unicode.GetString($bytes, 1, $bytes.Length - 1)
  Report 'no network class in the program' ([regex]::Matches($text, 'System\.Net\b|System\.Web\b|https?://\w') | ForEach-Object { $_.Value } | Select-Object -Unique)
  Report 'no other library in the program' ([regex]::Matches($text, '(?i)[\w-]{2,30}\.dll\b') | ForEach-Object { $_.Value.ToLowerInvariant() } | Select-Object -Unique |
    Where-Object { $_ -notmatch '^(user32|gdi32|dwmapi|kernel32|shell32|oleacc|winmm|mscoree)\.dll$' })
} else {
  Write-Host "  --    the program is not built yet, so only the source was read"
}

if ($script:failed) { Write-Host "$script:failed FAILED"; exit 1 }
Write-Host 'ALL PASS'
exit 0
