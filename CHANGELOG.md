# Changelog
All notable changes to this project will be documented in this file.

## 12/14/2026
### Update
Update to Unity 6000.3.13f1 (URP 17.3, OpenXR 1.16).
Update to Meta XR SDKs v210 (Core, Interaction, Platform, MR Utility Kit) and Meta XR Audio SDK v209.
Remove the Meta XR Simulator package: the simulator is now a standalone app. In the Editor, Discover loads the simulator's synthetic environment room when one runs.
Use the URP Render Graph (Compatibility Mode is deprecated in Unity 6).
Update the colocation package and the Meta Tutorial Framework (1.0.7).

## 10/20/2026
### Update
Add the Unity Pipeline package (com.unity.pipeline) so the Unity CLI can drive the Editor.
Remove orphaned HandWithOffset overrides from OVRCameraRigForMR_Interactions (the working overrides are in DiscoverCameraRig).

### Fixes
Fix MRBike pedal attach/tighten failing intermittently.
Fix DroneRage guns not dropping on player death.
Fix MRBike sinking below the floor: the ISDK locomotor capsule no longer climbs colliders and raises the rig.
Fix MainMenuController Input exception flooding the Editor console in Play mode.

## 01/23/2026
### Update
Update to Unity 6000.0.59f2

## 12/10/2025
### Update
Update to Meta XR SDKs v81
Update to Meta Avatar SDK v40.0.1
Update to AppID 1.1.2

## 10/02/2025
### Update
Updated ISDK Hands to OpenXR.
Converted all hand grab poses to OpenXR.
Replaced the OVR Rig with the comprehensive OVR Rig from ISDK.

## 09/26/2025
### Update
Update to OpenXR backend

## 09/18/2025
### Update
Update to Meta XR SDKs v78

## 09/18/2025
### Update
Update to Unity 6000.0.50f1

## 09/12/2024
### Update
Update to Meta XR Sdks v68
Replace the deprecated controllerHands prefabs in the OVRCameraRigForMR_interactions and DiscoverCameraRig.
Re hook all interactors to support the OVRControllerDrivenHands
Integrate MRUK and Convert from OVRScene to MRUK
SceneAnchor deprecated function updated to the new ones

### Fixes
Fix Photon Fusion EditorGUI broken: NetworkProjectConfig or PhotonAppSettings on 2022.3.23

## 04/01/2024
### Update
Update colocation package to latest release on github https://github.com/oculus-samples/Unity-LocalMultiplayerMR/tree/main/colocation-package
Update to Sdks 63.0.0
Update to Avatar UPM package 24.1.1

### Fixes
Fix remote navigation in rooms with alcoves, nooks or hallways.
