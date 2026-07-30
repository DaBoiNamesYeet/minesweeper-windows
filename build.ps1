$ErrorActionPreference = "Stop"

$projectRoot = Split-Path -Parent $MyInvocation.MyCommand.Path
$buildDir = Join-Path $projectRoot "build"
$compilerCandidates = @(
    "$env:WINDIR\Microsoft.NET\Framework64\v4.0.30319\csc.exe",
    "$env:WINDIR\Microsoft.NET\Framework\v4.0.30319\csc.exe"
)
$compiler = $compilerCandidates | Where-Object { Test-Path $_ } | Select-Object -First 1

if (-not $compiler) {
    throw "The built-in Windows C# compiler could not be found."
}

New-Item -ItemType Directory -Force -Path $buildDir | Out-Null

& $compiler /nologo /target:exe `
    "/out:$buildDir\Minesweeper.Tests.exe" `
    "$projectRoot\GameEngine.cs" `
    "$projectRoot\EngineTests.cs"

if ($LASTEXITCODE -ne 0) {
    throw "The test build failed."
}

& "$buildDir\Minesweeper.Tests.exe"
if ($LASTEXITCODE -ne 0) {
    throw "A game-engine test failed."
}

& $compiler /nologo /target:winexe /optimize+ `
    /reference:System.Drawing.dll `
    /reference:System.Windows.Forms.dll `
    "/win32manifest:$projectRoot\app.manifest" `
    "/out:$buildDir\Minesweeper.exe" `
    "$projectRoot\GameEngine.cs" `
    "$projectRoot\Program.cs"

if ($LASTEXITCODE -ne 0) {
    throw "The game build failed."
}

Write-Host ""
Write-Host "Built successfully: $buildDir\Minesweeper.exe"
