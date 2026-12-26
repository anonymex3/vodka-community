<p align="center">
  <a href="https://vodka-community-updates.pages.dev/"><picture><source media="(max-width: 680px)" srcset="./assets/vodka-mobil.svg"><img src="./assets/vodka-desktop.svg" width="100%" alt="VODKA Community von XProjekte – zur Projektseite"></picture></a>
</p>

<p align="center">
  <strong>Launcher für GTA 6 unter Windows x64</strong><br>
  <sub>Version 0.9.4 (RC) &nbsp;·&nbsp; 25. Dezember 2026</sub>
</p>

<p align="center">
  <a href="https://github.com/anonymex3/vodka-community/releases/download/v0.9.4/VODKA-Setup.exe"><picture><source media="(max-width: 680px)" srcset="./assets/setup-mobil.svg"><img src="./assets/setup.svg" width="48%" alt="Windows-Setup für VODKA Community 0.9.4 herunterladen"></picture></a>&nbsp;
  <a href="https://github.com/anonymex3/vodka-community/releases/download/v0.9.4/vodka-win64.zip"><picture><source media="(max-width: 680px)" srcset="./assets/zip-mobil.svg"><img src="./assets/zip.svg" width="48%" alt="Portable ZIP für VODKA Community 0.9.4 herunterladen"></picture></a>
</p>

<p align="center">
  <a href="https://github.com/anonymex3/vodka-community/releases/tag/v0.9.4">Dateien und Prüfsummen</a> &nbsp;·&nbsp;
  <a href="https://vodka-community-source.pages.dev/">Quellcode</a> &nbsp;·&nbsp;
  <a href="LICENSE">GPLv3+</a>
</p>

<p align="center">
  <a href="https://vodka-community-updates.pages.dev/">Projektseite</a> &nbsp;·&nbsp;
  <a href="https://t.me/VodkalauncherPC">Telegram</a> &nbsp;·&nbsp;
  <a href="https://github.com/anonymex3/vodka-community/issues">Support</a> &nbsp;·&nbsp;
  <a href="#windows-and-english-instructions">English</a>
</p>

**VODKA Community** ist eine unabhängige Weiterentwicklung von VODKA 0.9.2 von skuza und Mitwirkenden. Du brauchst eigene Spieldateien. Der Launcher verwaltet deine Einstellungen, Mods und Spielstände und bietet dir neue Versionen beim Start an.

## Schnellstart

