<p align="center">
  <a href="https://vodka-community-updates.pages.dev/"><picture><source media="(prefers-reduced-motion: reduce)" srcset="./assets/start-ruhig.svg"><source media="(max-width: 680px)" srcset="./assets/start-mobil.svg"><img src="./assets/start.svg" width="100%" alt="VODKA Launcher Project ✦ A New Start"></picture></a>
</p>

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
  <a href="LICENSE">GPLv3+</a>
</p>

<p align="center">
  <a href="https://vodka-community-updates.pages.dev/">Projektseite</a> &nbsp;·&nbsp;
  <a href="https://discord.gg/tUavJMP3pr"><strong>Discord beitreten</strong></a> &nbsp;·&nbsp;
  <a href="https://t.me/VodkalauncherPC">Telegram</a> &nbsp;·&nbsp;
  <a href="https://github.com/anonymex3/vodka-community/issues">Support</a> &nbsp;·&nbsp;
  <a href="#windows-and-english-instructions">English</a>
</p>

**VODKA Community** ist eine unabhängige Weiterentwicklung von VODKA 0.9.2 von skuza und Mitwirkenden. Du brauchst eigene Spieldateien. Der Launcher verwaltet deine Einstellungen, Mods und Spielstände und bietet dir neue Versionen beim Start an.

## Schnellstart

**Installiere direkt 0.9.4.** Das [Windows-Setup](https://github.com/anonymex3/vodka-community/releases/download/v0.9.4/VODKA-Setup.exe) führt dich durch die Installation. Für die portable Variante lade die [ZIP](https://github.com/anonymex3/vodka-community/releases/download/v0.9.4/vodka-win64.zip) herunter.

**Du nutzt schon eine ältere Version?** Schließe Spiel und Launcher und sichere deinen Datenordner mit Spielständen und Einstellungen. Starte den Launcher erneut. Wenn er das Update anbietet, wähle **Aktualisieren & neu starten**. Ansonsten installiere 0.9.4 in einem neuen Ordner.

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

**[Installationsvideo mit Kapiteln ansehen](https://vodka-community-updates.pages.dev/#installationsvideo)** · 2 Minuten · Deutscher Text, ohne Ton

Du brauchst nur eine der beiden Dateien. Das **Windows-Setup** beginnt bei **00:12**, die **portable ZIP** bei **00:36**. Ab **01:07** richtest du den Launcher ein.

https://github.com/user-attachments/assets/de3a28f1-5587-48c3-b3dd-db8e3009f606

1. Starte das Setup oder entpacke die ganze ZIP in einen neuen, beschreibbaren Ordner außerhalb des Spielordners.
2. Öffne `vodka-launcher.exe`. Prüfe unter **Einstellungen → Launcher → Ordner** den Spielordner, den Datenordner und den Pfad zur mitgelieferten `vodka.exe`.
3. Prüfe unter **System** die Laufzeitbibliotheken. Der Launcher kann fehlende Bibliotheken herunterladen. Wähle dein Grafikprofil und starte das Spiel.

<p align="center">
  <img src="https://github.com/user-attachments/assets/a0e7d372-ea2a-40fd-808b-d6659963d6dc" width="600" alt="VODKA Community 0.9.4 mit Grafikprofilen und geöffneter Update-Prüfung unten links">
  <br>
  <sub>Ein Klick auf die Versionsnummer unten links öffnet die manuelle Update-Prüfung.</sub>
</p>

## Spielstände übernehmen

Öffne im neuen Launcher **Spielstände → Andere Ordner mit Spielständen**. Wähle den bisherigen Datenordner und dann **Importieren…**. Prüfe die Speicherplätze in der Vorschau und bestätige den Import in einen leeren Datenordner. Behalte deine Sicherung, bis du die Spielstände getestet hast.

## Updates im Launcher

Seit **0.9.4** ist der signierte Update-Kanal fest eingebaut. Beim Start sucht der Launcher automatisch nach neuen Versionen. Der Launcher prüft die Signatur der Versionsdaten. Erst nach deiner Bestätigung lädt er das Paket von GitHub und prüft die Dateigröße und die SHA-256-Prüfsumme.

**Warum gab es 0.9.3?** Diese Zwischenversion ermöglichte den Umstieg, weil der ursprüngliche Launcher keine Community-Updates erkennen konnte.

## Voraussetzungen und Prüfung

| Komponente | Voraussetzung |
| --- | --- |
| Betriebssystem | Windows 10 oder 11, 64 Bit |
| Prozessor | x86-64-v3 |
| Grafikkarte | DirectX 12 und mindestens 8 GB VRAM. Die AMD-Unterstützung ist experimentell. |
| Oberfläche | Microsoft Edge WebView2 |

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

Für das Setup verwende stattdessen `Get-FileHash ./VODKA-Setup.exe -Algorithm SHA256`.

</details>

## Windows and English instructions

**New installation.** Use the [Windows setup](https://github.com/anonymex3/vodka-community/releases/download/v0.9.4/VODKA-Setup.exe) or extract the [portable ZIP](https://github.com/anonymex3/vodka-community/releases/download/v0.9.4/vodka-win64.zip) into a new folder. Start `vodka-launcher.exe` and check the game and data directories. You need your own game files.

**Upgrading?** Close the game and launcher and back up your data folder. If the launcher offers the update, choose **Update & Restart**. Otherwise, install 0.9.4 in a new folder. Check the paths and import your saves into an empty data folder before playing.

**Future updates.** The launcher checks for updates at startup. Select the version number in the lower left to check manually. Downloads start only after you confirm.

**Community & support.** [Join our Discord](https://discord.gg/tUavJMP3pr) for English and German chat, help with mods and a bug report template.

## Quellcode und Lizenz

VODKA Community steht unter [GPL-3.0-or-later](LICENSE). Den [Quellcode und die Prüfsummen für 0.9.4](https://vodka-community-updates.pages.dev/#lizenz) findest du auf der Projektseite. Grundlage ist der [gespiegelte Quellstand v0.9.2](https://git.gtahub.st/github/git.vodka.build--skuza--vodka/releases/tag/v0.9.2) von skuza und Mitwirkenden.

Die Hinweise zu Komponenten Dritter stehen im Windows-Paket. Das Community-Projekt ist unabhängig vom Spielehersteller und vom ursprünglichen Herausgeber.

---

<p align="center">
  <a href="https://github.com/anonymex3"><strong>XProjekte</strong></a> &nbsp;·&nbsp;
  <a href="https://discord.gg/tUavJMP3pr">Discord</a> &nbsp;·&nbsp;
  <a href="https://t.me/VodkalauncherPC">Telegram-Kanal</a> &nbsp;·&nbsp;
  <a href="https://github.com/anonymex3/vodka-community/issues">Fragen und Fehler melden</a> &nbsp;·&nbsp;
  <a href="#schnellstart">Zum Schnellstart ↑</a>
</p>
