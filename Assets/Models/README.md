# BMW M3 E46 — model import staging

The project is intentionally limited to one vehicle: the BMW M3 E46.

The optimized E46 model is available in the conversation attachment `Hafenkurve_vehicle_models_optimized.zip` as `BMW_M3_E46.glb`. Extract only that file into this folder.

## Unity import requirements

Unity does not import GLB natively. Install a compatible glTFast importer, then import `BMW_M3_E46.glb`. Do not rename the GLB to FBX; that does not convert it.

After import, inspect the model's forward axis, scale (target overall length roughly 4.5 m), ground clearance, wheel positions, and material assignments in the Scene view. The source GLB has 27 meshes but generic node names, so wheel pivots and lamp meshes must be identified visually; do not assume node names or attach lights to glass/body panels.

Create one E46 prefab only after inspection. Add a Rigidbody and four WheelColliders positioned at the actual wheel centers, then link the visible wheel transforms to the vehicle controller. Headlamps, tail/brake lamps, and indicator emitters must be attached to the corresponding real lamp meshes and tested separately.

## Current repository status

The runtime vehicle roster is restricted to one E46 slot, but the GLB binary is not yet committed in this branch and the generated placeholder body is still used at runtime. The asset was optimized and structurally validated outside Unity; it has not yet been imported, compiled, or tested on an Android device.

Verify the source asset license before publishing or redistributing it.
