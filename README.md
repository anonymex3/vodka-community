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
  <strong>Wir entwickeln den VODKA Launcher weiter.</strong><br>
  In den <a href="https://github.com/anonymex3/vodka-community/issues"><strong>GitHub-Issues</strong></a> könnt ihr mitverfolgen, welche Fehler wir untersuchen, was wir ändern und wie die Tests laufen.<br>
  <sub>Der aktuelle Download bleibt bei Version 0.9.4.</sub>
</p>

<p align="center">
  <a href="https://github.com/anonymex3/vodka-community/releases/download/v0.9.4/VODKA-Setup.exe"><picture><source media="(max-width: 680px)" srcset="./assets/setup-mobil.svg"><img src="./assets/setup.svg" width="48%" alt="Windows-Setup für VODKA Community 0.9.4 herunterladen"></picture></a>&nbsp;
  <a href="https://github.com/anonymex3/vodka-community/releases/download/v0.9.4/vodka-win64.zip"><picture><source media="(max-width: 680px)" srcset="./assets/zip-mobil.svg"><img src="./assets/zip.svg" width="48%" alt="Portable ZIP für VODKA Community 0.9.4 herunterladen"></picture></a>
</p>

<p align="center">
  <a href="https://github.com/anonymex3/vodka-community/releases/tag/v0.9.4">Dateien und Prüfsummen</a> &nbsp;·&nbsp;
  <a href="NACHWEIS.md"><strong>Herkunft und Echtheit prüfen</strong></a> &nbsp;·&nbsp;
  <a href="https://github.com/anonymex3/vodka-community/issues/5">Feedback zu 0.9.4</a> &nbsp;·&nbsp;
  <a href="LICENSE">GPLv3+</a>
</p>

<p align="center">
  <a href="https://vodka-community-updates.pages.dev/">Projektseite</a> &nbsp;·&nbsp;
  <a href="https://discord.gg/tUavJMP3pr"><strong>Discord beitreten</strong></a> &nbsp;·&nbsp;
  <a href="https://t.me/VodkalauncherPC">Telegram</a> &nbsp;·&nbsp;
  <a href="https://github.com/anonymex3/vodka-community/issues">Support</a> &nbsp;·&nbsp;
  <a href="#ausblick-auf-095">Fortschritt 0.9.5</a> &nbsp;·&nbsp;
  <a href="CONTRIBUTING.md">Mitmachen</a> &nbsp;·&nbsp;
  <a href="#windows-and-english-instructions">English</a>
</p>

