# Build script for the desktop cat (no Chinese literals; names built from code points)
$ErrorActionPreference = 'Stop'

$root = $PSScriptRoot
$src  = Join-Path $root 'Program.cs'
if (-not (Test-Path $src)) { throw 'Program.cs not found' }

# Chinese output exe name from code points: black color type word cat
$exeName = -join ([char]0x9ED1, [char]0x8272, [char]0x6253, [char]0x5B57, [char]0x732B) + '.exe'

$build = Join-Path $env:TEMP 'deskcat_build'
if (Test-Path $build) { Remove-Item -LiteralPath $build -Recurse -Force }
New-Item -ItemType Directory -Path $build | Out-Null
Copy-Item -LiteralPath $src -Destination (Join-Path $build 'Program.cs') -Force

$gac = 'C:\Windows\Microsoft.NET\assembly'
function Find-Dll($folder, $name) {
  $hit = Get-ChildItem -Path (Join-Path $gac $folder) -Recurse -Filter ($name + '.dll') -ErrorAction SilentlyContinue |
    Where-Object { $_.FullName -match 'v4.0_' } | Select-Object -First 1
  if (-not $hit) { throw "assembly missing: $name" }
  return $hit.FullName
}

# WinForms / Drawing / WebExtensions come from csc.rsp automatically; only add
# the WPF stack and VisualBasic, which csc.rsp does not include.
$refs = @(
  (Find-Dll 'GAC_64'     'PresentationCore'),
  (Find-Dll 'GAC_MSIL'   'PresentationFramework'),
  (Find-Dll 'GAC_MSIL'   'WindowsBase'),
  (Find-Dll 'GAC_MSIL'   'System.Xaml'),
  (Find-Dll 'GAC_MSIL'   'UIAutomationClient'),
  (Find-Dll 'GAC_MSIL'   'UIAutomationTypes'),
  (Find-Dll 'GAC_MSIL'   'Microsoft.VisualBasic')
)

$csc    = 'C:\Windows\Microsoft.NET\Framework64\v4.0.30319\csc.exe'
$outExe = Join-Path $build $exeName
$argList = @('/nologo', '/target:winexe', '/platform:x64', ('/out:"' + $outExe + '"'))
foreach ($r in $refs) { $argList += ('/reference:"' + $r + '"') }
# Embed the app icon (same code-point-built Chinese name) when present
$icoPath = Join-Path $root ($exeName -replace '\.exe$', '.ico')
if (Test-Path $icoPath) { $argList += ('/win32icon:"' + $icoPath + '"') }
$assetsDir = Join-Path $root 'assets'
if (Test-Path $assetsDir) {
  Get-ChildItem -LiteralPath $assetsDir -Filter 'maidv3*.png' -File | ForEach-Object {
    $argList += ('/resource:"' + $_.FullName + '",' + $_.Name)
  }
}
$argList += ('"' + (Join-Path $build 'Program.cs') + '"')

Write-Host 'Compiling...'
& $csc $argList
if ($LASTEXITCODE -ne 0) { throw 'csc failed' }

$dest = Join-Path $root $exeName
Copy-Item -LiteralPath $outExe -Destination $dest -Force
Write-Host ('Built: ' + $dest)
Write-Host ('Size: ' + (Get-Item -LiteralPath $dest).Length)
