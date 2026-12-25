# Next Steps

**Do these in order. Claude does the work; the user only does the steps marked (YOU).**

**Session 1 ended 2026-12-25.** The user is happy with the Stage 2 prototype for now.
Start the next session with Step 3 (roads). Steps 1-2 are optional (laptop FPS reading and
camera tweaks can happen any time).

## Step 1 - Try the prototype (YOU, optional)

- **Laptop:** double-click `E:\Projects\IndianCityBuilder\Builds\Windows\IndianCityBuilder.exe`.
  Read the FPS in the top-left; press the top-right button to switch Low / Medium / High.
  Controls: W A S D move, left/middle drag move, right drag rotate/tilt, wheel or Z/X zoom, Q/E rotate.
  Close with Alt+F4.
- **Phone:** open "Indian City Builder". One finger drag = move, pinch = zoom, twist = rotate.
- Tell Claude: the FPS on the laptop at each level, and anything that feels wrong
  (too fast/slow, too zoomed, hard to control).

## Step 2 - Adjust from feedback (Claude)

Camera speeds/limits and look are set in `CityCameraController` and `PrototypeSceneBuilder`.
Re-run `Tools > Indian City Builder > Rebuild Prototype Scene` after builder changes.

## Step 3 - Stage 3: roads

1. Build-tool framework: a bottom toolbar (Road, Bulldoze), left-drag used by the active tool
   (turn off `CityCameraController.allowLeftDragPan` while a tool is active).
2. Straight roads: click start, click end, preview, cost shown.
3. Curved roads (Bezier curves) with a snapping grid.
4. Intersections where roads meet.
5. Road mesh generation (two-lane Indian road, low-poly, with simple markings).
6. Test on laptop and phone, record FPS, commit and push.

## How to test on the phone (for reference)

- Phone connected by USB, unlocked, USB debugging + Install via USB on.
- Claude builds the APK and installs it with adb; on the phone, wait for the countdown and tap **Install**.
- Claude can screenshot the phone with adb to read the FPS counter.
