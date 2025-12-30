# Valentine's Catch

![Unity](https://img.shields.io/badge/Unity-2022.3%2B-black) ![Language](https://img.shields.io/badge/Language-C%23-blue) ![Platform](https://img.shields.io/badge/Platform-Windows-lightgrey)

**Valentine's Catch** is a 2D arcade-style casual game developed in Unity. Designed as a personalized interactive experience, the game utilizes 2D physics and collision detection to create a "catcher" mechanic where the player must collect falling objects to reach a target score and unlock a custom victory state.

##  Gameplay Overview

The player controls a bucket/receptacle at the bottom of the screen. Hearts spawn from random coordinates at the top of the viewport and fall under simulated gravity. The objective is to maneuver the player to intercept these objects.

* **Goal:** Successfully collect **356** hearts.
* **Win State:** Upon reaching the target score, the game timescale pauses, and a custom UI overlay is instantiated displaying a personalized message.

##  Controls

* **Move Left:** `A` key or `Left Arrow`
* **Move Right:** `D` key or `Right Arrow`

##  Technical Features

This project demonstrates core Unity development concepts including:

* **2D Physics & Collisions:** Utilizes `Rigidbody2D` for gravity simulation and `BoxCollider2D` (Trigger) for collision events.
* **Object Spawning:** Implements a `GameManager` logic to instantiate prefabs at randomized X-coordinates with adjustable spawn rates (currently set to 0.1s for high intensity).
* **UI Management:** Uses **TextMeshPro** for crisp, real-time score updates and overlay management.
* **Script Communication:** Features modular architecture where the `Player` handles logic for scoring and UI updates, while individual prefabs handle their own destruction logic to optimize memory.

##  Project Structure

The codebase is organized into three primary C# scripts:

1.  **`PlayerMovement.cs`**: Handles input detection, horizontal velocity, screen clamping (keeping player in bounds), and score tracking.
2.  **`HeartSpawner.cs`**: Manages the instantiation timer and randomization of falling assets.
3.  **`HeartLogic.cs`**: Attached to the heart prefabs; handles collision triggers with the player and self-destruction if the object falls out of bounds (cleanup).

##  How to Run

To play the build on Windows:

1.  Download the **Build ZIP** file.
2.  **Extract (Unzip)** the entire folder.
3.  Ensure `CatchingHearts.exe` and the `CatchingHearts_Data` folder are in the same directory.
4.  Run `CatchingHearts.exe`.

##  Built With

* [Unity](https://unity.com/) - Game Engine
* [Visual Studio](https://visualstudio.microsoft.com/) - IDE
* C# - Programming Language

---
*Developed by Lisa Natterer as a standalone Valentine's Project.*
