# Hafenkurve — Unity Android E46 test build

This branch is a clean Unity 6 rebuild. The previous repository did not contain its original `Assets/` source tree, so this project creates a new, inspectable foundation instead of claiming to restore missing files.

## Editor and target
- Unity 6.0.35f1
- Built-in Render Pipeline
- Android target, ARM64
- Unity glTFast 6.21.0 for GLB import

Open the repository folder in Unity Hub and wait for Package Manager to resolve dependencies. The editor setup creates `Assets/Scenes/Main.unity` and registers it in Build Settings. The E46 prefab builder imports the committed GLB into a Resources prefab when Unity finishes importing it.

## First playable prototype
- One player vehicle: BMW M3 E46; no other selectable player cars
- Real E46 GLB visual model, with a temporary collider/wheel-physics rig
- Rigidbody + four WheelColliders, suspension and friction setup
- Smooth chase camera
- Touch controls for steering, throttle, brake and reverse
- Automatic five-step transmission and manual five-gear shifting
- Speed-sensitive steering and reverse engagement interlock
- Nine AI traffic vehicles using the same E46 model
- Basic traffic obstacle detection, speed control and corner slowdown
- Keyboard controls for editor testing
- Headlamp toggle, rear brake lights, left/right indicators and hazards
- Garage overlay showing the single supported E46

## Vehicle model
The source GLB is committed at `Assets/Models/bmw_m3_e46.glb`. Unity glTFast imports it and `HafenE46PrefabBuilder` creates `Assets/Resources/Vehicles/BMW_M3_E46.prefab`. The prefab is then loaded by the runtime vehicle factory. The GLB geometry is preserved; wheel colliders and a simple chassis collider are added separately.

The source model's node names are generic, so exact wheel mesh animation and mapping of the source headlamp/tail-lamp lens meshes still require visual verification in Unity. Current headlight/stoplight illumination and amber indicator elements are placed at the vehicle corners as a functional first-test rig; this is not yet a final per-mesh light setup.

## Setup and first Android test
1. Install Unity 6.0.35f1 with Android Build Support, Android SDK & NDK Tools, and OpenJDK.
2. Open the project in Unity and wait for package import and C# compilation to finish.
3. Confirm `Assets/Resources/Vehicles/BMW_M3_E46.prefab` appears in the Project window. If not, run **Hafenkurve → 4 - Build BMW M3 E46 Prefab** and inspect the Console.
4. Run **Hafenkurve → 1 - Create or Repair Main Scene**.
5. Run **Hafenkurve → 2 - Configure Android ARM64**.
6. Run **Hafenkurve → 3 - Validate Project** and fix any Console errors.
7. Enter Play Mode first. Check steering, acceleration, brake/reverse, camera, lights, indicators, garage overlay and AI traffic.
8. Build and install on an Android ARM64 device. Verify touch controls and performance there.

The repository validation workflow checks source structure and configuration only. It does not run the Unity Editor, compile C# against Unity assemblies, or produce an Android APK. A successful first device test must be confirmed separately.

## Scope and limitations
This is a technical prototype, not a finished PMM2-scale game. It does not yet include realistic traffic rules, detailed road infrastructure, save progression, networking, tuning UI, sound, or production-quality lighting. No Unity Editor compile or Android device build has yet been run in this environment.

Verify the source model license before public redistribution.
