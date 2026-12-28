# Windows playtests

[Windows playtest runs](https://github.com/MikeY10002/potassium-warriors/actions/workflows/windows-playtest.yml) · [Build environment](https://github.com/MikeY10002/potassium-warriors/settings/environments) · [Open PRs](https://github.com/MikeY10002/potassium-warriors/pulls)

## Get a PR build

1. After this workflow lands on `main`, each successful **Regression tests** run on an open PR to `main` queues **Windows playtest** for the tested PR head. A newer revision needs its own review. If GitHub cannot associate the run with a PR, use the manual option below.
2. Open the run summary. Compare the full SHA shown in the build job with the latest commit under **Commits** on the PR. Review the changes before approving. A superseded or closed PR can leave an older approval request, so reject obsolete requests.
3. MikeY10002 selects **Review deployments → unity-pr-builds → Approve and deploy**. This authorizes a test build only. No Steam deployment or merge occurs.
4. Once the Windows job succeeds, sign in to GitHub and download **Potassium-Warriors-Windows-PR-…** under **Artifacts** on the run summary. The ZIP expires after seven days. Anyone with repository read access can download the artifact, including signed-in visitors to this public fork.
5. On Windows, extract the full ZIP, sign in to Steam with [Banana Shooter](https://store.steampowered.com/app/1949740/Banana_Shooter/) in your library, close the original game and double-click **BananaShooter2.exe**. Keep all files together. Use the same ZIP on both PCs for multiplayer.

## Build an existing PR or main

Open **Actions → Windows playtest → Run workflow**, select **main** as the workflow branch, and enter the open PR number. Leave the number blank to build the selected revision of `main`. The manual option still requires approval and can run independently of regression tests. Review the latest test results first.

## One-time setup for the owner

- Keep GitHub Actions enabled. Under **Settings → Environments → unity-pr-builds**, keep **MikeY10002** as required reviewer and restrict deployments to protected branches. Keep `main` protected. The trusted workflow runs from `main` and checks out the approved game revision by SHA.
- In that environment, add **environment secrets** named `UNITY_LICENSE` (complete Unity Personal ULF file contents), `UNITY_EMAIL` and `UNITY_PASSWORD`. Follow [GameCI's activation guide](https://game.ci/docs/github/activation/) for the license. Use a dedicated build account with the appropriate Unity entitlement. Keep secrets out of repository-wide settings, commits, issues, comments and chat.
- Unity executes project code and package scripts during import. Approving a job grants that code access to build credentials. Review the entire revision, including dependencies and editor scripts. Reject anything untrusted. A passing test suite alone cannot establish trust.
- The job uses GitHub-hosted runners, a pinned Windows Mono editor image for Unity 2021.3.45f2, and the project's `BuildLocalWindows.Build` method. No Steam login, R2 key, persistent runner or binary release is needed. Any Git LFS quota and artifact storage limits still apply.

## Verification

Run `python3 -B -m unittest discover -s tools/ci -v` to exercise the packaging checks without Unity. The packager checks for required player files, Windows binary headers and the Steam App ID. It includes notices and omits recordings, local maps, logs, workshop scratch files and debug symbols. A successful upload verifies packaging. Launch the build to check actual gameplay.
