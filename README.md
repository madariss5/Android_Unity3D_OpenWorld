# Hafenkurve — Unity Android driving foundation

This branch is a clean Unity 6 rebuild. The previous repository did not contain its original `Assets/` source tree, so this project creates a new, inspectable foundation instead of claiming to restore missing files.

## Editor
- Unity 6.0.35f1
- Built-in Render Pipeline
- Android target, ARM64

Open the repository folder in Unity Hub. On first editor load, the editor setup script creates `Assets/Scenes/Main.unity` and registers it in Build Settings. The runtime bootstrap generates a driving test environment when the scene starts.

## First playable prototype
- Runtime-generated road grid and placeholder city blocks
- Three placeholder vehicle configurations; one active player car at a time
- Rigidbody + four WheelCollider base with suspension and friction setup
- Wheel meshes synchronized to WheelCollider poses
- Smooth chase camera
- Touch controls for steering, throttle, brake and reverse
- Automatic five-step transmission and manual five-gear shifting
- Speed-sensitive steering and reverse engagement interlock
- Nine AI traffic vehicles following a four-way urban loop
- Basic traffic obstacle detection, speed control and corner slowdown
- Keyboard controls for editor testing
- Headlamp and rear lamp toggle prototype
- Garage car selection buttons
- Android-scaled overlay UI

## Setup and validation
1. Install Unity 6.0.35f1 with Android Build Support, Android SDK & NDK Tools, and OpenJDK.
2. Open the project in Unity and wait for package import/compilation.
3. Run **Hafenkurve → 1 - Create or Repair Main Scene**.
4. Run **Hafenkurve → 2 - Configure Android ARM64**.
5. Run **Hafenkurve → 3 - Validate Project** and inspect the Console.
6. In Build Profiles, verify Android is active, then build to an ARM64 device.

The validation menu checks project files, UGUI dependency, enabled Main scene and key Android settings. It is not a substitute for a successful Unity compile or a device test.

## Known scope and limitations
This is a technical prototype, not a finished PMM2-scale game. Cars and the city are procedural placeholders. Detailed vehicle meshes, real road networks, traffic AI, save progression, networking, tuning UI, realistic light optics, sound and device profiling remain to be implemented and tested. No Unity Editor or Android device build has yet been run in this environment.