**[XProjekte (@anonymex3)](https://github.com/anonymex3)** führt VODKA 0.9.2 von skuza und Mitwirkenden als unabhängiges Community-Projekt weiter. Der Launcher verwaltet deine Einstellungen, Mods und Spielstände. Du brauchst eigene Spieldateien.

> [!IMPORTANT]
> **Noch auf 0.9.2?** Der ursprüngliche Launcher kennt unseren Update-Kanal nicht. Damit dir das nächste Community-Update automatisch angeboten wird, installiere einmalig **0.9.4**. Die Übergangsversion 0.9.3 kannst du überspringen.
>
> **Schon auf 0.9.4?** Du bist bereit. Wir testen gerade **0.9.5** und möchten euch das Update demnächst anbieten. [Was wir für 0.9.5 testen](#ausblick-auf-095)

## Schnellstart

**Installiere direkt 0.9.4.** Das [Windows-Setup](https://github.com/anonymex3/vodka-community/releases/download/v0.9.4/VODKA-Setup.exe) führt dich durch die Installation. Für die portable Variante lade die [ZIP](https://github.com/anonymex3/vodka-community/releases/download/v0.9.4/vodka-win64.zip) herunter.

**Beim Wechsel von 0.9.2** schließt du zuerst Spiel und Launcher. Sichere deinen Datenordner mit Spielständen und Einstellungen. Wähle für 0.9.4 einen neuen Ordner außerhalb des Spielverzeichnisses. Prüfe danach die Pfade und [übernimm deine Spielstände](#spielst%C3%A4nde-%C3%BCbernehmen), bevor du das Spiel startest.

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

<a name="updates-im-launcher"></a>

## Was sich von 0.9.2 auf 0.9.4 geändert hat

| Funktion | So nutzt du sie in 0.9.4 |
| --- | --- |
| Community-Updates | Der signierte Update-Kanal ist eingebaut. Beim Start sucht der Launcher automatisch nach neuen Versionen. Ein Klick auf die Versionsnummer unten links startet die Suche von Hand. |
| Spielstände | Der Launcher sucht auch in früheren Datenordnern. Du wählst aus, welche Spielstände du importierst. Die Community-Version speichert ihre Launcher-Einstellungen separat. |
| Mods testen | Wähle über den Pfeil neben **Spielen** einen Start ohne native Mods. Dein gespeichertes Profil und VISE bleiben unverändert. |
| Installation prüfen | `Installation-pruefen.cmd` prüft offline, ob Launcher und Kern zusammenpassen, und meldet fehlende oder veränderte Dateien unter den 184 mitgelieferten Shader-Dateien. |

**Wie kommt das nächste Update zu dir?** Der Launcher prüft die Signatur der Versionsdaten. Sobald wir 0.9.5 freigeben, bietet dir 0.9.4 das Update beim nächsten Start mit Internetverbindung an. Erst wenn du **Aktualisieren & neu starten** wählst, lädt der Launcher das Paket von GitHub. Vor der Installation prüft er Dateigröße und SHA-256-Prüfsumme.

## Ausblick auf 0.9.5

**0.9.5 ist noch im Test.** Öffentlich verfügbar ist weiterhin **0.9.4**. In den vier Issues siehst du, was bereits funktioniert und welche Tests noch ausstehen. Einen festen Veröffentlichungstermin gibt es noch nicht.

| Zum Teststand auf GitHub | Geplante Änderungen |
| --- | --- |
| [#1 Windows-Booster](https://github.com/anonymex3/vodka-community/issues/1) | Unter **System → Windows-Booster** kannst du für die Dauer des Spiels „Höchstleistung“ wählen. Der Schalter ist anfangs aus und unabhängig von der Grafik. |
| [#2 Dateien und DLLs](https://github.com/anonymex3/vodka-community/issues/2) | Unter **System → Systemzustand → Dateien prüfen** siehst du fehlende und veränderte Dateien. Du kannst die vorgeschlagenen Reparaturen einzeln prüfen. |
| [#3 Grafikprofil PS5 Pro](https://github.com/anonymex3/vodka-community/issues/3) | Wechsle zwischen „Qualität“ und „Ausgewogen“. Das PC-Profil verwendet weiterhin die Series-X-Basis. |
| [#4 Mods, Shader und Design](https://github.com/anonymex3/vodka-community/issues/4) | Finde langsame Mods im Startprotokoll, teste „VRAM sparen“ und lerne das neue Neon-Design kennen. |

**Du möchtest mithelfen?** Ergänze deine Beobachtungen direkt im passenden Issue. Für Änderungen an den öffentlichen Projektdateien kannst du [einen Fork erstellen](https://github.com/anonymex3/vodka-community/fork). Die [Anleitung zur Mitarbeit](CONTRIBUTING.md) zeigt dir auf Deutsch und Englisch, wie du deine Änderungen als Pull Request einreichst.

### Weitere Änderungen im Test

- **Reparatur.** Nach Bestätigung stellt der Launcher mitgelieferte Shader aus seiner eigenen Kopie und den VODKA-Kern aus der passenden ZIP wieder her. Unterstützte DLLs kann er aus geprüften Paketen nachladen. Spieldateien, Mods und Spielstände bleiben erhalten.
- **Start mit mehreren Mods.** Die Mod-Liste lädt im Hintergrund. Das Protokoll zeigt den Start jeder nativen Mod und markiert Ladezeiten ab einer halben Sekunde. Das hilft dir, einen langsamen Start einzugrenzen.
- **Grafik und Shader.** Die Profile für Series S und Series X gehen besser mit unvollständigen Texturdaten um. Beschädigte Einträge im Shader-Cache können neu aufgebaut werden. Nach längeren Hängern setzt die adaptive Bildsteuerung neu an.
- **Optionales Profil „VRAM sparen“.** Es senkt Texturdetails und Sichtweite, nutzt FSR im Leistungsmodus und schaltet die Zwischenbildberechnung aus. Das Bild kann weicher wirken. Mit **Rückgängig** stellst du die vorherigen Werte wieder her.
- **Neon und Support.** Neue Konfigurationen verwenden Neon als Standard. Bestehende Farben bleiben erhalten. Bei Fragen oder Abstürzen führt der Support-Link direkt zum GitHub-Projekt. Diagnoseberichte bleiben bei dir.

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

**Coming from 0.9.2?** The original launcher cannot discover Community updates. Close the game and launcher, back up your data folder and install 0.9.4 directly in a new folder. You can skip 0.9.3. Check the paths and import your saves into an empty data folder before playing. You can now check the bundled shaders offline and launch once without native mods while keeping your profile.

**Already on 0.9.4?** The built-in channel checks for updates at startup. Once we release 0.9.5, the launcher will offer it the next time you start it online. You can also click the version number in the lower left. Choose **Update & Restart** to confirm the download.

**Follow the work on 0.9.5.** We’re testing an optional [Windows boost tab](https://github.com/anonymex3/vodka-community/issues/1), [file checks and DLL repairs](https://github.com/anonymex3/vodka-community/issues/2), [Quality and Balanced modes for the PS5 Pro PC preset](https://github.com/anonymex3/vodka-community/issues/3) and [mod startup, shader cache fixes and the Neon theme](https://github.com/anonymex3/vodka-community/issues/4). The public download is still 0.9.4. There is no fixed date for 0.9.5.

**Using 0.9.4?** [Check the project's origins and verify your download](NACHWEIS.md#english) or [share feedback on the current release](https://github.com/anonymex3/vodka-community/issues/5).

**Want to contribute?** Comment on an issue or [learn how to fork the public project and open a pull request](CONTRIBUTING.md#contributing-to-vodka-community).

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
