# Potassium Warriors · V2.2

**[V2.2 für Windows herunterladen (64-Bit-ZIP)](https://github.com/MikeY10002/potassium-warriors/releases/download/V2.2/Potassium-Warriors-V2.2-Windows-x64.zip)**

Potassium Warriors ist ein Community-Fork von [Banana Shooter](https://github.com/Squalive/banana-shooter). Wir wollen Funktionen einbauen, die uns gefallen, und dabei den schrägen Charme des Originals bewahren.

**[Unter Windows spielen](#unter-windows-spielen)** · [EXE erstellen](#exe-erstellen) · [English](README.md)

## Unter Windows spielen

V2.2 enthält auch Evade. Wähle im [Launcher 1.2](Tools/PotassiumLauncher/README.md) **Main** und stimme im Spiel für Evade auf Abandoned Mall oder Mega Mall. Für den Beitritt zu einem V2.2-Server brauchen alle die aktualisierte Version.

**Du hast schon die Windows-Version?** Entpacke die ZIP-Datei, öffne Steam und starte **`BananaShooter2.exe`** per Doppelklick. Dafür brauchst du kein Unity.

1. Melde dich bei Steam an und füge das kostenlose [Banana Shooter](https://store.steampowered.com/app/1949740/Banana_Shooter/) deiner Bibliothek hinzu. Lass Steam geöffnet und schließe das Originalspiel.
2. Klicke mit der rechten Maustaste auf die ZIP-Datei und wähle **Alle extrahieren**. Lass die EXE zusammen mit `BananaShooter2_Data`, `MonoBleedingEdge`, `UnityPlayer.dll` und `steam_appid.txt` im selben Ordner.
3. Starte **`BananaShooter2.exe`**. Die Schaltfläche **Spielen** in Steam startet das Original. Für eine gemeinsame Partie sollten alle dieselbe Version des Forks starten, bevor sie eine Einladung annehmen.

**Du findest die EXE nicht?** Wähle unter [Releases](https://github.com/MikeY10002/potassium-warriors/releases) die Datei `Potassium-Warriors-V2.2-Windows-x64.zip`. Über **Code → Download ZIP** und **Source code** erhältst du den Quellcode.

![Banana Shooter im Spiel](docs/images/hero.jpg)

## EXE erstellen

Installiere [Git](https://git-scm.com/), [Git LFS](https://git-lfs.com/), Unity Hub und **Unity 2021.3.45f2** mit Windows-Build-Unterstützung. Öffne PowerShell und klone den Fork.

```powershell
git lfs install
git clone https://github.com/MikeY10002/potassium-warriors.git
cd potassium-warriors
git lfs pull
```

1. Füge in Unity Hub den Projektordner mit `Assets`, `Packages` und `ProjectSettings` hinzu. Öffne ihn mit **2021.3.45f2** und warte, bis der Import abgeschlossen ist.
2. Wähle im Unity-Editor **Build → Local Windows (Mono)**.
3. Starte bei geöffnetem Steam **`Builds/Windows/BananaShooter2.exe`**. Kopiere den gesamten Ordner `Builds/Windows`, wenn du das Spiel verschieben möchtest.

Zum Testen im Editor öffnest du `Assets/Scenes/LoadScene.unity` und drückst **Play**.

[Projekteinrichtung](docs/project-setup.de.md) · [Pull Requests testen (Englisch)](README.md#test-a-pull-request) · [Mitwirken](CONTRIBUTING.de.md) · [MIT-Lizenz](LICENSE.md)
