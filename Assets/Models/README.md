# Vehicle model import staging

Place the two optimized user-supplied GLB files in this folder:

- `BMW_M3_E46.glb`
- `BMW_M3_E30.glb`

The optimized files are packaged in the conversation attachment `Hafenkurve_vehicle_models_optimized.zip`.

## Important

Unity's built-in model importer does not import GLB directly. Install a compatible glTFast package in Unity Package Manager before importing these files. Do not rename a GLB to FBX; that does not convert it.

After import, inspect each model's forward axis, scale (target overall length roughly 4.2–4.6 m), wheel pivots, and material assignments in the Scene view. Only then create a vehicle prefab and add a Rigidbody, four WheelColliders, wheel visual references, and the vehicle controller. The supplied models have different node structures; wheel positions must be checked per model rather than copied blindly.

The GLB assets have been optimized and structurally validated outside Unity, but have not yet been imported or compiled in the Unity Editor. Verify the source licenses before publishing or redistributing the models.
