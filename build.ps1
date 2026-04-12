$ErrorActionPreference = 'Stop'

$csc = 'C:\Windows\Microsoft.NET\Framework64\v4.0.30319\csc.exe'

& $csc /out:BlackDesertLauncher.exe /win32icon:BdLauncher.ico /r:System.Web.Extensions.dll BDOLauncher.cs