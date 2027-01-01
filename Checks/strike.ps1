param([Parameter(Mandatory)][string]$EditorData)
$ErrorActionPreference = "Stop"
$old = $env:MONO_PATH
$exe = Join-Path ([IO.Path]::GetTempPath()) ("strike-"+[guid]::NewGuid()+".exe")
$u = (Resolve-Path $EditorData).Path
Push-Location "$PSScriptRoot/.."
try {
    $ref = "$u/MonoBleedingEdge/lib/mono/4.5"
    $env:MONO_PATH = "$u/Managed/UnityEngine"
    $compiler = Get-ChildItem "$u/DotNetSdk/sdk/*/Roslyn/bincore/csc.dll" | Select-Object -First 1
    if (!$compiler) { throw "Unity bundled Roslyn compiler required" }
    & "$u/DotNetSdk/dotnet.exe" $compiler.FullName -nostdlib "-r:$ref/mscorlib.dll" "-r:$ref/Facades/netstandard.dll" "-r:$ref/System.dll" -nologo "-out:$exe" "-r:$env:MONO_PATH/UnityEngine.CoreModule.dll" Runtime/ArmMotion.cs Runtime/WeaponLoad.cs Runtime/Balance.cs Runtime/StrikePlan.cs Checks/StrikePlan.cs.txt
    if ($LASTEXITCODE) { throw "Compilation failed" }
    & "$u/MonoBleedingEdge/bin/mono.exe" $exe
    if ($LASTEXITCODE) { throw "Strike check failed" }
} finally {
    Pop-Location
    $env:MONO_PATH = $old
    if (Test-Path -LiteralPath $exe) { Remove-Item -LiteralPath $exe }
}
