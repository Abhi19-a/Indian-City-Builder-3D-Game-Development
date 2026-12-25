# Next Steps

**Do these in order. Claude does the work; the user only does the steps marked (YOU).**

## Step 1 - Unity account (YOU)

If you don't already have one, create a free Unity account at https://id.unity.com
(you can sign up with Google). Tell Claude when it's ready.

## Step 2 - Install the Unity CLI (Claude)

Official installer from unity.com:

```
irm https://unity.com/install.ps1 | iex
```

Then check it with `unity --version`.

## Step 3 - Sign in and activate the free licence (YOU approve, Claude runs)

- `unity auth login` opens a browser window: sign in with your Unity account.
- Activate the free **Unity Personal** licence. This accepts the Unity Editor terms and the
  Unity Personal licence: https://unity.com/legal/editor-terms-of-service/software

## Step 4 - Install the Unity Editor on drive E: (Claude)

- Set the Editor install folder to `E:\Unity\Editors` (keeps drive C: free).
- Install the latest Unity 6 LTS with **Android Build Support** (includes OpenJDK, Android SDK & NDK).
  Windows building is included by default.
- Download is several GB, so it may take 30-60 minutes.

## Step 5 - Create the Unity project (Claude)

- URP 3D template, created in `E:\Projects\IndianCityBuilder\Game`.
- Add an editor auto-save script (saves open scenes every few minutes and before Play mode).
- Open in Unity, confirm zero console errors.
- Commit and push to GitHub.

## After Stage 1

Stage 2: basic terrain, camera controls (pan / zoom / rotate, touch + mouse), and a first
Indian-looking environment (ground, trees, sky, lighting).
