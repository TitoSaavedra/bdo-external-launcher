$ErrorActionPreference = 'Stop'

$csc = 'C:\Windows\Microsoft.NET\Framework64\v4.0.30319\csc.exe'
$root = Split-Path -Parent $MyInvocation.MyCommand.Path
$buildDir = Join-Path $root 'build'
$outputExe = Join-Path $buildDir 'BlackDesertLauncher.exe'
$sourceRoot = Join-Path $root 'src'
$sources = Get-ChildItem -Path $sourceRoot -Filter *.cs -File -Recurse | ForEach-Object { $_.FullName }

New-Item -ItemType Directory -Path $buildDir -Force | Out-Null

& $csc /out:$outputExe /win32icon:BdLauncher.ico /r:System.Web.Extensions.dll $sources

Copy-Item -Path (Join-Path $root 'config.json') -Destination (Join-Path $buildDir 'config.json') -Force
Remove-Item -Path (Join-Path $buildDir 'Spectre.Console.dll') -Force -ErrorAction SilentlyContinue