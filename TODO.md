# TODO

## Stage 1 - Setup (done)
- [x] Unity CLI, sign-in, Personal licence
- [x] Unity 6000.7.1f1 on E: with Android (SDK, NDK, OpenJDK)
- [x] URP 3D project in `Game/`
- [x] Editor auto-save script

## Before Stage 2 (done)
- [x] Product name "Indian City Builder", company "Abhi19a", id com.abhi19a.indiancitybuilder
- [x] Android test build on Redmi Note 13 Pro+ - installs and runs, no errors
- [x] Windows test build - runs, no errors

## Later
- [ ] Set up VS Code / Windsurf for Unity C# (Unity extension) when we start coding
- [ ] Release signing keystore for Android (only needed before sharing builds widely; debug-signed APK is fine for friends' testing)

## Stage 2 - Terrain and environment
- [x] City camera: pan, zoom, rotate (mouse + touch)
- [x] Ground, sky, sun lighting, haze
- [x] Placeholder low-poly trees (coconut, banyan, neem)
- [x] Graphics quality settings (Low / Medium / High)
- [x] FPS counter
- [ ] User feedback on camera feel
- [ ] Later: hills, river/water, rocks, more plants, tree LODs, real Blender tree models
- [ ] Known: TMP dynamic font atlas (`LiberationSans SDF.asset`) changes after Play mode - harmless

## Stage 3 - Roads
- [ ] Straight roads
- [ ] Curved roads (Bezier curves)
- [ ] Intersections
- [ ] Road cost deducted from money

## Stage 4 - Buildings
- [ ] Install Blender
- [ ] Zones / placement: houses, apartments, shops, factories
- [ ] Buildings must connect to a road

## Stage 5 - Vehicles and traffic
- [ ] Cars, buses, bikes, auto-rickshaws, trucks (low-poly, pooled)
- [ ] Vehicles follow roads
- [ ] Bus routes and stops

## Stage 6 - Economy
- [ ] Money (₹), taxes, business income, bus fares, upkeep costs
- [ ] Income/expense panel

## Stage 7 - Save/load
- [ ] Save city to a file, load it back

## Stage 8 - Builds
- [ ] Android APK on Redmi Note 13 Pro+ (target ~30 FPS)
- [ ] Windows build (target 30-60 FPS)
- [ ] Share test builds with friends

## Known problems
- Drive C: low on space (~17.7 GB free). Keep Unity, caches and project on E:.
- Unity's shared download/package caches default to drive C:; move them to E: if C: fills up.
