$ErrorActionPreference = 'Stop'

$root = 'D:\' + (-join ([char]0x9ED1, [char]0x8272, [char]0x6253, [char]0x5B57, [char]0x732B))
$exeName = (-join ([char]0x9ED1, [char]0x8272, [char]0x6253, [char]0x5B57, [char]0x732B)) + '.exe'
$setupName = (-join ([char]0x9ED1, [char]0x8272, [char]0x6253, [char]0x5B57, [char]0x732B)) + '_' + (-join ([char]0x5B89, [char]0x88C5, [char]0x5668)) + '.exe'
$zipName = (-join ([char]0x9ED1, [char]0x8272, [char]0x6253, [char]0x5B57, [char]0x732B)) + '_' + (-join ([char]0x7EFF, [char]0x8272, [char]0x7248)) + '.zip'
$manual = (-join ([char]0x4F7F, [char]0x7528, [char]0x8BF4, [char]0x660E)) + '.txt'

$exe = Join-Path $root $exeName
$tmp = Join-Path $env:TEMP 'deskcat_setup'
if (Test-Path $tmp) { Remove-Item -LiteralPath $tmp -Recurse -Force }
New-Item -ItemType Directory -Path $tmp | Out-Null
Copy-Item -LiteralPath $exe -Destination (Join-Path $tmp 'deskcat.exe') -Force
Copy-Item -LiteralPath (Join-Path $root 'setup.cs') -Destination (Join-Path $tmp 'setup.cs') -Force
Copy-Item -LiteralPath (Join-Path $root ($exeName -replace '\.exe$', '.ico')) -Destination (Join-Path $tmp 'app.ico') -Force -ErrorAction SilentlyContinue

$csc = 'C:\Windows\Microsoft.NET\Framework64\v4.0.30319\csc.exe'
$setupOut = Join-Path $tmp 'setup_out.exe'
$args = @('/nologo', '/target:winexe', '/platform:x64', ('/out:"' + $setupOut + '"'), ('/resource:"' + (Join-Path $tmp 'deskcat.exe') + '",deskcat.exe'))
if (Test-Path (Join-Path $tmp 'app.ico')) { $args += ('/win32icon:"' + (Join-Path $tmp 'app.ico') + '"') }
$args += ('"' + (Join-Path $tmp 'setup.cs') + '"')
Write-Host 'Compiling installer...'
& $csc $args
if ($LASTEXITCODE -ne 0) { throw 'installer csc failed' }
Copy-Item -LiteralPath $setupOut -Destination (Join-Path $root $setupName) -Force
Write-Host ('Installer: ' + (Get-Item -LiteralPath (Join-Path $root $setupName)).Length)

# green package
Add-Type -AssemblyName System.IO.Compression.FileSystem
$pkg = Join-Path $env:TEMP 'deskcat_pkg'
if (Test-Path $pkg) { Remove-Item -LiteralPath $pkg -Recurse -Force }
$inner = Join-Path $pkg (-join ([char]0x9ED1, [char]0x8272, [char]0x6253, [char]0x5B57, [char]0x732B))
New-Item -ItemType Directory -Path $inner | Out-Null
Copy-Item -LiteralPath $exe -Destination (Join-Path $inner $exeName) -Force
Copy-Item -LiteralPath (Join-Path $root $manual) -Destination (Join-Path $inner $manual) -Force
$zip = Join-Path $root $zipName
if (Test-Path $zip) { Remove-Item -LiteralPath $zip -Force }
[System.IO.Compression.ZipFile]::CreateFromDirectory($pkg, $zip, [System.IO.Compression.CompressionLevel]::Optimal, $false)
Write-Host ('Zip: ' + (Get-Item -LiteralPath $zip).Length)
