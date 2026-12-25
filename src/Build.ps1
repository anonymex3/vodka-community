# SPDX-License-Identifier: GPL-3.0-or-later
[CmdletBinding()]
param(
    [Parameter(Mandatory)][string]$Zip,
    [Parameter(Mandatory)][string]$Output,
    [switch]$TestsOnly
)
$ErrorActionPreference = 'Stop'
$zipPath = (Resolve-Path -LiteralPath $Zip).Path
if ((Get-FileHash -LiteralPath $zipPath -Algorithm SHA256).Hash -ine '9524ffd042e2cceea1941a8af185bdabb9e38f8a466e91385fc3cfa1a49e291a') {throw 'Expected the original 0.9.3 ZIP.'}
$outDir = $ExecutionContext.SessionState.Path.GetUnresolvedProviderPathFromPSPath($Output)
if(Test-Path -LiteralPath $outDir) {throw 'Please choose a new output directory.'}
[void][IO.Directory]::CreateDirectory($outDir)
$compiler = Join-Path $env:SystemRoot 'Microsoft.NET\Framework64\v4.0.30319\csc.exe'
$common = @('/nologo','/optimize+','/platform:x64','/codepage:65001','/r:System.Runtime.Serialization.dll',
    '/r:System.IO.Compression.dll','/r:System.Core.dll',"/resource:$zipPath,vodka-win64.zip")
$tests = Join-Path $outDir 'Tests.exe'
& $compiler @common '/r:System.Web.Extensions.dll' '/target:exe' '/main:Tests' "/out:$tests" "$PSScriptRoot\Transfer.cs" "$PSScriptRoot\Tests.cs"
if ($LASTEXITCODE) {throw 'Test compilation failed.'}
$fixture=(New-Item -ItemType Directory -Path (Join-Path $outDir 'fixture')).FullName
& $tests $fixture
if ($LASTEXITCODE) {throw 'Test failed.'}
if(!$TestsOnly) {
    $out = Join-Path $outDir 'VODKA-Wechsel-0.9.3.exe'
    & $compiler @common '/r:System.Drawing.dll' '/r:System.Windows.Forms.dll' '/target:winexe' '/main:Wizard' "/out:$out" "/win32icon:$PSScriptRoot\icon.ico" "$PSScriptRoot\Transfer.cs" "$PSScriptRoot\Wizard.cs"
    if ($LASTEXITCODE) {throw 'Build failed.'}
    Get-FileHash -LiteralPath $out
}
