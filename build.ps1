# Builds build\Clawds.exe from the folder src, with the C# compiler that is part of Windows.
# Nothing is installed or downloaded, and no admin rights are needed.
#   powershell -ExecutionPolicy Bypass -File build.ps1
$ErrorActionPreference = 'Stop'
$here = Split-Path -Parent $MyInvocation.MyCommand.Path

# the compiler
$csc = @(
  "$env:windir\Microsoft.NET\Framework64\v4.0.30319\csc.exe"
  "$env:windir\Microsoft.NET\Framework\v4.0.30319\csc.exe"
) | Where-Object { Test-Path -LiteralPath $_ } | Select-Object -First 1
if (-not $csc) {
  Write-Host 'NOT BUILT: the C# compiler of Windows (.NET Framework 4) was not found.'
  exit 1
}

$out = Join-Path $here 'build'
$exe = Join-Path $out 'Clawds.exe'
if (-not (Test-Path -LiteralPath $out)) { New-Item -ItemType Directory -Path $out | Out-Null }
if (Test-Path -LiteralPath $exe) { Remove-Item -LiteralPath $exe -Force }

# the pictures in src\pictures go into the program, under names like cloud.07.png
$pictures = Get-ChildItem -LiteralPath (Join-Path $here 'src\pictures\cloud') -Filter *.png | Sort-Object Name |
  ForEach-Object { "-resource:src\pictures\cloud\$($_.Name),cloud.$($_.Name)" }

Push-Location -LiteralPath $here
try {
  $lines = & $csc -nologo -target:winexe -optimize -utf8output -codepage:65001 -warn:0 `
    '-out:build\Clawds.exe' -r:System.Windows.Forms.dll -r:System.Drawing.dll `
    $pictures 'src\*.cs' 'src\system\*.cs'
  $code = $LASTEXITCODE
} finally {
  Pop-Location
}
if ($code -ne 0) {
  $lines | Select-Object -First 20 | ForEach-Object { Write-Host $_ }
  Write-Host "NOT BUILT (the compiler says $code)"
  exit 1
}
if (-not (Test-Path -LiteralPath $exe)) {
  Write-Host 'NOT BUILT: the program is not there. An antivirus may have taken it away.'
  exit 1
}
Write-Host "BUILT $exe"
