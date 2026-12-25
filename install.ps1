# Copies the Clawds to %LOCALAPPDATA%\Clawds and starts them. No admin rights.
#   powershell -ExecutionPolicy Bypass -File install.ps1 [-Name "Sam"] [-StartWithWindows] [-NoStart]
#   -Name              what they call you. Leave it out and they do without a name
#   -StartWithWindows  starts them a few minutes after you sign in
#   -NoStart           only copies
# What it does to your PC: one folder, one entry in the Start menu, and with -StartWithWindows one entry in
# HKEY_CURRENT_USER\Software\Microsoft\Windows\CurrentVersion\Run. uninstall.ps1 takes all of it away.
# For a trial in another folder set the variable CLAWDS_DATA first: then only that folder is used.
param([string]$Name, [switch]$StartWithWindows, [switch]$NoStart)
$ErrorActionPreference = 'Stop'
$here = Split-Path -Parent $MyInvocation.MyCommand.Path
$trial = [bool]$env:CLAWDS_DATA
$data = if ($trial) { $env:CLAWDS_DATA } else { Join-Path $env:LOCALAPPDATA 'Clawds' }
$app = Join-Path $data 'app'
$exe = Join-Path $app 'Clawds.exe'

# takes what build.ps1 has built, or builds it now
$new = Join-Path $here 'build\Clawds.exe'
if (-not (Test-Path -LiteralPath $new)) {
  & (Join-Path $here 'build.ps1')
  if (-not (Test-Path -LiteralPath $new)) { exit 1 }
}

# if they are here already, they go home first
if (Test-Path -LiteralPath $exe) {
  & $exe quit | Out-Null
  for ($i = 0; $i -lt 40; $i++) {
    if (-not (Get-Process Clawds -ErrorAction SilentlyContinue | Where-Object { $_.Path -eq $exe })) { break }
    Start-Sleep -Milliseconds 500
  }
}

New-Item -ItemType Directory -Force -Path $app | Out-Null
Copy-Item -LiteralPath $new, (Join-Path $here 'uninstall.ps1') -Destination $app -Force
if ($PSBoundParameters.ContainsKey('Name')) { & $exe name "$Name" | Out-Host }
if ($StartWithWindows) { & $exe autostart on | Out-Host }

# the entry in the Start menu
if (-not $trial) {
  $link = Join-Path ([Environment]::GetFolderPath('Programs')) 'Clawds.lnk'
  $s = (New-Object -ComObject WScript.Shell).CreateShortcut($link)
  $s.TargetPath = $exe
  $s.WorkingDirectory = $app
  $s.Description = 'Two small creatures that live on your screen'
  $s.Save()
}
Write-Host "INSTALLED in $app"

if ($NoStart) {
  Write-Host 'not started (-NoStart)'
} else {
  Start-Process -FilePath $exe -WorkingDirectory $app
  Write-Host "STARTED. The first one comes up in a few seconds, the second one follows. What happens is written in $data\clawds.log"
}
