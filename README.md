# Project ORBIT

A 3D rhythm-adventure game prototype built with Unity for PC.

## Core concept
Two colored spheres orbit one another while traveling along rhythm-based paths made from tiles. The long-term goal is to combine rhythm stages with a 3D world to explore.

## Current prototype milestone
- Set up a Unity 3D scene.
- Create a red and a blue sphere.
- Make the pair orbit around a shared center.
- Expose orbit radius and speed so they can be tuned in the Inspector.

## Unity setup
1. Create a Unity **Universal 3D** project named `Project ORBIT`.
2. Copy the `Assets/ProjectORBIT` folder from this repository into the Unity project's `Assets` folder.
3. In the scene, create an empty GameObject named `OrbitPair`.
4. Add the `OrbitPairController` component to it.
5. Create two sphere objects, assign them to the Red Sphere and Blue Sphere fields, and press Play.

## Repository layout
- `Assets/ProjectORBIT/Scripts/Core/` — core gameplay prototype scripts.

Generated Unity folders such as `Library`, `Temp`, and `Build` should not be committed.
