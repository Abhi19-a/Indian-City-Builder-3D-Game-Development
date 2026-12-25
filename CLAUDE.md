# Instructions for Claude Code - Indian City Builder

## At the start of EVERY session
1. Read `PROJECT_STATUS.md`, `NEXT_STEPS.md`, `TODO.md` and the newest entry in `DEVELOPMENT_LOG.md`.
2. Run `git status` and `git log --oneline -10` to see uncommitted work and recent commits.
3. Continue from "Where we stopped". **Never restart the project from scratch.**

## At the end of EVERY session (or after a milestone)
1. Update `PROJECT_STATUS.md` (including "Where we stopped") and `NEXT_STEPS.md`.
2. Add a new entry at the top of `DEVELOPMENT_LOG.md` (work done, errors, exact stopping point).
3. Record new choices in `DECISIONS.md` and new problems in `TODO.md`.
4. Commit with a clear message and `git push`. Verify the push succeeded.

## Rules
- The user is a beginner: simple English, one step at a time, exact commands, explain briefly.
- Do the work yourself; ask only for permissions, sign-ins and genuine decisions.
- Never overwrite working code without a commit first. Never commit `Game/Library`, builds or secrets.
- Unity project is in `Game/`. Unity Editor installs go to `E:\Unity\Editors` (drive C: is low on space).
- Targets: Android ~30 FPS (Redmi Note 13 Pro+), Windows 30-60 FPS on Intel Iris Xe. Keep it light.
- For Unity work, use the `unity:using-unity` skill index (e.g. `unity-cli`, `new-unity-project`,
  `craft-game-floors`, `initialize-ai-navigation`, `ui`) instead of answering from memory.
- Report any tool or skill installation honestly: exact name, purpose, source.
- Unity 6.7 rule: any class with static fields/auto-properties/events needs
  `[Unity.Scripting.LifecycleManagement.NoAutoStaticsCleanup]` (or `AutoStaticsCleanup` + `partial`),
  otherwise warnings UAL0010/UAL0013 appear. Keep the console at 0 errors / 0 warnings.
- Unity CLI: `C:\Users\ABHISHEK\AppData\Local\Unity\bin\unity.exe`. Pass
  `--project-path E:\Projects\IndianCityBuilder\Game` to every `unity command`. In PowerShell 5.1,
  `--code` strings containing double quotes get mangled: run those through the Bash tool.
- Build profiles made with `unity build --create-profile` while the Editor is closed are EMPTY
  (no platform settings). Fix: load the profile in a running Editor and re-save it
  (`AssetDatabase.LoadAssetAtPath<BuildProfile>` + `SetDirty` + `SaveAssetIfDirty`).
- `unity build` / `--create-profile` refuse while the Editor has the project open: close it with
  `unity close <project> --if-saved` first.
- Builds: Windows `unity build Game --target StandaloneWindows64 --output Builds\Windows\IndianCityBuilder.exe`;
  Android `unity build Game --profile Android --android-export-type apk --output Builds\Android\IndianCityBuilder.apk`.
  adb: `E:\Unity\Editors\6000.7.1f1\Editor\Data\PlaybackEngines\AndroidPlayer\SDK\platform-tools\adb.exe`.
