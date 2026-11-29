# Physics-Driven VR Tower-Crane Operation Simulator

A virtual-reality tower-crane operation simulator built in Unity. The user steps into VR, grabs the control joysticks, and operates a tower crane — slewing the jib, moving the trolley, raising and lowering the hook on a physics-driven cable, and picking up and placing loads.

## What it does & why

Operating heavy machinery like a tower crane is high-stakes and expensive to train for. VR offers a safe, repeatable environment to practice the coordination involved. This project recreates a tower crane with realistic controls: the hook hangs from a `SpringJoint`-based cable whose length you pay out or reel in, loads are picked up with a proximity-based grab, and the whole rig is driven through the VR controllers' joysticks and buttons.

## Features

- **VR locomotion & interaction** via OpenXR and the Unity XR Interaction Toolkit (controller + hand tracking support).
- **Joystick crane control** (`CraneVRControl.cs`) — right stick slews/moves the trolley, left stick pays the cable in and out via a spring joint.
- **Hook grab system** (`grabObject.cs`, `HookString.cs`) — pick up the nearest object tagged `Grabbable` within a radius and release it on a button press, using runtime physics joints.
- **In-world menu & teleportation** (`MenuFollowController.cs`, `MenuButtonInteraction.cs`, `CharacterTeleporter.cs`).
- **Scene reset** (`ResetManager.cs`, `ObjectResetter.cs`) to return loads to their start positions.

## Tech stack

- **Unity 6** (`6000.0.51f1`), Universal Render Pipeline
- **OpenXR** + **XR Interaction Toolkit** + **XR Hands**
- C# with the Unity Input System
- 3D tower-crane model with PBR textures (FBX + texture maps under `Assets/Crane/`)

## Project structure

```
Assets/
  CraneVRControl.cs      Joystick-driven crane (trolley, slew, cable)
  grabObject.cs          Hook grab/release of tagged loads
  HookString.cs          Cable / hook-string behaviour
  CharacterTeleporter.cs Teleport locomotion
  JoystickHandler.cs     Input handling
  Menu*.cs               In-world VR menu
  Reset*.cs / ObjectResetter.cs  Scene/object reset
  Crane/                 Tower-crane FBX model + PBR textures
  Scenes/                Unity scenes
  Samples/               XR Interaction Toolkit / XR Hands sample assets
ProjectSettings/         Unity project settings
Packages/                Unity package manifest
```

## Setup & run

1. Install **Unity 6 (`6000.0.51f1`)** via Unity Hub (Android build support if targeting a standalone headset such as Quest).
2. Open this folder as a project in Unity Hub — Unity will restore packages from `Packages/manifest.json`.
3. Open a scene under `Assets/Scenes/` (or the crane scene in `Assets/`).
4. Connect a VR headset (OpenXR-compatible) and press **Play**, or build to an Android-based headset.

> Note: this repo intentionally excludes Unity's generated `Library/`, `Temp/`, and build folders (see `.gitignore`); Unity regenerates them on first open.

## My role

This was a **team project** for a VR/extended-reality course at the University of Oulu. I was the **primary developer**, leading the crane control system, the hook grab/physics interaction, and the VR scene integration.
