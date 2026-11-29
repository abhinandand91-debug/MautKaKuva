# Design: Loading Screen, Mode Select, Car Football

## Decisions made (change any of these)
* **2D ground football**, top-down simulation like the rest of the game. No jumping or aerials. Rocket League feel comes from boost, big ball hits, kickoff, ball cam and fast resets.
* **Same circular arena**, two goal mouths at opposite ends (north and south). The ball bounces off the round wall.
* **2 vs 2 by default** (you plus an AI teammate against two AI). 1v1 and 3v3 are data settings.
* **Match:** 3 minutes, golden goal overtime, kickoff countdown, goal celebration.
* **Boost meter** (0 to 100), refilled by pads around the arena. Slot 0 is Boost. Slot 1 is a short dash.
* Pure C# simulation, same pattern as Well of Death, so it stays multiplayer ready.

## Flow
```
Boot scene: Loading screen (logo, progress bar, tips)
  -> Main scene: Mode Select
       -> Well of Death: Loadout -> Playing -> Result (unchanged)
       -> Car Football:  Setup   -> Playing -> Result
```
`GameMode` (enum) is stored in `GameSession`. Each mode has its own states, simulation builder, HUD root and result text.

## Loading screen
* `Boot` scene with logo ("MAUT KA KUVA"), a hazard-stripe progress bar, rotating tips, version text.
* `BootLoader` loads the main scene asynchronously, keeps the screen for at least 2.5 s, smooths the bar, fades out.
* All art is drawn in code (same style as the HUD).

## Mode select
* Two large cards: **WELL OF DEATH** and **CAR FOOTBALL**, each with a drawn emblem, a one line description, and a PLAY button.
* Settings button (reuses the settings panel). Back to mode select from every result screen.
* Cards animate on enter (slide and fade).

## Football simulation (`Runtime/Simulation/Football`)
| Piece | Job |
|---|---|
| `BallState` | Position, velocity, radius, mass. |
| `FootballContext` data on `MatchContext` | Ball, score per team, match clock, phase (Countdown, Playing, GoalPause, Overtime, Ended), team of each car. |
| `FootballData` (ScriptableObject) | Team size, match seconds, ball radius and drag, bounce, goal width, boost numbers. |
| `BallSystem` | Moves the ball, drag, round wall bounce. |
| `CarBallSystem` | Impulse from car velocity and mass, plus a small kick bonus when boosting. |
| `GoalSystem` | Detects the ball passing a goal mouth, scores, starts the goal pause. |
| `KickoffSystem` | Resets cars and ball, runs the 3-2-1 countdown, freezes input. |
| `FootballRulesSystem` | Clock, overtime, winner. |
| `BoostSystem` | Boost meter use and pad pickups. |
| `FootballAiInputSource` | Roles: Striker (line up behind the ball and shoot), Defender (stay between ball and own goal), Boost run when low. Reuses `AiSteering`. |

Reused as is: `CarDynamics`, `CollisionSystem` (car vs car without damage), input pipeline, camera rig, haptics, settings, preferences.

## Football presentation
* `BallView` (textured sphere with roll), goal frames and nets with team colours at the wall gaps, field markings (centre circle, goal boxes), boost pads.
* HUD: team score pills with clock, boost meter ring, kickoff countdown, "GOAL!" banner.
* Camera: **ball cam** profile (behind the car, looking toward the ball), plus the existing profiles.
* Feedback: goal shake, hit-stop on a goal, ball hit sparks and haptics, camera punch on a strong shot.

## Order of work
1. Loading screen and mode select (UI and flow).
2. Football simulation with tests.
3. Football views, HUD, camera, AI.
4. Screenshots, tests, APK.
