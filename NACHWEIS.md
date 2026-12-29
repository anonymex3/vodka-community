# Woher kommt VODKA Community 0.9.4?

[Windows-Release](https://github.com/anonymex3/vodka-community/releases/tag/v0.9.4) · [Prüfergebnisse und Rückmeldungen zu 0.9.4](https://github.com/anonymex3/vodka-community/issues/5) · [English](#english)

**[XProjekte (@anonymex3)](https://github.com/anonymex3) betreut diese unabhängige Weiterentwicklung.** Grundlage ist VODKA 0.9.2 von skuza und Mitwirkenden. Das Community-Projekt wird eigenständig veröffentlicht. Es gibt keine offizielle Bestätigung durch den ursprünglichen Herausgeber, den Spielehersteller oder GitHub.

## So erkennst du unsere Dateien

1. Prüfe die Adresse. Unser [GitHub-Projekt](https://github.com/anonymex3/vodka-community) heißt `anonymex3/vodka-community`. Die [Downloadseite](https://vodka-community-updates.pages.dev/) verlinkt auf dieses Repository.
2. Vergleiche den SHA-256-Wert deiner Datei mit der Tabelle. Für die portable ZIP geht das in PowerShell mit `Get-FileHash ./vodka-win64.zip -Algorithm SHA256`. Für das Setup verwende `Get-FileHash ./VODKA-Setup.exe -Algorithm SHA256`. Du musst das Programm dafür nicht starten.
3. [Prüfe die Signatur der Liste](README.md#voraussetzungen-und-prüfung) mit einer bereits vertrauenswürdigen Kopie des Projektschlüssels. Bei einer Abweichung öffne die Datei nicht. Melde den Dateinamen und den abweichenden Hash in [Issue #5](https://github.com/anonymex3/vodka-community/issues/5).

| Datei aus 0.9.4 | SHA-256 aus der signierten Liste |
| --- | --- |
| Windows-Setup | `c35ed7de36e2c779e38f6020ae77c2de7967e4e6c4f4f65d75389486bbd95c2a` |
| Portable ZIP | `643099492f2099d46ea9b83da057e3832c07e3c73ee526385aa480f69a355937` |
| Quellarchiv im [Lizenzbereich](https://vodka-community-updates.pages.dev/#lizenz) | `f32b1efb0e5091e250a1c4ef55e58f2e0d26372734a26bea0bbea655defdfa45` |

**Prüfung am 29. Dezember 2026**

Wir haben die öffentlichen Downloads mit der [Prüfsummenliste](https://github.com/anonymex3/vodka-community/releases/download/v0.9.4/SHA256SUMS.txt) abgeglichen und deren [P-256-Signatur](https://github.com/anonymex3/vodka-community/releases/download/v0.9.4/SHA256SUMS.txt.sig) verifiziert. Alle drei Werte stimmen überein. Die signierten Update-Daten bei [GitHub](https://github.com/anonymex3/vodka-community/releases/download/v0.9.4/release.json) und [Cloudflare](https://vodka-community-updates.pages.dev/release.json) waren bei dieser Prüfung identisch und verwiesen auf die portable ZIP mit 27.669.785 Bytes.

Der SHA-256-Wert der 130 Bytes langen Datei [update-key.hex](update-key.hex) lautet `4a1057066fad6e4b77d148be2bb1fb93d12c346b855a6a586ced6f6ebf6401f7`. Wenn du Schlüssel und Liste zum ersten Mal über dieselbe Seite beziehst, fehlt dir ein unabhängiger Vergleich für den Schlüssel. Bewahre eine vertrauenswürdige Kopie für künftige Prüfungen auf.

Mit dem öffentlichen Schlüssel kannst du prüfen, ob die signierte Liste seit dem Signieren verändert wurde. Die EXE-Dateien haben keine Windows-Herausgebersignatur. Eine gültige Prüfsumme allein sagt nichts über Fehler oder Schadsoftware aus.

## Von 0.9.2 zu 0.9.4

| Stand | Kennung |
| --- | --- |
| [Gespiegeltes Release 0.9.2](https://git.gtahub.st/github/git.vodka.build--skuza--vodka/releases/tag/v0.9.2) · 23. Dezember 2026 | [`330ec3044bb28214297d22537148ecd81efd78fd`](https://git.gtahub.st/github/git.vodka.build--skuza--vodka/src/commit/330ec3044bb28214297d22537148ecd81efd78fd) |
| Community 0.9.4 · 25. Dezember 2026 | ZIP-Kommentar im Quellarchiv `87daef604b852d880363aac6e31af478d4fe1e4b` |
| `vodka.exe` und `vodka-launcher.exe` in der portablen ZIP | Beide enthalten die Build-Kennung `87daef604b85-20261225190602` |

Die ersten zwölf Zeichen der Build-Kennung entsprechen dem Anfang der Kennung im Quellarchiv. Das ist eine Zuordnung zum Quellstand. Ein unabhängiger, bytegleicher Nachbau der Programme steht aus.

Beim Vergleich der beiden öffentlichen Quellarchive stimmen **1.434 Dateien** unter demselben Pfad nach Angleichung der Zeilenenden überein. **64 Dateien** mit gleichem Pfad unterscheiden sich. Von den 30 neuen Pfaden entfallen sechs auf verschobene Workflow-Dateien. Die übrigen 24 sind hinzugekommen. Zu den neuen Dateien gehören der Community-Updater und die Werkzeuge zur Signaturprüfung.

<details>
<summary>Quellarchive selbst vergleichen · PowerShell ab 7.2</summary>

Speichere beim verlinkten Release 0.9.2 den Eintrag **Source code (zip)** als `v0.9.2.zip`. Lege das Quellarchiv aus dem Lizenzbereich der Projektseite als `vodka-v0.9.4-source.zip` daneben. Die Prüfung liest die ZIP-Einträge direkt. Sie entfernt den gemeinsamen Ordnernamen der ersten ZIP und vereinheitlicht CRLF zu LF bei Dateien ohne Nullbyte. Groß- und Kleinschreibung der Pfade bleibt erhalten.

```powershell
function Get-SourceHashes([string]$Path, [string]$Prefix) {
    $map = [Collections.Generic.Dictionary[string,string]]::new([StringComparer]::Ordinal)
    $archive = [IO.Compression.ZipFile]::OpenRead((Resolve-Path -LiteralPath $Path).Path)
    try {
        foreach ($entry in $archive.Entries) {
            if (!$entry.Name) { continue }
            if (!$entry.FullName.StartsWith($Prefix, [StringComparison]::Ordinal)) { throw $entry.FullName }
            $name = $entry.FullName.Substring($Prefix.Length)
            $stream = $entry.Open()
            try {
                $buffer = [IO.MemoryStream]::new()
                $stream.CopyTo($buffer)
                $bytes = $buffer.ToArray()
                $buffer.Dispose()
                if ([Array]::IndexOf($bytes, [byte]0) -lt 0) {
                    $latin = [Text.Encoding]::Latin1
                    $bytes = $latin.GetBytes($latin.GetString($bytes).Replace("`r`n","`n"))
                }
                $map.Add($name, [Convert]::ToHexString([Security.Cryptography.SHA256]::HashData($bytes)))
            }
            finally { $stream.Dispose() }
        }
    } finally { $archive.Dispose() }
    return $map
}

$old = Get-SourceHashes ./v0.9.2.zip 'git.vodka.build--skuza--vodka/'
$new = Get-SourceHashes ./vodka-v0.9.4-source.zip ''
$same = @($old.Keys | Where-Object { $new[$_] -eq $old[$_] }).Count
$common = @($old.Keys | Where-Object { $new.ContainsKey($_) }).Count
"Unchanged $same / changed $($common - $same) / new paths $($new.Count - $common) / old paths only $($old.Count - $common)"
```

Erwartete Ausgabe für diese beiden Archive

```text
Unchanged 1434 / changed 64 / new paths 30 / old paths only 6
```

</details>

## English

[XProjekte](https://github.com/anonymex3) maintains this independent community continuation of VODKA 0.9.2 by skuza and contributors. No endorsement by GitHub, the original publisher or the game developer is claimed.

On 29 December 2026, we checked the public 0.9.4 setup, portable ZIP and source archive against the project's signed checksum list. The table above lists their SHA-256 hashes. The GitHub and Cloudflare update metadata matched. To check a download without running it, use `Get-FileHash` in PowerShell and verify the checksum list using a previously trusted project key. The executables do not carry a Windows publisher signature. These checks cannot guarantee software safety.

The two programs in the portable ZIP share build ID `87daef604b85-20261225190602`. Its prefix matches the source archive's commit ID. An independent binary rebuild has yet to be verified. [Ask a question about 0.9.4](https://github.com/anonymex3/vodka-community/issues/5) or [contribute to the project](CONTRIBUTING.md#contributing-to-vodka-community).
