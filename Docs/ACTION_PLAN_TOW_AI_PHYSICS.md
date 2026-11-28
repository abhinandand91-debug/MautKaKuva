# Action Plan: Tow Mechanic, Realistic AI, Car Physics, Controls

Status: plan only, no code written yet. Camera cinematic work is written but not yet built or play-tested.

## What the code does today (why these changes are needed)

| Area | Today | Problem |
|---|---|---|
| Frozen cars | `CarPhase.Frozen`. Cars shove them with `CollisionSystem` (`LastPusherId`). `PadSystem` kills a Frozen car that sits inside a pad. | Pushing a heavy frozen car to a pad is clumsy. No rescue/tow fantasy. |
| Movement | `MovementSystem`: speed moves toward target speed, heading turns at a fixed rate. Position = forward * speed. | No sideways velocity, so the car feels like it is on rails. No drift, no weight. Wall hit just halves speed. |
| Collisions | Positional separation only (`Separate`). | No impulse, no knockback, no spin. Hits feel dead. |
| Enemy AI | `EnemyAiInputSource`: nearest target, aims exactly, full throttle, per-tick random noise. | Looks robotic and relentless. Everyone rams at once. No avoidance, no pauses, no stuck recovery. |
| Controls | Tank style (stick X = steer, stick Y = throttle). Floating stick, shaping, haptics done. | Hard to drive one-handed. No assists. |

## Decisions needed from you (recommended answer first)

1. **Attach**: automatic on contact (recommended) or a button press?
2. **Freeze timer while towed**: DECIDED by you: it keeps running. The tower must reach a pad before it ends, otherwise the car wakes up, the rope breaks and it fights back.
3. **Who can tow**: any car that froze a hostile car (player tows enemies, enemies tow the player) (recommended), or only the player?
4. **Drop**: auto-release when the tower enters a hazard pad (recommended), or the player must release?
5. **Steering model**: keep tank style, or add direction style (stick points where the car should go)? Needs the camera mode choice (fixed or rotating).

## Order of work and why

Physics first, because the tow rope and the AI both sit on top of the movement model.
Then tow, then AI (it needs tow behaviour), then controls tuning.

### Phase 1: Car physics (simulation + feel)

Goal: cars have weight, grip and momentum. Still pure C#, deterministic, fixed step.

1. Add a velocity vector to `CarState` (keep `Speed` as the forward component for existing systems).
2. New `CarDynamics` (pure class) used by `MovementSystem`:
   - Throttle adds force along heading. Drag slows the car. Braking (throttle opposite to motion) is stronger than reverse.
   - Lateral grip: sideways velocity decays at a `grip` rate. Low grip means drift.
   - Steering rate depends on speed (tight when slow, stable when fast).
3. Extend `CarTuningData`: mass, grip, drag, brake force, steer curve, wall bounce. Make presets (light, medium, heavy).
4. Collision impulse in `CollisionSystem`: knockback from relative velocity and mass, small spin. Wall: slide and bounce instead of halving speed.
5. Presentation: body roll and pitch from lateral and forward acceleration in `CarView`, tyre smoke or skid trail when sliding.
6. Tests: top speed reached, stopping distance, no wall tunnelling at high speed, same seed gives same result, heavy car pushes light car.

Done when: EditMode tests pass, existing 35+ tests still pass, and a 3-minute play session feels weighty, not floaty.

### Phase 2: Tow mechanic

Goal: the car that froze an enemy hooks it and drags it to a hazard pad.

1. State: `TowedById` on the frozen car, `TowingId` on the tower. New `CarPhase.Towed` (or a flag) so other systems can see it.
2. New `TowSystem` (runs after Collision, before Pad):
   - Attach: a Normal hostile car touches a Frozen car for a short hold time (0.3 s). Cooldown after a drop.
   - Follow: the towed car is pulled to a hitch point behind the tower with a rope constraint (max length ~2.2 units, spring pull). Heading follows the rope direction.
   - Tower penalty: 25 percent slower, wider turns (mass of towed car added).
   - Time limit: the existing freeze timer keeps running while towed. When it ends, the car escapes (`FreezeSystem.Escape`, heals as today), the rope releases and its controls come back.
   - Detach: tower destroyed or frozen, tower takes a big hit (drops the car), or the tower enters a hazard pad (auto drop).
   - Drop on pad: set `LastPusherId` to the tower so the kill is credited, then `PadSystem` handles the hazard kill delay unchanged.
