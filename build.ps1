$ErrorActionPreference='Stop'
Push-Location $PSScriptRoot
try {
$compiler="$env:windir/Microsoft.NET/Framework64/v4.0.30319/csc.exe"
$assets=Get-ChildItem globals.bin,Assets.dat,Sound/*.wav | ForEach-Object {"/resource:$($_.FullName),assets.$($_.Name)"}
& $compiler /nologo /optimize+ /target:winexe /out:SquirrelKombat.exe $assets Bundle.cs Window.cs Game.cs Memory.cs Audio.cs Dialogs.cs Host.cs Core.cs Dispatch.cs
if($LASTEXITCODE){throw "Game compilation failed"}
& $compiler /nologo /out:Test.exe Test.cs Core.cs Dispatch.cs
if($LASTEXITCODE){throw "Test compilation failed"}
./Test.exe
if($LASTEXITCODE){throw "Test failed"}

& $compiler /nologo /out:Parity.exe Parity.cs Memory.cs Game.cs
if($LASTEXITCODE){throw "Parity build failed"}
./Parity.exe
if($LASTEXITCODE){throw "Parity failed"}

& $compiler /nologo /optimize+ /out:Paths.exe Paths.cs Game.cs Memory.cs Audio.cs Dialogs.cs Host.cs Core.cs Dispatch.cs
if($LASTEXITCODE){throw "Mode test compilation failed"}
./Paths.exe
if($LASTEXITCODE){throw "Mode test failed"}
} finally {Pop-Location}


