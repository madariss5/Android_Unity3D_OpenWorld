#!/usr/bin/env python3
"""Dependency-free structural checks for the Unity project (not a Unity compiler)."""
import json
from pathlib import Path
import sys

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
    except Exception as exc:
        errors.append(f"manifest JSON is invalid: {exc}")

version_path = ROOT / "ProjectSettings/ProjectVersion.txt"
require(version_path.is_file(), "ProjectSettings/ProjectVersion.txt is missing")
if version_path.is_file():
    require("m_EditorVersion: 6000.0.35f1" in version_path.read_text(encoding="utf-8"),
            "Project is not pinned to Unity 6000.0.35f1")

runtime = ROOT / "Assets/Scripts/Runtime/HafenBootstrap.cs"
setup = ROOT / "Assets/Editor/HafenProjectSetup.cs"
require(runtime.is_file(), "Runtime bootstrap script is missing")
require(setup.is_file(), "Editor setup/validation script is missing")

if runtime.is_file():
    source = runtime.read_text(encoding="utf-8")
    for token in (
        "RuntimeInitializeOnLoadMethod", "WheelCollider", "GetWorldPose",
        "SetPlayerControlled", "LegacyRuntime.ttf", "StandaloneInputModule",
        "DriveInput.Reverse", "lamps.SetBrake(brake>0.01f || (reverseRequested && !reversing))", "ToggleIndicatorLeft", "ToggleIndicatorRight", "ToggleHazards", "RegisterIndicator", "ToggleTransmissionMode", "ShiftGear", "GearRatios", "GEAR_UP", "GEAR_DOWN", "CreateTraffic", "TrafficVehicleAI", "Physics.RaycastAll", "CruiseSpeed"
    ):
        require(token in source, f"Runtime script is missing expected feature/token: {token}")
    require("CreateCar(i, new Vector3(i * 4f, 1f, -5f), i == 0)" in source,
            "The first vehicle must be configured as the player vehicle")
    require('private readonly string[] carNames = { "BMW M3 E46" };' in source,
            "The active vehicle roster must contain only the BMW M3 E46")
    require('MakeButton("CAR_PREV"' not in source and 'MakeButton("CAR_NEXT"' not in source,
            "Car selection controls must remain disabled in the one-car phase")
    require("if (i != 0) car.gameObject.SetActive(false);" in source,
            "Non-player traffic cars should start inactive")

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
