# Potassium Warriors · Merge 1 playtest

**[Download PotassiumLauncher 1.2.0](https://github.com/MikeY10002/potassium-warriors/releases/download/launcher-v1.2.0/PotassiumLauncher.exe)** or click **Update Launcher** in 1.1.0. Choose **Merge 1** under **Version**, then download and play. Your Main and Evade installs stay in their own folders.

This branch combines V2.1 with Evade and the Abandoned Mega-Mall. For multiplayer, everyone in the party should select **Merge 1**. Merge 1 hosts use protocol 3. Main and the original Evade channel still use protocol 2. Six chaser slots use original sound effects in this build.

## Stable game

**[Download V2.1 for Windows (64-bit ZIP)](https://github.com/MikeY10002/potassium-warriors/releases/download/V2.1/Potassium-Warriors-V2.1-Windows-x64.zip)**

Potassium Warriors is a personal fork of [Banana Shooter](https://github.com/Squalive/banana-shooter). Our goal is to add features we like while preserving the quirkiness of the original game.

**[Play on Windows](#play-on-windows)** · [Build the EXE](#build-the-exe) · [Test a pull request](#test-a-pull-request) · [Deutsch](README.de.md)

## Play on Windows

**Already have the Windows build?** Extract the ZIP, open Steam, then double-click **`BananaShooter2.exe`** in the extracted folder. You can play a built copy without installing Unity.

1. Sign in to Steam and add the free [Banana Shooter](https://store.steampowered.com/app/1949740/Banana_Shooter/) to your library. Leave Steam running and close the original game.
2. Right-click the Windows build ZIP and select **Extract All**. Keep the EXE together with `BananaShooter2_Data`, `MonoBleedingEdge`, `UnityPlayer.dll` and `steam_appid.txt`.
3. Launch **`BananaShooter2.exe`**. The Steam **Play** button launches the original game. To play with friends, everyone should launch the same fork build before accepting an invite.

**Can't find the EXE?** Choose `Potassium-Warriors-V2.1-Windows-x64.zip` under [Releases](https://github.com/MikeY10002/potassium-warriors/releases). GitHub's **Code → Download ZIP** and **Source code** archives contain project files.

**Music** — The bundled soundtrack files are silent. Put your own audio in `Music` beside the EXE, then restart the game. Start with `Music/BananaMenu.mp3` for the default menu. See the [full list of filenames](docs/soundtrack.txt) for both music boxes, the round ending and the radio.

![Banana Shooter gameplay](docs/images/hero.jpg)

## What's in the fork?

- **Juggernaut** gives you 25 extra current and maximum HP per kill until you die.
- **Knife Flight** lets you chain knife swings in midair. No guns, just knives.
- **Killcam** lets you switch between first and third person with **F7**. Press **F8** to save a silent clip in `Videos/BananaShooter2`.

## Build the EXE

Install [Git](https://git-scm.com/), [Git LFS](https://git-lfs.com/), Unity Hub and **Unity 2021.3.45f2** with Windows build support. Clone the fork once in PowerShell.

```powershell
git lfs install
git clone https://github.com/MikeY10002/potassium-warriors.git
cd potassium-warriors
git lfs pull
```

1. In Unity Hub, add the project folder containing `Assets`, `Packages` and `ProjectSettings`. Open it with **2021.3.45f2** and let the import finish.
2. In the Unity Editor menu, select **Build → Local Windows (Mono)**.
3. Open **`Builds/Windows/BananaShooter2.exe`** with Steam running. To move the build, copy the entire `Builds/Windows` folder.

For a quick test in Unity, open `Assets/Scenes/LoadScene.unity` and press **Play**. Starting on a map skips initialization. See [project setup](docs/project-setup.md) for more details.

## Test a pull request

Review **Files changed** and **Checks** on GitHub before running code. Unity can execute editor scripts during import. Only open code you trust. A separate folder keeps your current checkout intact but does not isolate code from your computer.

From your existing clone, replace `1` with the PR number. These commands check out the proposed commit into a separate folder without merging it.

```powershell
$pr = 1
git fetch origin "pull/$pr/head"
$commit = git rev-parse --short FETCH_HEAD
git worktree add --detach "../potassium-pr-$pr-$commit" FETCH_HEAD
cd "../potassium-pr-$pr-$commit"
git lfs pull
git rev-parse --short HEAD
```

Compare the printed commit with the latest commit on the PR. Open **that new folder** in Unity Hub, start from `LoadScene` and try the changed feature. For multiplayer, build both clients from that same commit. For a documentation change, use GitHub's rendered preview instead.

If the author pushes new commits, repeat the steps from your original clone. Each revision gets its own folder. When you're done, close Unity and run `git worktree list` from your original clone. You can remove a clean test checkout with `git worktree remove <test-folder>` after saving any work you want to keep.

See [GitHub's local PR guide](https://docs.github.com/en/pull-requests/how-tos/review-pull-requests/checking-out-pull-requests-locally) for more details.

## Contribute

Read the [contributor guide](CONTRIBUTING.md). Push your changes to a topic branch and open a [pull request](https://github.com/MikeY10002/potassium-warriors/pulls) against `main` for MikeY10002 to review and merge.

[MIT license](LICENSE.md) · [Original Banana Shooter project](https://github.com/Squalive/banana-shooter)
