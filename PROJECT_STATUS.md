# Project Status

**Last updated:** 2026-12-25 (Session 1)
**Current stage:** Stage 2 - Basic terrain and Indian environment (**foundation complete**; user said "for now it is good")
**Next session:** Stage 3 - roads (see `NEXT_STEPS.md`). Session ended 2026-12-25 at the user's request.

## Stage overview

| # | Stage | Status |
|---|---|---|
| 1 | Environment inspection and project setup | **Complete** |
| 2 | Basic terrain and Indian environment | Foundation done (camera, HUD, quality, ground, trees) |
| 3 | Straight and curved road construction | Not started |
| 4 | Buildings and placement system | Not started |
| 5 | Vehicles and basic traffic | Not started |
| 6 | Economy and virtual currency | Not started |
| 7 | Save/load city | Not started |
| 8 | Android and Windows builds | Not started |
| 9 | Railways, metro, airports, ships, advanced systems | Not started |
| 10 | Online features / multiplayer (only after offline game is stable) | Not started |

## Stage 1 checklist

- [x] Inspect computer (CPU, GPU, RAM, storage)
- [x] Check installed tools (Git, Git LFS, Unity, Blender, editors)
- [x] Create project folder `E:\Projects\IndianCityBuilder`
- [x] Create documentation files
- [x] Set up Git + Git LFS and connect to GitHub
- [x] First push to GitHub
- [x] Install Unity CLI 1.4.0 (from unity.com)
- [x] Sign in to Unity account and activate free Unity Personal licence
- [x] Install Unity 6000.7.1f1 (6.7 LTS) in `E:\Unity\Editors` with Android Build Support,
      Android SDK & NDK Tools, OpenJDK
- [x] Create the Unity URP 3D project in `Game/` (offline, no Unity Cloud)
- [x] Unity Editor Software Terms accepted (by the user, in the Editor)
- [x] Add editor auto-save script (`Game/Assets/Scripts/Editor/AutoSave.cs`)
- [x] Open project: 0 console errors, 0 warnings
- [x] Commit and push

## Stage 2 checklist

- [x] Art style confirmed: colourful low-poly (DECISIONS D7)
- [x] FPS counter + Low/Medium/High graphics button (saved between sessions)
- [x] City camera: mouse/keyboard + touch (drag, pinch, twist)
- [x] `City.unity`: ground, warm sun, sky, haze, 220 placeholder trees (palm/neem/banyan)
- [x] Tested: Editor 60 FPS (High) on Iris Xe; phone 30 FPS steady (Medium cap) on Vulkan
- [x] User feedback: "for now it is good" (no changes requested)
- [ ] Optional later: hills/river/water, rocks, more vegetation types, tree LODs

## Where we stopped

Stage 2 foundation is built and tested on the phone (30 FPS steady, Vulkan, no errors) and the
Windows build runs with no errors. Waiting for the user to try the controls.
Laptop FPS of the real Windows build not yet read (screenshot caught the wrong window) -
the user can check the on-screen counter.

### Earlier: Stage 1 build pipeline proven on both platforms:
- Windows build (`Builds\Windows\IndianCityBuilder.exe`, 101 MB) runs on the laptop, D3D11 on Iris Xe, no errors.
- Android APK (`Builds\Android\IndianCityBuilder.apk`, 31.9 MB) installed on the Redmi Note 13 Pro+
  over USB and runs: no errors, no crashes.
Nothing is half-finished. Next: Stage 2 (see `NEXT_STEPS.md`).

## Test phone

Redmi Note 13 Pro+ 5G (model 23090RA98I, "zircon"), Android 16 / HyperOS 3.0,
MediaTek Dimensity 7200 Ultra (MT6886), Mali-G610 MC4 GPU, 1220x2712 screen, 120 Hz.
USB debugging + "Install via USB" are on. Install pop-up has a countdown: wait, then tap Install.

## Project facts

| Item | Value |
|---|---|
| Unity version | 6000.7.1f1 (Unity 6.7 LTS) |
| Render pipeline | URP (Universal Render Pipeline) |
| Packages added by setup | Cinemachine 3.1.8 (cameras), Pipeline 1.2.0 (lets Claude control the Editor), Input System 6.7.0 |
| Unity Editor location | `E:\Unity\Editors\6000.7.1f1` |
| Unity CLI location | `C:\Users\ABHISHEK\AppData\Local\Unity\bin\unity.exe` |

## Known problems

- Drive C: has only ~17.5 GB free. Unity and the project are on drive E: to avoid this.
