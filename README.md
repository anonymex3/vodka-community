# VODKA Community für Windows

**Von 0.9.2 auf 0.9.3 wechseln** · [Wechselassistent herunterladen](https://github.com/anonymex3/vodka-community/releases/download/v0.9.3/VODKA-Wechsel-0.9.3.exe) · [Alle Dateien und Prüfsummen](https://github.com/anonymex3/vodka-community/releases/tag/v0.9.3)

[Quellcode der Windows-Version 0.9.3 (ZIP, 23,55 MiB)](https://vodka-community-source.pages.dev/v0.9.3/vodka-v0.9.3-source.zip) · [Prüfsummen und Signatur auf Cloudflare](https://vodka-community-source.pages.dev/) · [Quellcode des Wechselassistenten](https://github.com/anonymex3/vodka-community/tree/v0.9.3/src)

VODKA Community ist eine eigenständige Weiterentwicklung von VODKA 0.9.2 von skuza und Mitwirkenden. Der ursprüngliche Launcher prüft einen anderen Update-Dienst. Für den ersten Wechsel brauchst du einmalig den Download von dieser Seite.

## Schon auf 0.9.3? Automatische Update-Prüfung aktivieren

**[VODKA-Updates-0.9.3.zip herunterladen](https://github.com/anonymex3/vodka-community/releases/download/v0.9.3/VODKA-Updates-0.9.3.zip)** · [Anleitung](https://vodka-community-updates.pages.dev/#updates)

1. Spiel und Launcher vollständig schließen.
2. Beide Dateien aus der ZIP direkt neben `vodka-launcher.exe` legen. Im selben Ordner müssen `vodka-channel.json` und `vodka-channel.json.sig` liegen. Das gilt für alle Installationsarten von 0.9.3.
3. Den Launcher neu starten. Über die Versionsanzeige kannst du die Prüfung sofort wiederholen.

Der Launcher prüft ab jetzt bei jedem Start die signierten Versionsdaten. Sobald eine neuere Version verfügbar ist, kannst du sie bestätigen und direkt von GitHub installieren. Bei gleicher Version erscheint kein Angebot.

**Already on 0.9.3?** Close the game and launcher, extract both files from [the update ZIP](https://github.com/anonymex3/vodka-community/releases/download/v0.9.3/VODKA-Updates-0.9.3.zip) next to `vodka-launcher.exe` and restart it. Checks then run automatically at startup. Installation requires your confirmation.

## Von 0.9.2 auf 0.9.3 wechseln

1. Spiel und Launcher schließen. Den bisherigen Datenordner einschließlich `settings.ini` vollständig an einem anderen Ort sichern.
2. **VODKA-Wechsel-0.9.3.exe** herunterladen und öffnen. Die EXE enthält die vollständige Windows-ZIP. Ein weiterer Programm-Download oder eine Deinstallation der alten Version ist überflüssig.
3. Einen neuen Ordner auf einem lokalen Laufwerk wählen. Optional unter **Alte Konfiguration wählen** die frühere `launcher-config.json` öffnen. Sie liegt bei einer Standardinstallation üblicherweise in `%APPDATA%\app.skuza.vodka`, bei portablen Installationen neben dem Launcher. Nur der Spielordner wird daraus übernommen. Du kannst diesen Schritt überspringen.
4. **0.9.3 einrichten** und anschließend **Launcher öffnen** wählen. Künftig öffnest du `vodka-launcher.exe` im neuen Ordner. Der bisherige Startmenüeintrag oder Desktop-Link führt weiter zu 0.9.2.
5. Vor dem Spielen unter **Einstellungen → Launcher → Ordner** kontrollieren, dass die neue `vodka.exe` und der neue Datenordner aktiv sind. Unter **Spielstände → Andere Ordner mit Spielständen** den bisherigen Datenordner auswählen. Falls nötig über **Ordner wählen** den Ordner angeben, der `7952987A\saves` enthält. **Importieren…** öffnet die Vorschau. Datum und Speicherplätze prüfen, dann **Importieren** bestätigen.

Die alte Installation bleibt erhalten. Der Assistent kopiert keine Spielstände, Mods, Laufzeitbibliotheken oder alten Einstellungen. **Diesen Ordner verwenden** schaltet direkt auf die alten Daten um. Zum getrennten Testen die Importfunktion verwenden. Der Launcher kann benötigte Laufzeitbibliotheken herunterladen. Das Spiel und die erforderlichen Spieldateien müssen separat bereitgestellt werden.

## Windows and English instructions

[Download the 0.9.3 switch assistant](https://github.com/anonymex3/vodka-community/releases/download/v0.9.3/VODKA-Wechsel-0.9.3.exe). Close the old launcher and game and back up your data folder first. Install into a new local directory. Optionally select your old `launcher-config.json` to reuse just the game directory. Open the **new** launcher, check its paths and import old saves into the empty destination from the Saves page. Your previous installation and shortcuts stay in place. The assistant uses German on German Windows and English elsewhere.

## Voraussetzungen und Prüfung

Windows 10 oder 11 x64, ein Prozessor mit x86-64-v3, Microsoft Edge WebView2 sowie eine geeignete DirectX-12-Grafikkarte mit mindestens 8 GB VRAM werden benötigt. AMD-Unterstützung ist experimentell. Für den Wechselassistenten wird .NET Framework 4.8 benötigt. Die portable ZIP steht als Alternative bereit.

- Die EXE-Dateien haben keine Windows-Herausgebersignatur. Die Prüfsummenlisten wurden separat mit dem P-256-Schlüssel des Community-Projekts signiert. Vergleiche den SHA-256-Wert des Assistenten aus `Get-FileHash .\VODKA-Wechsel-0.9.3.exe` mit `Wechsel-SHA256.txt`.
- Mit PowerShell 7.2 oder neuer kannst du die Signatur der Liste prüfen. Verwende dafür eine bereits vertrauenswürdige Kopie des öffentlichen Schlüssels und des Prüfskripts. Die Datei `Wechsel-SHA256.txt.sig` muss neben der Liste liegen.
- Im neuen Ordner prüft **Installation-pruefen.cmd** die Launcher-Kennung und alle 184 Shader-Dateien.

```powershell
./Verify-File.ps1 -File ./Wechsel-SHA256.txt -PublicKeyFile ./update-key.hex
```

## Quellcode und Lizenz

Die Windows-Version basiert auf dem [gespiegelten Quellstand v0.9.2](https://git.gtahub.st/github/git.vodka.build--skuza--vodka/releases/tag/v0.9.2). Der Stand für 0.9.3 ist `29a62f5150ada867f2140c5613300e66e435c163`. Der Quellcode des Wechselassistenten sowie Tests stehen in [src](src). Für den Neubau aus diesem Repository die unveränderte Windows-ZIP aus dem Release danebenlegen. Das Ausgabeverzeichnis muss neu sein.

```powershell
./src/Build.ps1 -Zip ./vodka-win64.zip -Output ./build
```

VODKA Community und der Wechselassistent stehen unter [GPL-3.0-or-later](LICENSE). Die Hinweise zu Komponenten Dritter stehen im Windows-Paket. Keine Verbindung zum Spielehersteller oder zum ursprünglichen Herausgeber.
