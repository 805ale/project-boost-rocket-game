# 🚀 Project Boost – Rocket Landing Game

A small 3D precision flying game built in **Unity** where you pilot a fragile rocket through obstacles and attempt a soft landing on a designated platform.

This project is based on the *Project Boost* section from the GameDev.tv Unity course, with my own tweaks to visuals, level design and feel.

---

## 🎮 Gameplay Overview

- Fly your rocket from **Point A** (launch pad) to **Point B** (landing pad).
- Avoid obstacles and walls – collisions will usually destroy the rocket.
- Some obstacles move using oscillating motion to create more interesting challenges.

---

## 🕹 Controls

Default keyboard controls:

- **Space** – Main thrust (rocket engines)
- **A / D** – Rotate left / right
- **Esc** – Quit application (in builds)
- **Debug Keys**:
  - **L** – Skip to next level
  - **C** – Toggle collisions on / off

You can change these by modifying the scripts in `Assets/Scripts`.

---

## 🔧 Tech Stack

- **Engine:** Unity (2020.x+ compatible)
- **Language:** C#
- **Platform:** PC / WebGL (build settings)
- **Version Control:** Git + GitHub

---

## 🗂 Project Structure (High Level)

```text
Assets/
  Materials/        # Basic materials for world & rocket
  Prefabs/          # Rocket, pads, obstacles, effects
  Scenes/           # Individual levels + main scene(s)
  Scripts/          # C# gameplay scripts
    Movement.cs
    CollisionHandler.cs
    Oscillator.cs
    QuitApplication.cs
  Audio/            # SFX for thrust, crash, success
  Particles/        # Particle systems for engine & explosions

ProjectSettings/    # Unity project configuration
Packages/           # Package manager configuration
```

## Getting Started

### 1. Requirements
- Unity 2020.x or newer  
- Git (optional)

### 2. Cloning the Repository
```bash
git clone https://github.com/805ale/project-boost-rocket-game.git
cd <project-boost-rocket-game>
```

### 3. Opening in Unity
- Open Unity Hub  
- Click **Add** and select the project folder  
- Open the project  
- Load the first scene from `Assets/Scenes/`

### 4. Playing in Editor
- Press **Play** in the Unity Editor  
- Use the default controls to fly the rocket  

### 5. Building the Game
- Go to **File → Build Settings**  
- Add scenes in the order you want  
- Choose a platform  
- Click **Build**
