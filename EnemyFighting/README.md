# Enemy Fighting (development)

This is the first diagnostic build for the Hollow Knight enemy-vs-enemy mod.

## Current scope

- Loads as a Modding API mod.
- Scans active scene objects for live `HealthManager` components.
- Displays detected objects and their distance from the Knight.
- Lets you select a test target in the overlay.

**Important:** this is only a detection/selection test. It does not change enemy AI or make enemies attack each other yet.

## Build setup

1. Install/enable the Hollow Knight Modding API through Lumafly.
2. Copy the game's `Managed` folder into `HollowKnightManaged` beside this project.
3. Build `EnemyFighting.csproj` with Visual Studio or `dotnet build`.
4. Install the resulting `EnemyFighting.dll` using Lumafly's manual install option, then enable it.

The project references the game's `Assembly-CSharp.dll`, Modding API's `Modding.dll`, and `UnityEngine.dll`. If your installed API package stores these differently, adjust `HollowKnightRefs`.

## Test

Load a scene with several enemies. The overlay should list live objects with a `HealthManager`, sorted by distance from the Knight. Click an entry to select it. Check whether the list updates as enemies spawn and die.

This test tells us whether scene-wide enemy discovery works. The next stage is to inspect and redirect a specific enemy's target lookup.
