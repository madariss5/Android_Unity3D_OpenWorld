# BMW M3 E46 — Unity vehicle asset

The BMW M3 E46 model is present in this repository at:

`Assets/Models/bmw_m3_e46.glb`

The project is intentionally limited to this one car for the current development phase. Do not add the E30 or other selectable player cars.

## Import and runtime integration

The model is a GLB file. Unity needs a compatible glTF importer (for example glTFast) to turn it into Unity mesh/material assets. The runtime bootstrap currently contains a procedural placeholder vehicle generator; the next integration step is to import this GLB, create an E46 prefab, and replace the placeholder body/wheels with the actual model hierarchy.

Before wiring the prefab, inspect the imported hierarchy in Unity:
- Identify the real wheel transforms and their centers.
- Preserve the original body proportions and material assignments.
- Identify the actual headlamp, tail/brake lamp, and left/right indicator meshes.
- Attach lights and emissive controls only to those corresponding lamp parts, never to windows or generic body surfaces.
- Set model scale and forward orientation before placing the four WheelColliders.
- Test garage view, road view, suspension travel, steering, braking, indicators, and headlights on Android.

## Current status

The GLB source asset is committed in this repository. A successful structural GitHub Actions check does not prove that Unity has imported or compiled the model. Confirm import, prefab setup, Unity Editor compilation, and an Android device build separately.

Verify the source asset license before redistributing the model publicly.
