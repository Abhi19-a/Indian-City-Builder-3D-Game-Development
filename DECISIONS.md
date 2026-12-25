# Decisions

Important technical and design choices, with the reason for each. Newest at the bottom.

---

### D1 - Engine: Unity 6 LTS with URP, C# - 2026-12-25
**Why:** Free (Unity Personal), builds Android and Windows from one project, URP is Unity's
render pipeline designed for mobile and integrated graphics. LTS = long-term support, fewer bugs.
Exact version is chosen at install time (the newest Unity 6 LTS release) and recorded in
`Game/ProjectSettings/ProjectVersion.txt`.

### D2 - Project location: `E:\Projects\IndianCityBuilder` - 2026-12-25
**Why:** C: had only 17.7 GB free; E: has 199 GB on the same internal SSD. A plain path
(no spaces or special characters) avoids Android/Gradle build errors. The Unity Editor will
also be installed on E: (`E:\Unity\Editors`). The original Desktop folder was left untouched.

### D3 - Folder layout: docs at the top, Unity project in `Game/` - 2026-12-25
**Why:** Keeps documentation, Blender source files (`Art/`) and tools separate from the
Unity project, so Unity doesn't import `.blend` source files or documents.

### D4 - Version control: Git + Git LFS, GitHub as online backup - 2026-12-25
**Why:** Git tracks every change and allows going back to any earlier version. Git LFS
stores large binary files (models, textures, audio) efficiently. GitHub repository:
https://github.com/Abhi19-a/Indian-City-Builder-3D-Game-Development
Unity's generated `Library/`, `Temp/`, `Logs/` folders and builds are never committed.
Note: GitHub limits free LFS storage and bandwidth; keep textures small and check usage at
https://github.com/settings/billing if pushes are refused.

### D5 - Scope for Phase 1: offline single-player, Android + Windows - 2026-12-25
**Why:** Get a working foundation first. Phase 1 is testing on friends' devices, so there is
no store publishing, monetisation, accounts or cloud services. Budget is not a constraint
for this phase (user's instruction).

### D6 - Performance targets - 2026-12-25
Android ~30 FPS (Redmi Note 13 Pro+), Windows 30-60 FPS on Intel Iris Xe.
Approach: low-poly models, small texture atlases, LOD, object pooling, GPU instancing,
simple simulation, adjustable graphics quality, map split into chunks/tiles.

### D8 - Exact Unity version: 6000.7.1f1 (Unity 6.7 LTS) - 2026-12-25
**Why:** Newest LTS available (alternatives were 6000.3.31f1 / 6.3 LTS and 6000.0.87f1 / 6.0 LTS,
which ends support soon). 6.7 has the longest support window. If a serious 6.7 bug blocks us,
fall back to 6.3 LTS. Installed with the Unity CLI 1.4.0 into `E:\Unity\Editors` with the
Android Build Support module (Windows building is built in).
Project created with `--no-cloud`: no Unity Cloud link, no online services (offline game).

### D7 - Art style: colourful stylised low-poly - 2026-12-25 (CONFIRMED by user)
**Why:** Runs well on integrated graphics and phones, is quick to model in Blender as a
beginner, and still looks clearly Indian through shapes and colours (auto-rickshaw yellow-green,
bright painted buildings, temple shapes, coconut and banyan trees).
Flat colours, flat shading, simple URP "Simple Lit" materials with GPU instancing.

### D9 - Camera: own controller, not Cinemachine (for now) - 2026-12-25
**Why:** A city-builder camera is a simple pivot + distance + angle. A small script
(`CityCameraController`) is easier to understand and cheaper than Cinemachine rigs.
Cinemachine stays installed in case we want cinematic shots later.
Controls: WASD/arrows, left/middle drag pan, right drag rotate/tilt, wheel or Z/X zoom, Q/E rotate;
touch: drag, pinch, twist. `allowLeftDragPan` will be switched off by build tools later.

### D10 - Generated placeholder art + scene builder - 2026-12-25
**Why:** Lets us test layout, camera and performance immediately without waiting for Blender
models. `Tools > Indian City Builder > Rebuild Prototype Scene` regenerates
`Assets/Art/Generated/*` and `Assets/Scenes/City.unity`. While the scene is still generated,
change the builder script, not the scene by hand. Real Blender models will replace the prefabs.

### D11 - UI: uGUI + TextMeshPro - 2026-12-25
**Why:** Unity's own guidance for runtime/mobile game UI. Canvas scales with screen size
(1920x1080 reference); `SafeAreaFitter` keeps UI clear of phone notches.

### D12 - Graphics quality levels - 2026-12-25
Low: 70% render scale, no shadows, 30 FPS cap. Medium (default): 85%, hard shadows to 80 m, 30 FPS.
High: 100%, soft shadows to 150 m, 2x MSAA, 60 FPS cap. Applied to a runtime copy of the URP
asset so the project's settings files never change while testing.
