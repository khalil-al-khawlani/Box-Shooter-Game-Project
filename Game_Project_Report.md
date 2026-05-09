# "Box Shooter" - Game Project Report

## 1. Vision, Scope, and Goal of the Game
**Vision:**  
To deliver a fun, fast-paced shooting experience that heavily relies on player accuracy and quick reflexes. The game challenges players to test their targeting skills against both static and moving objects within a time limit.

**Scope:**  
The project encompasses the development of a lightweight, 3D arcade-style game built in Unity. The scope includes multiple progressive levels of increasing difficulty, a functional scoring system, a countdown timer to add pressure, and dynamic target behaviors. 

**Goal:**  
The primary goal is to provide an engaging and interactive experience for players while successfully meeting all academic requirements. This includes building a technically sound and visually cohesive game that is fully playable on a PC platform.

---

## 2. Team Roles, Participations, and Contributions
This project was successfully designed and developed through the collaborative efforts of our 4-member team. The responsibilities were distributed as follows:

*Note: Please update this section with actual student names and IDs prior to submission.*
- **Student 1 (Project Manager & Lead Programmer):** Responsible for writing core mechanics, including the `GameManager.cs` script, handling game states (Win/Loss), and overseeing the project's overall logic.
- **Student 2 (Level Designer):** Tasked with designing the game scenes (Level 1, Level 2, etc.), structuring the environment, and strategically placing targets to ensure a smooth difficulty curve.
- **Student 3 (UI/UX Designer):** Focused on designing the user interface, including the main menu, in-game HUD (Score and Timer displays), and post-game screens (Game Over and Level Complete).
- **Student 4 (QA Tester & Audio Engineer):** Responsible for playing through the game to identify and log bugs, ensuring smooth scene transitions, and integrating audio effects (shooting sounds and background music).

---

## 3. Key Requirements Summary
- **Design:** The game features simplistic but effective 3D levels, smooth first-person camera movement, and responsive targets that react to player projectiles.
- **Technology:** Developed using the Unity 2022.1.24f1 Game Engine. The game logic is programmed in C#, and the UI is built using Unity's native UI system. 
- **People:** A dedicated group of 4 students, collaborating across programming, design, audio integration, and quality assurance to deliver a complete product.

---

## 4. High Concept Document
"Box Shooter" is an arcade-style, first-person shooter where the player must destroy a series of box targets to accumulate the highest possible score before time runs out. The game demands quick thinking and precision—destroying specific targets not only boosts the player's score but also grants valuable extra time. Time is the ultimate enemy, and only the fastest shooters will survive to the next level.

---

## 5. Description of Core Gameplay
The core gameplay loop is built around a few focused mechanics:
- **Shooting Mechanics:** Using the `Shooter.cs` script, players fire projectiles using the mouse button or spacebar. The camera follows the mouse for aiming.
- **Target Interaction:** When a projectile collides with a target (`TargetBehavior.cs`), the target is destroyed, triggering a visual explosion effect.
- **Progression & Failure:** Destroying targets updates the `GameManager`, instantly increasing the player's score and occasionally adding bonus time. If the timer reaches zero, the player loses (Game Over). If the player reaches the required score threshold, they beat the level and unlock the next stage.

---

## 6. Internal Economy
The internal economy of the game is highly streamlined and relies on two primary resources:
- **Score (Points):** The primary currency indicating player performance. It dictates whether the player has earned the right to progress to the next level.
- **Time:** The most critical, depleting resource. Players start with a base time limit but can "earn" more time by successfully hitting specific targets, allowing them to stay in the game longer and generate a higher score.

---

## 7. Art Design (Visual and Audio)
- **Visual Design:** The game intentionally utilizes a minimalistic, retro-arcade aesthetic using basic 3D primitives (cubes, spheres). This clean visual style prevents visual clutter, allowing the player to focus entirely on gameplay. Visual feedback is provided through particle explosions whenever a target is hit.
- **Audio Design:** Sound plays a crucial role in the game's feedback loop. A distinct sound effect (`shootSFX`) is played whenever a projectile is fired. Furthermore, the pitch of the background music dynamically drops (`musicAudioSource.pitch = 0.5f`) during the Game Over or Level Complete screens to create a dramatic sense of conclusion.

---

## 8. Description of User Interface Design
The User Interface (UI) is designed specifically for PC monitors, ensuring clarity and ease of reading during fast-paced action:
- **In-Game HUD:** The current Score and Remaining Time are permanently anchored to the screen, providing real-time feedback without obstructing the crosshair or targets.
- **End-Game Screens:** Upon winning or losing, bold, centralized text (e.g., "GAME OVER" or "LEVEL COMPLETE") appears. Interactive buttons such as "Play Again" or "Next Level" are activated, allowing seamless navigation without needing to restart the application.

---

## 9. Detail of the Technical Design
The project follows a modular, component-based architecture using Unity's `MonoBehaviour` system:
- **GameManager:** Acts as a centralized Singleton-like structure (`public static GameManager gm`). It globally manages the score, timer, win/loss conditions, and UI updates, making it easily accessible to all other scripts.
- **Movement & Physics:** The game heavily relies on Unity's Physics engine. Targets utilize custom scripts (`TargetMover.cs`, `Rotate.cs`) to generate dynamic, unpredictable movement patterns. Projectiles are instantiated dynamically with `Rigidbody` components, and force (`AddForce`) is applied for realistic trajectory calculation.
- **Collision Detection:** Handled via `OnCollisionEnter`, ensuring that target destruction and score updates only trigger upon valid physical impacts between the projectile and the target colliders.

---

## 10. GAMEPLAY
The overall gameplay delivers a classic "Arcade" feel. In each level, the player is dropped into an arena filled with targets. They must immediately begin scanning the environment and shooting. The difficulty curve relies on the pressure of the countdown timer versus the increasing complexity of target movements. As players progress through the levels, they must balance raw shooting speed with precise accuracy to avoid wasting precious time. 

---

## 11. Summary
The "Box Shooter" project serves as a highly successful proof-of-concept for a 3D target-shooting game. It successfully integrates all fundamental pillars of game development: interactive programming, resource management (time and score), level design, and audio-visual feedback. The game establishes a robust technical foundation that is fully capable of being expanded in the future with new weapons, complex enemy AI, or an in-game store. It thoroughly fulfills the requirements of the academic assignment while remaining genuinely fun to play.
