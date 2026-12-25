# Indian City Builder (3D)

A 3D city-building and management game set in India. You start with a small amount
of money (₹) and grow a city: build roads (straight and curved), houses, apartments,
shops and factories, run bus services, collect taxes and business income, and reinvest
it to expand.

The look and feel are Indian: auto-rickshaws, buses, bikes, trucks, Indian-style
buildings, roadside trees and landscapes. Later stages may add railways, metro, airports,
ports, rivers, monsoon weather and regional environments such as the Western Ghats
and coastal Karnataka.

- **Platforms:** Android (first priority) and Windows PC
- **Mode:** Offline, single-player
- **Phase 1 goal:** A playable test build to share with friends' devices (not a public release)

---

## Where things are

| Folder / file | What it contains |
|---|---|
| `Game/` | The Unity project (created in Stage 1). Open this folder in Unity. |
| `Art/Blender/` | Blender source files (`.blend`) for 3D models |
| `Art/Reference/` | Reference photos and sketches |
| `Tools/` | Helper scripts, for example `backup-now.bat` |
| `PROJECT_STATUS.md` | Where the project stands right now |
| `NEXT_STEPS.md` | The exact next tasks to do |
| `DEVELOPMENT_LOG.md` | What was done in each work session |
| `DECISIONS.md` | Important technical and design choices, and why |
| `TODO.md` | Remaining tasks and known problems |
| `CLAUDE.md` | Instructions Claude Code reads at the start of every session |

---

## Tools used

| Tool | Purpose | Status |
|---|---|---|
| Unity 6000.7.1f1 (6.7 LTS, URP) | Game engine | Installed in `E:\Unity\Editors` with Android support |
| Unity CLI 1.4.0 | Installs and controls Unity from the command line | Installed |
| Blender | 3D modelling | Not installed yet (needed from Stage 4) |
| Git 2.51 + Git LFS 3.7 | Version control and large-file storage | Installed |
| GitHub | Online backup | Connected |
| VS Code / Windsurf | Code editor | Installed |

---

## Development computer

- Intel Core i5-1235U (10 cores / 12 threads), 16 GB RAM
- Intel Iris Xe integrated graphics (driver 31.0.101.4502)
- Project is stored on drive **E:** (C: has very little free space)
- Android test phone: Redmi Note 13 Pro+ 5G

---

## How to continue after a break

1. Open the folder `E:\Projects\IndianCityBuilder` in Windsurf/VS Code.
2. Start Claude Code and say: **"Continue the Indian City Builder project."**
3. Claude reads `PROJECT_STATUS.md` and `NEXT_STEPS.md` and carries on from there.

## How to back up your work

Your work is saved on your laptop, and a copy is uploaded to GitHub:
https://github.com/Abhi19-a/Indian-City-Builder-3D-Game-Development

Claude commits and pushes at the end of each session. To back up yourself at any time,
double-click `Tools\backup-now.bat`.

## How to restore on a new computer

```
git clone https://github.com/Abhi19-a/Indian-City-Builder-3D-Game-Development.git E:\Projects\IndianCityBuilder
```

Then install Unity (same version as `Game/ProjectSettings/ProjectVersion.txt`) and open
the `Game` folder. Unity rebuilds its cache (`Library/`) automatically the first time.
