$ErrorActionPreference = 'Stop'

$csc = 'C:\Windows\Microsoft.NET\Framework64\v4.0.30319\csc.exe'
$netstandard = 'C:\Windows\Microsoft.NET\Framework64\v4.0.30319\netstandard.dll'
$root = Split-Path -Parent $MyInvocation.MyCommand.Path
$buildDir = Join-Path $root 'build'
$outputExe = Join-Path $buildDir 'BlackDesertLauncher.exe'
$sourceRoot = Join-Path $root 'src'
$libDir = Join-Path $root 'lib'
$sources = Get-ChildItem -Path $sourceRoot -Filter *.cs -File -Recurse | ForEach-Object { $_.FullName }
$libDlls = Get-ChildItem -Path $libDir -Filter *.dll -File

New-Item -ItemType Directory -Path $buildDir -Force | Out-Null

$libRefs = $libDlls | ForEach-Object { "/r:$($_.FullName)" }

$manifest = Join-Path $root 'app.manifest'

& $csc /out:$outputExe /win32icon:BdLauncher.ico /win32manifest:$manifest /r:System.Web.Extensions.dll /r:System.Drawing.dll /r:$netstandard @libRefs $sources

$cert = Get-ChildItem Cert:\CurrentUser\My -CodeSigningCert -ErrorAction SilentlyContinue |
    Where-Object { $_.FriendlyName -eq 'BDO Launcher Dev Cert' } | Select-Object -First 1
if ($cert) {
    Set-AuthenticodeSignature -FilePath $outputExe -Certificate $cert -TimestampServer 'http://timestamp.digicert.com' -HashAlgorithm SHA256 | Out-Null
} else {
    Write-Warning 'Code signing certificate "BDO Launcher Dev Cert" not found in Cert:\CurrentUser\My - build left unsigned.'
}

Copy-Item -Path (Join-Path $root 'config.json') -Destination (Join-Path $buildDir 'config.json') -Force
$libDlls | Copy-Item -Destination $buildDir -Force