# BMW M3 E46 — Unity vehicle asset

The BMW M3 E46 model is committed at `Assets/Models/bmw_m3_e46.glb`. This is the only supported player-car model for the first test; do not add the E30 or other selectable vehicles yet.

## Import path
- Unity 6.0.35f1 uses Unity glTFast 6.21.0 (`com.unity.cloud.gltfast`).
- glTFast registers a scripted importer for `.glb` and imports the model into Unity assets.
- `Assets/Editor/HafenE46PrefabBuilder.cs` creates `Assets/Resources/Vehicles/BMW_M3_E46.prefab`.
- Runtime loads that prefab from Resources and adds the Rigidbody, four WheelColliders and a chassis collider.

## First-test visual/physics setup
The GLB contains 27 mesh objects with generic node names rather than descriptive wheel/headlamp names. Its measured source bounds are approximately 2.1 m wide, 4.75 m long and 1.46 m high. The editor builder rotates the source axes into Unity vehicle orientation; the original geometry and materials are retained.

The first-test rig uses four WheelColliders positioned for the E46 wheelbase and separate light sources at the front/rear corners. Amber indicator lenses are small corner meshes. Exact wheel-mesh rotation and direct emissive mapping to the model's real headlamp, tail-lamp and indicator lens meshes still need inspection in the Unity Editor. Do not bind light emission to glass or body materials.

## Required verification
1. Confirm the GLB imports without errors and the generated prefab appears under Resources.
2. Inspect front/rear orientation and dimensions in Scene view.
3. Check collider alignment and wheel contact while driving.
4. Verify headlights illuminate ahead, brake lights illuminate only under braking/headlights, and amber indicators blink only at the corner elements.
5. Run Play Mode, then an Android ARM64 device build.

A green structural GitHub Actions check is not proof of Unity import, C# compilation or device behavior. Verify the source asset license before redistributing it.