3. Events: `TowStarted`, `TowEnded`, `TowDropped` in `MatchEvents`. Rules and haptics subscribe.
4. Presentation: a freeze countdown ring above the frozen car, the rope turns red in the last seconds, `TowRopeView` (LineRenderer between hitch points), attach clunk (haptic + camera shake), HUD arrow pointing to the nearest hazard pad while towing.
5. Balance: tune `FreezeDuration` against pad distance and tow speed so a tow is possible but tense. Check arena layouts so a path exists.
6. Level data: the hazard pad needs a clear drop radius. Check the arena layouts so a tow path exists.
6. Tests: attach, follow distance, auto drop on pad credits the tower, tower death releases, timer keeps running while towed, escape releases the rope and restores control, drop on a pad before the timer ends kills.

Done when: a scripted headless match shows freeze, attach, drive to pad, kill credited.

### Phase 3: Realistic enemy AI

Goal: enemies chase believably, attack in bursts, and can tow.

1. `AiProfileData` ScriptableObject per enemy type: aggression, courage, reaction time, aim error, patience, preferred attack range. Add a column to the level CSV later.
2. Replace the single chase with a small state machine (one class per state, each small):
   - **Patrol / Wander**: move around the arena when no target is close.
   - **Approach**: pursue with lead (aim at predicted position, not the current one).
   - **Attack**: commit to a ram or fire burst, then **Disengage** and circle for a moment.
   - **Retreat**: low health, back off and recover.
   - **Recover**: stuck or against a wall, reverse and turn out.
   - **Tow**: go to the frozen car, attach, drive to the nearest hazard pad, drop.
3. Realism rules:
   - Reaction delay (0.15 to 0.4 s) before changing targets or steering.
   - Smooth steering (no per-tick random noise). Slow wobble instead.
   - Attack tokens: at most 2 enemies attack the player at once, others orbit.
   - Wall and pad-edge avoidance, separation between enemies.
   - Target choice by distance, threat and some memory, not only nearest.
4. Metrics tests (headless, seeded): time to first contact, hits per minute, time stuck, max simultaneous attackers.

Done when: replaying 20 seeded matches shows no stuck cars, attackers capped, and enemies tow frozen cars to pads.

### Phase 4: Controls

Goal: easy one-thumb driving and a feel that matches the new physics.

1. Re-tune `ControlSettings` against the new physics (dead zone, curve, smoothing).
2. Steering assist: auto-straighten, counter-steer when sliding, mild wall avoidance. Toggle in settings.
3. Optional direction-style steering (stick = desired heading) with auto throttle. Depends on decision 5.
4. Aim assist for projectile and fire weapons (small angle snap toward the nearest hostile).
5. Tow controls: hint when a frozen car is in reach, optional release button if decision 4 says so.
6. Left-handed layout and a small settings screen (sensitivity, assists, haptics).
7. PS5 / Xbox: install the Input System package, add `InputSystemGamepadSource`, rumble through `IHapticDevice` (see `Docs/ARCHITECTURE.md`).

### Phase 5: Camera and polish (already started)

1. Finish verifying the camera feel layer (speed kick, look-ahead, shake, hit-stop) on device.
2. Tow camera: zoom out a little while towing, quick focus pull on attach and on drop.
3. Post-processing only after you choose Built-in + Post Processing v2 or URP.

## Rough effort

| Phase | Size |
|---|---|
| 1 Physics | Large (about 2 to 3 sessions) |
| 2 Tow | Medium (about 2 sessions) |
| 3 AI | Large (about 2 to 3 sessions) |
| 4 Controls | Medium (about 2 sessions) |
| 5 Camera polish | Small to medium |

## Risks

* Physics changes ripple into AI, weapons and level balance. Keep old tuning values as the first preset so nothing changes until you tune it.
* Rope constraints can jitter. Solve in the simulation with a fixed step, not in the view.
* Tests only prove logic. Feel needs a play session on a phone after each phase. Plan one APK per phase.

## Blocked right now

The Unity Editor is open on the project, which stops batch builds and tests. Close it before the next build.
