# Flipped Normals Shader Graph — Unity URP

## Project Overview

This Unity project demonstrates the simulation of **flipped (inverted) normals** on a sphere mesh using **Shader Graph** within Unity's **Universal Render Pipeline (URP)**.

Rather than modifying the mesh geometry, the shader renders backfaces and negates the normal vectors — creating the illusion of standing **inside** a hollow sphere, like a 360-degree panoramic environment.

---

## Assignment

**Course Assignment:** Simulate Flipped Normals on an Object using ShaderGraph  
**Engine:** Unity (URP)  
**Shader Tool:** Unity Shader Graph  

---

## How It Works

1. A standard Unity sphere is scaled to **(50, 50, 50)**
2. The **Main Camera is placed at (0, 0, 0)** — the center of the sphere
3. A custom Shader Graph material is applied with:
   - **Render Face set to `Both`** — disables backface culling so the inside is visible
   - **Normal Vector → Negate → Fragment Normal** — inverts lighting normals to face inward
   - **Panoramic texture → Base Color + Emission** — wraps an image around the interior
4. A **PanoramaController.cs** script on the camera allows mouse-look navigation

---

## Scene Setup

| Object | Position | Scale |
|---|---|---|
| Sphere | (0, 0, 0) | (50, 50, 50) |
| Main Camera | (0, 0, 0) | (1, 1, 1) |
| Point Light | (0, 0, 0) | — |

---

## Shader Graph Node Structure

```
_MainTex (Texture2D)
     │
     ▼
Sample Texture 2D ──── RGBA ──→ Base Color  (Fragment)
                  └── RGBA ──→ Emission    (Fragment)

Normal Vector (Tangent)
     │
     ▼
   Negate ──────────────────→ Normal (Tangent) (Fragment)
```

**Graph Inspector Settings:**
- Surface Type: Opaque
- Render Face: **Both**

---

## Controls (Play Mode)

| Key / Input | Action |
|---|---|
| Mouse Move | Look around the panorama |
| R | Toggle auto-rotate |
| Escape | Unlock cursor |
| L | Re-lock cursor |

---

## How to Open the Project

1. Clone or download this repository
2. Open **Unity Hub**
3. Click **Add → Add project from disk**
4. Select the project folder
5. Open with **Unity 2022 LTS or newer (URP)**
6. Open the scene: `Assets/Scenes/FlippedNormalsScene.unity`
7. Press **Play**

---

## Unity Version

- **Unity 2022.3 LTS** (or newer)
- **Universal Render Pipeline (URP)**
- **Shader Graph** package

---

## Project Structure

```
Assets/
├── Scenes/
│   └── FlippedNormalsScene.unity
├── Shaders/
│   └── FlippedNormalsShader.shadergraph
├── Materials/
│   └── FlippedNormalsMaterial.mat
├── Textures/
│   └── panorama.jpg (or .png)
└── Scripts/
    └── PanoramaController.cs
```

---

## Video Demo

🎥 https://www.canva.com/design/DAHCjTAF2sA/L8k5zNjfNKm10JTgfGWOUg/watch?utm_content=DAHCjTAF2sA&utm_campaign=designshare&utm_medium=link2&utm_source=uniquelinks&utlId=h6ef6b63033


---

