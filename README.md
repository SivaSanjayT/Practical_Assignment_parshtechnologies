# CNC Machine Safety Check Trainer

Unity Editor: 6000.7.1f1
Render pipeline: Universal Render Pipeline (URP)
Input: Unity New Input System

## Windows Build
1. Download build.zip in release section of repository
2. Play using Parsh Technologies Practical Assessment.exe 

## Open and run

1. Open the project in Unity 6000.7.1f1.
2. Open `Assets/_Project/Scenes/Workshop.unity`.
3. Press Play.

Controls: hold the right mouse button to orbit, scroll to zoom, left click to interact.

## Scripts

# Script - Purpose 
OrbitCamera.cs - Orbits and zooms the camera around the workshop
PlayerInputController.cs - Casts a ray from the pointer and sends press, hold and release to interactables
IInteractable.cs - Interface for every object the trainee can use
HelmetInteraction.cs - Moves the helmet onto the camera anchor when the step is done
WorkpieceInteraction.cs -Drags the workpiece and snaps it to the clamp snap point
GuardInteraction.cs - Slides the guard door closed with a smooth step
ValveSpinner.cs-Turns the handwheel and reports rotation progress
ProcedureData.cs-Procedure data classes and JSON validation
ProcedureController.cs-Loads procedure.json, checks the step order, counts mistakes and keeps the score
ProcedureUI.cs- Shows the HUD, instructions, warnings, valve progress and results
AudioFeedback.cs- Plays two generated tones for completed steps and invalid actions

## ValveSpinner bug fixes

Delta time was applied twice; it is applied once per frame now.
EndTurning now stops the rotation instead of restarting it.
The angle is tracked as an accumulated value on the configured axis and direction, so the 360 degree wrap no longer breaks progress.
Rotation and progress are clamped, and completion is raised once.
Reset restores the original local rotation.

## Profiler Finding 

During Play Mode profiling, I noticed a CPU spike of 52.98 ms. Most of it came from EditorLoop (44.18 ms), while PlayerLoop took 8.03 ms. Canvas updates also allocated 135.6 KB of memory in this frame.
One possible optimization is to update UI text only when its value changes to reduce unnecessary canvas rebuilds and memory allocations.

## Known limitations

Desktop mouse input only. VR controllers are not included yet.
The camera only orbits; there is no walking movement.
One procedure file, edited outside Unity procedure.JSON.

## VR adaptation
Replace PlayerInputController with a VR input layer that calls the same IInteractable methods from the trigger and grip.
Parent the helmet anchor and the HUD to the head camera
Use the handwheel pivot as the grab target for a hand-turned valve.
Put the canvas in world space in front of the player

## VR performance focus
Draw calls: turn on GPU instancing and static batching, and lower shadow resolution and cascade count for the headset.
Physics: the CNC body uses a 15k triangle mesh collider; replace it with a box collider for the static machine.
