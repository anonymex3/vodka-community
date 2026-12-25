#requires -Version 7.2
<#
.SYNOPSIS
Prüft die angrenzende .sig-Datei mit dem bekannten öffentlichen P-256-Schlüssel.
.DESCRIPTION
Den öffentlichen Schlüssel aus einer bereits vertrauenswürdigen Quelle verwenden.
Die Prüfung arbeitet offline und benötigt keinen privaten Schlüssel.
.EXAMPLE
./community/tools/Verify-File.ps1 -File ./SHA256SUMS.txt -PublicKeyFile ./public.hex
#>
using namespace System.Security.Cryptography

[CmdletBinding()]
param(
    [Parameter(Mandatory)][string]$File,
    [Parameter(Mandatory)][string]$PublicKeyFile
)

$ErrorActionPreference = 'Stop'
$resolve = $ExecutionContext.SessionState.Path
$path = $resolve.GetUnresolvedProviderPathFromPSPath($File)
$pinPath = $resolve.GetUnresolvedProviderPathFromPSPath($PublicKeyFile)
$sigPath = "$path.sig"
if ((Get-Item -LiteralPath $pinPath).Length -ne 130 -or (Get-Item -LiteralPath $sigPath).Length -ne 128) {
    throw 'Ungültige Länge der Schlüssel- oder Signaturdatei.'
}
$pin = [Text.Encoding]::ASCII.GetString([IO.File]::ReadAllBytes($pinPath))
$hex = [Text.Encoding]::ASCII.GetString([IO.File]::ReadAllBytes($sigPath))
if ($pin -cnotmatch '\A04[0-9a-f]{128}\z' -or $hex -cnotmatch '\A[0-9a-f]{128}\z') {
    throw 'Ungültiges Schlüssel- oder Signaturformat.'
}

$key = [Convert]::FromHexString($pin)
$point = [ECPoint]::new()
$point.X = [byte[]]$key[1..32]
$point.Y = [byte[]]$key[33..64]
$parameters = [ECParameters]::new()
$parameters.Curve = [ECCurve+NamedCurves]::nistP256
$parameters.Q = $point
$signature = [Convert]::FromHexString($hex)
$inputFile = [IO.File]::OpenRead($path)
try {
    if ($inputFile.Length -gt 64KB) { throw 'Datei überschreitet 64 KiB.' }
    $verifier = [ECDsa]::Create($parameters)
    try {
        $format = [DSASignatureFormat]::IeeeP1363FixedFieldConcatenation
        if (!$verifier.VerifyData($inputFile, $signature, [HashAlgorithmName]::SHA256, $format)) {
            throw 'Signaturprüfung fehlgeschlagen.'
        }
    } finally { $verifier.Dispose() }
    Write-Output "Gültige Signatur für $path"
} finally { $inputFile.Dispose() }
