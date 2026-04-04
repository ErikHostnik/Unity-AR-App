# Unity AR App — Tea Time AR Experience

An augmented reality application built with **Unity** that brings a tea-time scene to life using 3D objects modeled in **Blender**. When physical reference images are placed on a table and viewed through a device camera, the corresponding 3D objects appear on top of them — and interact with each other in real time.

---

## Overview

This project was developed in two stages:

1. **3D Modeling in Blender** — Realistic tea-time objects were created with textures and materials.
2. **AR Application in Unity** — The objects were imported into Unity and used to build an augmented reality experience with marker-based tracking and interactive object logic.

---

## 3D Objects

The following objects were modeled in Blender with realistic textures:

| Object | Reference image size (mm) |
|---|---|
| Teapot | 159 × 159 |
| Tea cup with saucer | 159 × 159 |
| Tea box | 159 × 159 |
| Sugar cubes on a plate | 148 × 98 |
| Plate with biscuits | 159 × 110 |

All objects were textured to appear as realistic as possible, matching the provided reference images.

---

## AR Features

### Basic version

- Each printed reference image is tracked by the AR camera.
- The corresponding 3D object is placed on top of the marker image.
- Objects stay correctly aligned and move together with the physical image when it is moved.

### Advanced version

Objects react to the proximity of other objects, triggering a sequence of interactions:

1. **Tea box + teapot** → The tea box opens.
2. **Tea box + teapot + tea cup** → The teapot pours tea into the cup. Steam starts rising from the cup.
3. **Cup with steam + sugar plate** → Steam stops. One sugar cube disappears from the plate.
   - Repeating this step removes another sugar cube each time (no need to stop the steam again).
4. **Sweetened cup + biscuit plate** → The message **"Enjoy your tea time."** / **"Uživajte ob čaju."** appears in large text above the scene.

Text is rendered using **Unity TextMeshPro** or a custom Blender-made image.

---

## Tech Stack

- **Blender** — 3D modeling and texturing
- **Unity + AR Foundation** — AR application and marker tracking
- **Unity TextMeshPro** — In-scene text rendering

---

## Project Structure

```
Assets/
├── Animations/               # Object animations
├── Markers/                  # AR marker images
├── Prefabs/                  # 3D object prefabs
├── Scenes/                   # Unity scenes
├── Scripts/                  # C# interaction logic
├── Settings/                 # Project settings
├── TextMesh Pro/             # TMP resources
├── TutorialInfo/             # Unity tutorial assets
├── XR/                       # XR / AR configuration
├── ReferenceImageLibrary     # AR marker image library
└── InputSystem_Actions       # Input action maps
Packages/                     # Unity package dependencies
ProjectSettings/              # Unity project configuration
```

---

## Getting Started

### Requirements

- Unity **2022.3 LTS** or newer
- AR-capable Android or iOS device
- Printed reference marker images (see sizes in the table above)

### Setup

1. Clone the repository:
   ```bash
   git clone https://github.com/ErikHostnik/Unity-AR-App.git
   ```
2. Open the project in Unity Hub.
3. Open the main scene from `Assets/Scenes/`.
4. Build and deploy to your device.
5. Print the reference marker images at the specified sizes and place them on a flat surface.
6. Point the device camera at the markers to launch the AR experience.

---

## Author

**Erik Hostnik**  
Computer Science student — FERI, University of Maribor  

---

## License

This project was developed as part of a university lab assignment. Not licensed for commercial use.
