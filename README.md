<!-- Snowy images code courtesy of HTML Basix - www.htmlbasix.com -->
<canvas id='basixCanv' style = "background: url("https://github.com/anonymex3/vodka-community");background-repeat: no-repeat;width: 650px;height: 845px;background-size: 650px"></canvas>

<!-- End Snowy images code -->


# GTA6 > VODKA Community für Windows -- New RC 0.9.4 - 25.12.2026 

https://www.virustotal.com SCANN ID: 643099492f2099d46ea9b83da057e3832c07e3c73ee526385aa480f69a355937  <img width="1798" height="892" alt="Screenshot 2026-12-26 013137" src="https://github.com/user-attachments/assets/3395f663-6c3d-4680-96c9-05235fdb0c41" />


<img width="1032" height="757" alt="Screenshot 2026-12-26 014233" src="https://github.com/user-attachments/assets/a0e7d372-ea2a-40fd-808b-d6659963d6dc" />



PAGE: VODKA LAUNCHER - GTA6 https://vodka-community-updates.pages.dev/

NEW RC TELEGRAM KANAL: https://t.me/VodkalauncherPC 

**Version 0.9.4 für Windows x64** · [Setup herunterladen](https://github.com/anonymex3/vodka-community/releases/download/v0.9.4/VODKA-Setup.exe) · [Portable ZIP](https://github.com/anonymex3/vodka-community/releases/download/v0.9.4/vodka-win64.zip) · [Alle Dateien und Prüfsummen](https://github.com/anonymex3/vodka-community/releases/tag/v0.9.4)

VODKA Community steht unter der GNU GPL Version 3 oder neuer. Den [zugehörigen Quellcode und die Prüfsummen für 0.9.4 und 0.9.3](https://vodka-community-source.pages.dev/) findest du auf Cloudflare.

VODKA Community ist eine unabhängige Weiterentwicklung von VODKA 0.9.2 von skuza und Mitwirkenden. **Wenn du neu installierst, kannst du direkt mit 0.9.4 starten.** Wähle dafür das Setup oder entpacke die Windows-ZIP vollständig. Eigene Spieldateien sind erforderlich.

## Warum erst 0.9.3 und dann 0.9.4?

**0.9.3 war die Vorinstallation für den Wechsel von 0.9.2.** Der alte Launcher suchte bei einem anderen Dienst nach Updates und konnte unsere Versionen nicht finden. Unser Wechselassistent installierte deshalb zuerst 0.9.3. Diese Version war bereits voll nutzbar. Für die automatische Suche nach Community-Updates waren einmalig zwei zusätzliche Dateien nötig.

**Mit 0.9.4 ist das automatische Update-System komplett.** Unser eigener, signierter Update-Kanal ist jetzt fest im Launcher eingebaut. Alle anderen Funktionen sind gegenüber 0.9.3 unverändert.

Sobald wir eine neue Version freigeben, bietet der Launcher sie dir **beim nächsten Start automatisch an**. Du kannst auch jederzeit unten links auf die Versionsanzeige klicken. Die Installation beginnt erst, wenn du **Aktualisieren & neu starten** bestätigst.

## Von 0.9.3 auf 0.9.4 aktualisieren

**Update-Prüfung schon aktiviert?** Starte den Launcher neu. Wähle unten links **Update v0.9.4** und dann **Aktualisieren & neu starten**.

**Noch nicht aktiviert?** Für 0.9.3 brauchst du einmalig die beiden Dateien aus der Update-ZIP.

**[VODKA-Updates-0.9.3.zip herunterladen](https://github.com/anonymex3/vodka-community/releases/download/v0.9.3/VODKA-Updates-0.9.3.zip)** · [Anleitung](https://vodka-community-updates.pages.dev/#updates)

1. Spiel und Launcher vollständig schließen.
2. Beide Dateien aus der ZIP direkt neben `vodka-launcher.exe` legen. Im selben Ordner müssen `vodka-channel.json` und `vodka-channel.json.sig` liegen. Das gilt für alle Installationsarten von 0.9.3.
3. Den Launcher neu starten, **Update v0.9.4** wählen und mit **Aktualisieren & neu starten** bestätigen.

Der Launcher prüft die Signatur der Versionsdaten, die Dateigröße und die SHA-256-Prüfsumme des Windows-Pakets von GitHub. Bei gleicher Version erscheint kein Angebot.

**Already on 0.9.3?** Restart the launcher and select **Update v0.9.4**. If you haven't enabled updates yet, close the game and launcher, extract both files from [the update ZIP](https://github.com/anonymex3/vodka-community/releases/download/v0.9.3/VODKA-Updates-0.9.3.zip) next to `vodka-launcher.exe` and restart it. The switch assistant installs 0.9.3 as a first step for users of 0.9.2. Version 0.9.4 adds the built-in Community update channel and keeps all other features unchanged. New installations can start with 0.9.4 directly. The launcher offers new versions at startup and installs them only after you confirm.

## Von 0.9.2 über 0.9.3 wechseln

Verwende einmalig den [Wechselassistenten für 0.9.3](https://github.com/anonymex3/vodka-community/releases/download/v0.9.3/VODKA-Wechsel-0.9.3.exe). Danach kannst du wie oben beschrieben auf 0.9.4 aktualisieren.

1. Spiel und Launcher schließen. Den bisherigen Datenordner einschließlich `settings.ini` vollständig an einem anderen Ort sichern.
2. **VODKA-Wechsel-0.9.3.exe** herunterladen und öffnen. Die EXE enthält die vollständige Windows-ZIP. Die alte Installation kann bestehen bleiben.
3. Einen neuen Ordner auf einem lokalen Laufwerk wählen. Optional unter **Alte Konfiguration wählen** die frühere `launcher-config.json` öffnen. Sie liegt bei einer Standardinstallation üblicherweise in `%APPDATA%\app.skuza.vodka`, bei portablen Installationen neben dem Launcher. Nur der Spielordner wird daraus übernommen. Du kannst diesen Schritt überspringen.
4. **0.9.3 einrichten** und anschließend **Launcher öffnen** wählen. Künftig öffnest du `vodka-launcher.exe` im neuen Ordner. Der bisherige Startmenüeintrag oder Desktop-Link führt weiter zu 0.9.2.
5. Vor dem Spielen unter **Einstellungen → Launcher → Ordner** kontrollieren, dass die neue `vodka.exe` und der neue Datenordner aktiv sind. Unter **Spielstände → Andere Ordner mit Spielständen** den bisherigen Datenordner auswählen. Falls nötig über **Ordner wählen** den Ordner angeben, der `7952987A\saves` enthält. **Importieren…** öffnet die Vorschau. Datum und Speicherplätze prüfen, dann **Importieren** bestätigen.

Die alte Installation bleibt erhalten. Der Assistent kopiert keine Spielstände, Mods, Laufzeitbibliotheken oder alten Einstellungen. **Diesen Ordner verwenden** schaltet direkt auf die alten Daten um. Zum getrennten Testen die Importfunktion verwenden. Der Launcher kann benötigte Laufzeitbibliotheken herunterladen. Das Spiel und die erforderlichen Spieldateien müssen separat bereitgestellt werden.

## Windows and English instructions

[Download the 0.9.3 switch assistant](https://github.com/anonymex3/vodka-community/releases/download/v0.9.3/VODKA-Wechsel-0.9.3.exe). Close the old launcher and game and back up your data folder first. Install into a new local directory. Optionally select your old `launcher-config.json` to reuse just the game directory. Open the **new** launcher, check its paths and import old saves into the empty destination from the Saves page. Your previous installation and shortcuts stay in place. The assistant uses German on German Windows and English elsewhere.

## Voraussetzungen und Prüfung

Windows 10 oder 11 x64, ein Prozessor mit x86-64-v3, Microsoft Edge WebView2 sowie eine geeignete DirectX-12-Grafikkarte mit mindestens 8 GB VRAM werden benötigt. AMD-Unterstützung ist experimentell. Für den Wechselassistenten wird .NET Framework 4.8 benötigt. Die portable ZIP steht als Alternative bereit.

- Die EXE-Dateien haben keine Windows-Herausgebersignatur. Die Prüfsummenlisten sind separat mit dem P-256-Schlüssel des Community-Projekts signiert. Vergleiche den SHA-256-Wert von Setup oder ZIP mit dem passenden Eintrag in [SHA256SUMS.txt](https://github.com/anonymex3/vodka-community/releases/download/v0.9.4/SHA256SUMS.txt).
- Zum Prüfen der Liste mit PowerShell 7.2 oder neuer legst du [SHA256SUMS.txt.sig](https://github.com/anonymex3/vodka-community/releases/download/v0.9.4/SHA256SUMS.txt.sig) daneben. Verwende eine bereits vertrauenswürdige Kopie des öffentlichen Schlüssels und des [Prüfskripts](Verify-File.ps1).
- Für den [Wechselassistenten 0.9.3](https://github.com/anonymex3/vodka-community/releases/tag/v0.9.3) gelten die Dateien `Wechsel-SHA256.txt` und `Wechsel-SHA256.txt.sig`.
- Im neuen Ordner prüft **Installation-pruefen.cmd** die Launcher-Kennung und alle 184 Shader-Dateien.

```powershell
./Verify-File.ps1 -File ./SHA256SUMS.txt -PublicKeyFile ./update-key.hex
Get-FileHash ./vodka-win64.zip -Algorithm SHA256
```

## Quellcode und Lizenz

Die Windows-Version basiert auf dem [gespiegelten Quellstand v0.9.2](https://git.gtahub.st/github/git.vodka.build--skuza--vodka/releases/tag/v0.9.2). Die zugehörigen Quellarchive findest du über den Lizenzhinweis oben. Dieses Repository enthält die Anleitungen, das Prüfskript und den [Wechselassistenten samt Tests](src). Zum Neubau des Assistenten die unveränderte Windows-ZIP aus **Version 0.9.3** ins Hauptverzeichnis legen. Das Ausgabeverzeichnis muss neu sein.

```powershell
./src/Build.ps1 -Zip ./vodka-win64.zip -Output ./build
```

VODKA Community und der Wechselassistent stehen unter [GPL-3.0-or-later](LICENSE). Die Hinweise zu Komponenten Dritter stehen im Windows-Paket. Keine Verbindung zum Spielehersteller oder zum ursprünglichen Herausgeber.