| Installiert | Dein nächster Schritt |
| --- | --- |
| Neuinstallation | Direkt mit dem [Setup](https://github.com/anonymex3/vodka-community/releases/download/v0.9.4/VODKA-Setup.exe) oder der [portablen ZIP](https://github.com/anonymex3/vodka-community/releases/download/v0.9.4/vodka-win64.zip) für **0.9.4** starten. |
| 0.9.2 | Daten sichern und [mit dem Wechselassistenten umsteigen](#von-092-%C3%BCber-093-wechseln). |
| 0.9.3 | Den Launcher neu starten und [auf 0.9.4 aktualisieren](#von-093-auf-094-aktualisieren). |
| 0.9.4 | Du bist auf dem aktuellen Stand. Die automatische Suche ist schon aktiv. |

### Neu installieren

[**VirusTotal-Bericht zur portablen ZIP 0.9.4**](https://www.virustotal.com/gui/file/643099492f2099d46ea9b83da057e3832c07e3c73ee526385aa480f69a355937) · [SHA-256 für Setup und ZIP](https://github.com/anonymex3/vodka-community/releases/download/v0.9.4/SHA256SUMS.txt)

<details>
<summary>Screenshot und Prüfsumme der ZIP anzeigen</summary>

Der Screenshot zeigt die Prüfung von `vodka-win64.zip` zum Aufnahmezeitpunkt. Für das Setup gilt eine andere Prüfsumme.

```text
643099492f2099d46ea9b83da057e3832c07e3c73ee526385aa480f69a355937
```

<img src="https://github.com/user-attachments/assets/3395f663-6c3d-4680-96c9-05235fdb0c41" width="100%" alt="VirusTotal-Bericht für vodka-win64.zip aus Version 0.9.4">

</details>

1. Starte das Setup oder entpacke die ganze ZIP in einen neuen, beschreibbaren Ordner außerhalb des Spielordners.
2. Öffne `vodka-launcher.exe`. Prüfe unter **Einstellungen → Launcher → Ordner** den Spielordner, den Datenordner und den Pfad zur mitgelieferten `vodka.exe`.
3. Prüfe unter **System** die Laufzeitbibliotheken. Der Launcher kann fehlende Bibliotheken herunterladen. Wähle dein Grafikprofil und starte das Spiel.

<p align="center">
  <img src="https://github.com/user-attachments/assets/a0e7d372-ea2a-40fd-808b-d6659963d6dc" width="600" alt="VODKA Community 0.9.4 mit Grafikprofilen und geöffneter Update-Prüfung unten links">
  <br>
  <sub>Ein Klick auf die Versionsnummer unten links öffnet die manuelle Update-Prüfung.</sub>
</p>

## Warum erst 0.9.3 und dann 0.9.4?

**0.9.3 war die Vorinstallation für den Wechsel von 0.9.2.** Der alte Launcher suchte bei einem anderen Dienst und konnte unsere Updates nicht finden. Unser Wechselassistent richtete deshalb zuerst 0.9.3 ein. Sie war bereits voll nutzbar. Für die automatische Suche nach Community-Updates waren einmalig zwei zusätzliche Dateien nötig.

**0.9.4 hat den signierten Community-Update-Kanal fest eingebaut.** Alle anderen Funktionen sind gegenüber 0.9.3 unverändert. Wer neu einsteigt, kann 0.9.3 überspringen.

Sobald eine neue Version verfügbar ist, bietet der Launcher sie beim nächsten Start automatisch an. Erst wenn du **Aktualisieren & neu starten** bestätigst, lädt er das Paket von GitHub. Er prüft die Signatur der Versionsdaten, die Dateigröße und die SHA-256-Prüfsumme. Bei gleicher Versionsnummer erscheint kein Angebot.

## Von 0.9.3 auf 0.9.4 aktualisieren

**Du siehst unten links „Update v0.9.4“?** Wähle die Anzeige und dann **Aktualisieren & neu starten**.

**Die Update-Prüfung fehlt?** Dann brauchst du einmalig die beiden Kanaldateien aus der [Update-ZIP für 0.9.3](https://github.com/anonymex3/vodka-community/releases/download/v0.9.3/VODKA-Updates-0.9.3.zip).

1. Schließe Spiel und Launcher vollständig.
2. Entpacke `vodka-channel.json` und `vodka-channel.json.sig` direkt neben `vodka-launcher.exe`. Das gilt auch für die portable Version.
3. Starte den Launcher neu. Wähle **Update v0.9.4** und dann **Aktualisieren & neu starten**.

[Anleitung auf der Projektseite](https://vodka-community-updates.pages.dev/#updates)

## Von 0.9.2 über 0.9.3 wechseln

Schließe Spiel und Launcher. **Sichere deinen bisherigen Datenordner einschließlich `settings.ini` vollständig an einem anderen Ort.**

1. Lade den [Wechselassistenten für 0.9.3](https://github.com/anonymex3/vodka-community/releases/download/v0.9.3/VODKA-Wechsel-0.9.3.exe) herunter und öffne ihn. Die EXE enthält die vollständige Windows-ZIP.
2. Wähle einen neuen Ordner auf einem lokalen Laufwerk. Optional kannst du unter **Alte Konfiguration wählen** die frühere `launcher-config.json` öffnen. Sie liegt meist in `%APPDATA%\app.skuza.vodka` oder bei portablen Installationen neben dem Launcher. Der Assistent übernimmt daraus nur den Spielordner.
3. Wähle **0.9.3 einrichten** und dann **Launcher öffnen**. Nutze künftig `vodka-launcher.exe` im neuen Ordner. Der bisherige Startmenüeintrag oder Desktop-Link öffnet weiterhin 0.9.2.
4. Kontrolliere unter **Einstellungen → Launcher → Ordner**, dass die neue `vodka.exe` und der neue Datenordner aktiv sind.
5. Wähle unter **Spielstände → Andere Ordner mit Spielständen** den bisherigen Datenordner. Gib bei Bedarf über **Ordner wählen** den Ordner an, der `7952987A\saves` enthält. Wähle **Importieren…**, prüfe Datum und Speicherplätze in der Vorschau und bestätige mit **Importieren**.
6. Folge der [Anleitung von 0.9.3 auf 0.9.4](#von-093-auf-094-aktualisieren).

Die alte Installation bleibt erhalten. Der Assistent kopiert keine Spielstände, Mods, Laufzeitbibliotheken oder alten Einstellungen. **Diesen Ordner verwenden** schaltet direkt auf die alten Daten um. Wenn du getrennt testen möchtest, nutze den Import in einen leeren Zielordner.

## Voraussetzungen und Prüfung

| Komponente | Voraussetzung |
| --- | --- |
| Betriebssystem | Windows 10 oder 11, 64 Bit |
| Prozessor | x86-64-v3 |
| Grafikkarte | DirectX 12 und mindestens 8 GB VRAM. Die AMD-Unterstützung ist experimentell. |
| Oberfläche | Microsoft Edge WebView2 |
| Wechselassistent | .NET Framework 4.8. Alternativ kannst du die portable ZIP verwenden. |

Die EXE-Dateien haben keine Windows-Herausgebersignatur. Die Prüfsummenlisten sind separat mit dem P-256-Schlüssel des Community-Projekts signiert. Im Programmordner prüft **Installation-pruefen.cmd** die Launcher-Kennung und alle 184 mitgelieferten Shader-Dateien.

<details>
<summary><strong>Setup oder ZIP mit PowerShell prüfen</strong></summary>

Lade [SHA256SUMS.txt](https://github.com/anonymex3/vodka-community/releases/download/v0.9.4/SHA256SUMS.txt) und [SHA256SUMS.txt.sig](https://github.com/anonymex3/vodka-community/releases/download/v0.9.4/SHA256SUMS.txt.sig) in denselben Ordner. Verwende eine bereits vertrauenswürdige Kopie des [Prüfskripts](Verify-File.ps1) und des [öffentlichen Schlüssels](update-key.hex). Prüfe zuerst die Liste mit PowerShell 7.2 oder neuer.

```powershell
./Verify-File.ps1 -File ./SHA256SUMS.txt -PublicKeyFile ./update-key.hex
```

Berechne anschließend den Wert für deine Datei und vergleiche ihn mit dem passenden Eintrag in der geprüften Liste.

```powershell
Get-FileHash ./vodka-win64.zip -Algorithm SHA256
```

Für das Setup verwende stattdessen `Get-FileHash ./VODKA-Setup.exe -Algorithm SHA256`. Für den [Wechselassistenten 0.9.3](https://github.com/anonymex3/vodka-community/releases/tag/v0.9.3) gelten die Dateien `Wechsel-SHA256.txt` und `Wechsel-SHA256.txt.sig`.

</details>

## Windows and English instructions

**New installation.** Use the [Windows setup](https://github.com/anonymex3/vodka-community/releases/download/v0.9.4/VODKA-Setup.exe) or extract the [portable ZIP](https://github.com/anonymex3/vodka-community/releases/download/v0.9.4/vodka-win64.zip) into a new folder. Start `vodka-launcher.exe` and check the game and data directories. You need your own game files.

**Already on 0.9.3?** Restart the launcher, select **Update v0.9.4**, then **Update & Restart**. If the update check is missing, close the game and launcher, extract both files from the [update ZIP](https://github.com/anonymex3/vodka-community/releases/download/v0.9.3/VODKA-Updates-0.9.3.zip) next to `vodka-launcher.exe` and restart it. Version 0.9.4 includes the signed Community update channel. All other features are unchanged. Future releases are offered at startup and installed after you confirm.

**Upgrading from 0.9.2?** Close the game and launcher and back up your data folder. The [switch assistant](https://github.com/anonymex3/vodka-community/releases/download/v0.9.3/VODKA-Wechsel-0.9.3.exe) installs 0.9.3 first. It uses German on German Windows and English elsewhere. Choose a new local directory. Optionally select your old `launcher-config.json` to reuse just the game directory. Open the **new** launcher, check its paths and import old saves into the empty destination from the Saves page. Your previous installation and shortcuts stay in place. Then follow the 0.9.3 instructions above.

## Quellcode und Lizenz

VODKA Community und der Wechselassistent stehen unter [GPL-3.0-or-later](LICENSE). Die [zugehörigen Quellarchive und Prüfsummen](https://vodka-community-source.pages.dev/) liegen auf Cloudflare. Grundlage ist der [gespiegelte Quellstand v0.9.2](https://git.gtahub.st/github/git.vodka.build--skuza--vodka/releases/tag/v0.9.2) von skuza und Mitwirkenden.

Dieses Repository enthält die Anleitungen, das Prüfskript und den [Wechselassistenten samt Tests](src). Für den Neubau des Assistenten legst du die unveränderte Windows-ZIP aus **Version 0.9.3** ins Hauptverzeichnis. Wähle ein neues Ausgabeverzeichnis.

```powershell
./src/Build.ps1 -Zip ./vodka-win64.zip -Output ./build
```

Die Hinweise zu Komponenten Dritter stehen im Windows-Paket. Das Community-Projekt ist unabhängig vom Spielehersteller und vom ursprünglichen Herausgeber.

---

<p align="center">
  <a href="https://github.com/anonymex3"><strong>XProjekte</strong></a> &nbsp;·&nbsp;
  <a href="https://t.me/VodkalauncherPC">Telegram-Kanal</a> &nbsp;·&nbsp;
  <a href="https://github.com/anonymex3/vodka-community/issues">Fragen und Fehler melden</a> &nbsp;·&nbsp;
  <a href="#schnellstart">Zum Schnellstart ↑</a>
</p>
