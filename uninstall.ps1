# Takes the Clawds off this PC: sends them home, removes the program, the entry in the Start menu and the entry that
# starts them with Windows. Asks before it deletes what they remember (their toys, paintings, days, settings).
#   powershell -ExecutionPolicy Bypass -File uninstall.ps1 [-DeleteMemories | -KeepMemories]
param([switch]$DeleteMemories, [switch]$KeepMemories)
$ErrorActionPreference = 'Stop'
$trial = [bool]$env:CLAWDS_DATA
$data = if ($trial) { $env:CLAWDS_DATA } else { Join-Path $env:LOCALAPPDATA 'Clawds' }
$app = Join-Path $data 'app'
$exe = Join-Path $app 'Clawds.exe'

# only the program in that folder, never another one with the same name
function Mine { Get-Process Clawds -ErrorAction SilentlyContinue | Where-Object { $_.Path -eq $exe } }

if (Test-Path -LiteralPath $exe) {
  & $exe quit | Out-Null
  for ($i = 0; $i -lt 40 -and (Mine); $i++) { Start-Sleep -Milliseconds 500 }
  Mine | Stop-Process -Force -Confirm:$false
  & $exe autostart off | Out-Null
  Start-Sleep -Milliseconds 500
}
if (-not $trial) {
  # the entry that starts them with Windows, also if the program itself is gone already
  Remove-ItemProperty -Path 'HKCU:\Software\Microsoft\Windows\CurrentVersion\Run' -Name Clawds -ErrorAction SilentlyContinue
  $link = Join-Path ([Environment]::GetFolderPath('Programs')) 'Clawds.lnk'
  if (Test-Path -LiteralPath $link) { Remove-Item -LiteralPath $link -Force }
}
foreach ($f in 'Clawds.exe', 'uninstall.ps1') {
  $p = Join-Path $app $f
  if (Test-Path -LiteralPath $p) { Remove-Item -LiteralPath $p -Force }
}
if ((Test-Path -LiteralPath $app) -and -not (Get-ChildItem -LiteralPath $app -Force)) { Remove-Item -LiteralPath $app }
Write-Host 'The program is gone.'

if (-not (Test-Path -LiteralPath $data)) { exit 0 }
if (-not $DeleteMemories -and -not $KeepMemories) {
  $a = Read-Host 'Also delete what they remember: their toys, paintings, days and your settings? Type yes to delete, anything else keeps it'
  $DeleteMemories = $a -eq 'yes'
}
if (-not $DeleteMemories) { Write-Host "Kept: $data"; exit 0 }

# only their own files, by name. A file that somebody else put there stays
$theirs = '^(pet_.*|clawd_finds\.txt|clawds\.log.*|settings\.json.*|selftest\.txt|ask\..*|answer\..*|test\.tmp)$'
Get-ChildItem -LiteralPath $data -File -Force | Where-Object { $_.Name -match $theirs } | Remove-Item -Force
$scenes = Join-Path $data 'scenes'
if (Test-Path -LiteralPath $scenes) { Remove-Item -LiteralPath $scenes -Recurse -Force }
if (-not (Get-ChildItem -LiteralPath $data -Force)) {
  Remove-Item -LiteralPath $data
  Write-Host 'Everything is deleted.'
} else {
  Write-Host "Their files are deleted. Something else is still in $data, so the folder stays."
}
