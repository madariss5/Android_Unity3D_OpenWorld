#!/usr/bin/env python3
"""Dependency-free structural checks for the Unity project (not a Unity compiler)."""
import json
from pathlib import Path
import sys
import struct

ROOT = Path(__file__).resolve().parents[1]
errors = []

def require(condition, message):
    if not condition:
        errors.append(message)

def balanced_csharp(path):
    text = path.read_text(encoding="utf-8")
    stack = []
    state = "code"
    i = 0
    while i < len(text):
        c = text[i]
        n = text[i + 1] if i + 1 < len(text) else ""
        if state == "code":
            if c == "/" and n == "/":
                state = "line"; i += 1
            elif c == "/" and n == "*":
                state = "block"; i += 1
            elif c == '"':
                state = "string"
            elif c == "'":
                state = "char"
            elif c == "{":
                stack.append(i)
            elif c == "}":
                if not stack:
                    return False, "closing brace without opening brace"
                stack.pop()
        elif state == "line":
            if c == "\n":
                state = "code"
        elif state == "block":
            if c == "*" and n == "/":
                state = "code"; i += 1
        elif state in ("string", "char"):
            if c == "\\":
                i += 1
            elif (state == "string" and c == '"') or (state == "char" and c == "'"):
                state = "code"
        i += 1
    if state in ("block", "string", "char"):
        return False, "unterminated comment or literal"
    if stack:
        return False, f"{len(stack)} unclosed brace(s)"
    return True, ""

manifest_path = ROOT / "Packages/manifest.json"
require(manifest_path.is_file(), "Packages/manifest.json is missing")
if manifest_path.is_file():
    try:
        manifest = json.loads(manifest_path.read_text(encoding="utf-8"))
        deps = manifest.get("dependencies", {})
        require("com.unity.ugui" in deps, "com.unity.ugui is required for the mobile UI")
        require(deps.get("com.unity.cloud.gltfast") == "6.21.0", "glTFast 6.21.0 is required")
    except Exception as exc:
        errors.append(f"manifest JSON is invalid: {exc}")

version_path = ROOT / "ProjectSettings/ProjectVersion.txt"
require(version_path.is_file(), "ProjectSettings/ProjectVersion.txt is missing")
if version_path.is_file():
    require("m_EditorVersion: 6000.0.35f1" in version_path.read_text(encoding="utf-8"),
            "Project is not pinned to Unity 6000.0.35f1")

runtime = ROOT / "Assets/Scripts/Runtime/HafenBootstrap.cs"
setup = ROOT / "Assets/Editor/HafenProjectSetup.cs"
model_builder = ROOT / "Assets/Editor/HafenE46PrefabBuilder.cs"
model = ROOT / "Assets/Models/bmw_m3_e46.glb"
require(runtime.is_file(), "Runtime bootstrap script is missing")
require(setup.is_file(), "Editor setup/validation script is missing")
require(model_builder.is_file(), "E46 prefab builder is missing")
require(model.is_file() and model.stat().st_size > 1000000, "BMW E46 GLB is missing or unexpectedly small")
if model.is_file():
    try:
        data = model.read_bytes()
        require(len(data) >= 20 and data[:4] == b"glTF", "BMW E46 GLB header is invalid")
        if len(data) >= 20 and data[:4] == b"glTF":
            version, declared_length = struct.unpack_from("<II", data, 4)
            json_length, json_type = struct.unpack_from("<II", data, 12)
            require(version == 2, "BMW E46 GLB must use glTF 2.0")
            require(declared_length == len(data), "BMW E46 GLB declared size does not match file size")
            require(json_type == 0x4E4F534A, "BMW E46 GLB JSON chunk is missing")
            gltf = json.loads(data[20:20 + json_length].decode("utf-8").rstrip(" \\t\\r\\n\\0"))
            require(gltf.get("asset", {}).get("version") == "2.0", "BMW E46 GLB JSON version is not 2.0")
            require(len(gltf.get("meshes", [])) >= 20, "BMW E46 GLB has unexpectedly few meshes")
    except Exception as exc:
        errors.append(f"BMW E46 GLB validation failed: {exc}")

if runtime.is_file():
    source = runtime.read_text(encoding="utf-8")
    for token in (
        "RuntimeInitializeOnLoadMethod", "WheelCollider", "GetWorldPose",
        "SetPlayerControlled", "LegacyRuntime.ttf", "StandaloneInputModule",
        "DriveInput.Reverse", "lamps.SetBrake(brake>0.01f || (reverseRequested && !reversing))", "ToggleIndicatorLeft", "ToggleIndicatorRight", "ToggleHazards", "RegisterIndicator", "ToggleTransmissionMode", "ShiftGear", "GearRatios", "GEAR_UP", "GEAR_DOWN", "CreateTraffic", "TrafficVehicleAI", "Physics.RaycastAll", "CruiseSpeed", 'Resources.Load<GameObject>("Vehicles/BMW_M3_E46")', "BMW_E46_Visual", "headlight_led", "taillight"
    ):
        require(token in source, f"Runtime script is missing expected feature/token: {token}")
    require("CreateCar(i, new Vector3(i * 4f, .02f, -5f), i == 0)" in source,
            "The first vehicle must be configured as the player vehicle")
    require('private readonly string[] carNames = { "BMW M3 E46" };' in source,
            "The active vehicle roster must contain only the BMW M3 E46")
    require('MakeButton("CAR_PREV"' not in source and 'MakeButton("CAR_NEXT"' not in source,
            "Car selection controls must remain disabled in the one-car phase")
    require("if (i != 0) car.gameObject.SetActive(false);" in source,
            "Non-player traffic cars should start inactive")

if model_builder.is_file():
    source = model_builder.read_text(encoding="utf-8")
    for token in ("AssetDatabase.LoadAssetAtPath<GameObject>(ModelPath)", "PrefabUtility.SaveAsPrefabAsset",
                  "Assets/Resources/Vehicles", "BMW_M3_E46.prefab", "Quaternion.Euler(-90f, 180f, 0f)"):
        require(token in source, f"E46 prefab builder is missing: {token}")

if setup.is_file():
    source = setup.read_text(encoding="utf-8")
    for token in ("AndroidArchitecture.ARM64", "ScriptingImplementation.IL2CPP",
                  "AndroidBuildSystem.Gradle", "ValidateProject", "Assets/Scenes/Main.unity"):
        require(token in source, f"Android setup script is missing: {token}")


for stale in ("Assembly-CSharp.csproj", "Assembly-CSharp-firstpass.csproj",
              "Assembly-CSharp-Editor.csproj", "unitycar.sln"):
    require(not (ROOT / stale).exists(), f"Stale generated Unity file should be removed: {stale}")
require(not (ROOT / "obj").exists(), "Stale obj cache directory should be removed")

cs_files = list((ROOT / "Assets").rglob("*.cs")) if (ROOT / "Assets").exists() else []
require(bool(cs_files), "No C# scripts found under Assets")
for path in cs_files:
    ok, reason = balanced_csharp(path)
    require(ok, f"C# structural check failed in {path.relative_to(ROOT)}: {reason}")

if errors:
    print("PROJECT VALIDATION FAILED")
    for error in errors:
        print(" - " + error)
    sys.exit(1)

print(f"Project structure checks passed ({len(cs_files)} C# files).")
print("Note: this is not a Unity compilation or Android device-build test.")
