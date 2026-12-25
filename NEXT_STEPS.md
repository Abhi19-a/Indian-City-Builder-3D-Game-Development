# Next Steps

**Do these in order. Claude does the work; the user only does the steps marked (YOU).**

## Step 1 - Quick Android test build (recommended before Stage 2)

Goal: prove that a build from this project installs and runs on the Redmi Note 13 Pro+
*before* we build lots of game. Catching phone problems early is much easier.

1. (Claude) Set the game name "Indian City Builder" and Android package id in Player Settings.
2. (Claude) Set Android options: ARM64, IL2CPP, minimum Android version, URP mobile quality.
3. (YOU) On the phone, turn on **Developer options** and **USB debugging**, connect it by USB
   cable and tap "Allow" on the phone. Claude will give exact steps when we get here.
4. (Claude) Build an APK of the sample scene, install it on the phone, and check it runs.
5. (Claude) Also make a Windows build and run it on the laptop.

## Step 2 - Stage 2: terrain and Indian environment

- City-builder camera: pan, zoom, rotate (mouse on PC, touch on phone).
- Ground/terrain, sky and sun lighting.
- First low-poly Indian trees (coconut, banyan, neem) - placeholders first.
- FPS counter and a Low/Medium/High graphics setting.
- Confirm art style with the user (proposed: stylised low-poly, see DECISIONS.md D7).

## How to open the project in Unity yourself

Run in a terminal:

```
unity open E:\Projects\IndianCityBuilder\Game
```

(This starts Unity 6.7 with this project. Or just ask Claude to open it.)
