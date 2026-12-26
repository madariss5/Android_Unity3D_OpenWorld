# Hafenkurve — Unity Android foundation

This repository is being rebuilt as a clean Unity project. The old repository contained project settings and an APK, but not the original `Assets/` source tree. This branch therefore starts a new, inspectable project rather than pretending to restore missing source.

## Editor
- Unity 6.0 (6000.0.35f1)
- Built-in Render Pipeline
- Android target (configure Android Build Support, SDK, NDK and OpenJDK in Unity Hub)

Open this repository folder in Unity Hub. On first editor load, the editor setup script creates `Assets/Scenes/Main.unity` and registers it in Build Settings. The runtime bootstrap then generates a basic driving test environment automatically.

## Current foundation
- Runtime-generated test city and road grid
- Three placeholder vehicle configurations
- Rigidbody + four WheelCollider vehicle base
- Chase camera
- Touch controls for steering, throttle and brake
- Keyboard controls for editor testing
- Headlamp/tail-lamp toggle prototype
- Basic garage vehicle selection scaffold
- Android-oriented 60 FPS target and UI scaling

## Android build
1. Install Unity 6.0.35f1 with Android Build Support, Android SDK & NDK Tools, and OpenJDK.
2. Open **File → Build Profiles**, select Android and switch platform.
3. Set Package Name under **Project Settings → Player → Android**.
4. Use ARM64, IL2CPP, and an appropriate minimum API level for the target devices.
5. Build the generated Main scene.

## Important scope
This is a technical starting point, not a finished PMM2-scale game. The cars and city are procedural placeholders. Production vehicle meshes, licensed audio, detailed world art, traffic AI, save progression, networking, tuning UI and full lighting validation still need dedicated implementation and device testing.
