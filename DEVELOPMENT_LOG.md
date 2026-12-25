# Development Log

Newest session at the top.

---

## Session 1 - 2026-12-25

**Goal:** Inspect the computer, set up the project folder, documentation and GitHub backup.

### Computer inspection results

| Item | Result |
|---|---|
| CPU | 12th Gen Intel Core i5-1235U, 10 cores / 12 threads |
| RAM | 15.7 GB usable |
| GPU | Intel Iris Xe Graphics, driver 31.0.101.4502 (integrated, shares system RAM) |
| Disk | One 512 GB KIOXIA NVMe SSD, split into C: and E: |
| C: free | 17.7 GB (too little for Unity + project) |
| E: free | 199.5 GB (same internal SSD) |
| OS | Windows 11 Home |

### Tools found

| Tool | Status |
|---|---|
| Git 2.51.2 | Installed |
| Git LFS 3.7.1 | Installed |
| Git Credential Manager 2.6.1 | Installed (handles GitHub sign-in) |
| VS Code 1.148, Windsurf | Installed |
| Eclipse Temurin JDK 17 | Installed (not needed; Unity brings its own JDK for Android) |
| Unity Hub / Unity Editor / Unity CLI | **Not installed** |
| Blender | **Not installed** |
| GitHub CLI (`gh`) | Not installed (not needed) |
| .NET SDK | Not installed (not needed yet) |

### Claude Code skills

- Already available: the **Unity skill pack** (`unity:using-unity`, 35 Unity skills including
  `new-unity-project`, `unity-cli`, `craft-game-floors`, `initialize-ai-navigation`, `ui`).
- No new skills were downloaded or installed in this session.

### Work done

- User chose to store the project on drive E: (C: low on space; the old Desktop folder name
  contains a special dash character that can break Android builds).
- Created `E:\Projects\IndianCityBuilder` with folders `Art/Blender`, `Art/Reference`, `Tools`.
- Created README, PROJECT_STATUS, DEVELOPMENT_LOG, NEXT_STEPS, DECISIONS, TODO, CLAUDE.md.
- Created `.gitignore` (Unity generated files, builds, secrets excluded) and `.gitattributes`
  (large binary files go to Git LFS).
- Created `Tools/backup-now.bat` for one-click backup.
- Initialised Git (branch `main`), connected to GitHub, made the first commit and pushed.

### Unity setup (later in Session 1)

- Installed **Unity CLI 1.4.0** from the official installer `https://unity.com/install.ps1`
  (checksum verified). Location: `C:\Users\ABHISHEK\AppData\Local\Unity\bin\unity.exe`.
  The installer also copied its 37 Unity agent skills into Windsurf, Cursor, VS Code (Copilot)
  and Grok Build skill folders.
- Set Unity Editor install folder to `E:\Unity\Editors`.
- Signed in to Unity (`unity auth login`) and activated the free **Unity Personal** licence.
- Installed Unity **6000.7.1f1** (6.7 LTS) + Android Build Support and created the URP 3D project
  in `Game/` (offline, `--no-cloud`). Setup added Cinemachine, the Pipeline package (lets the
  Unity CLI drive the Editor) and turned on Run In Background.
- Problem found: the Android child modules were NOT installed with the first install.
  Fixed by installing `android-sdk-ndk-tools` and `android-open-jdk-17.0.21.1+2` separately
  (also brought Android SDK Platforms 37 and Command Line Tools 21).
- Committed the untouched project as a restore point (`acec0ee`).
- First open stopped at the "Unity Editor Software Terms" dialog; the user accepted it in the Editor.
- Added `Game/Assets/Scripts/Editor/AutoSave.cs` (saves named scenes every 5 min and before Play;
  toggle under Tools > Auto Save).
- Problem found: Unity 6.7 warned UAL0010/UAL0013 on AutoSave (new rule: classes with static
  fields need `AutoStaticsCleanup` or `NoAutoStaticsCleanup`). Fixed with `[NoAutoStaticsCleanup]`.
  **Remember this rule for all future scripts with static fields.**
- Final check: console 0 errors, 0 warnings; AutoSave confirmed loaded.

### Stopped at

Stage 1 complete. Next: quick Android test build on the phone, then Stage 2.
