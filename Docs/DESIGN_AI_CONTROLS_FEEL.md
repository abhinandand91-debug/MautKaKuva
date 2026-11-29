# Design: Enemy AI, Controls Polish, Game Feel

Status: design for the next three work blocks. The freeze countdown ring is already written.

## 1. Enemy AI (realistic, not relentless)

### Problems in `EnemyAiInputSource` today
* Picks the nearest target and aims exactly at it every tick. No prediction, no mistakes.
* Throttle is always high. Random steering noise is re-rolled each tick, so it jitters.
* One behaviour only: chase and ram. No rests, no retreat, no circling.
* No wall avoidance, no stuck recovery, no cooperation (everyone rams at once).
* Ignores frozen cars, so enemies never tow.

### Structure (each class does one job)
| Class | Job |
|---|---|
| `AiProfileData` (ScriptableObject) | Designer numbers: reaction time, aim error, aggression, courage, attack and rest times, preferred range, tow willingness. Two assets (Easy, Hard); the level difficulty blends them into an `AiTuning` struct. |
| `AiPerception` | Chooses the target (distance, threat, stickiness), finds frozen cars to tow, the nearest pad, wall proximity, stuck detection. |
| `AiSteering` (static) | Pure steering maths: seek a point, lead a moving target, wall avoidance, separation from friends, smoothing. |
| `AiCoordinator` | Shared by all brains. Gives attack tokens (max 2 attackers on the same target). Others orbit. |
| `IAiState` + states | `Wander`, `Approach`, `Attack`, `Disengage`, `Retreat`, `Recover`, `Tow`. Each is a small class. |
| `EnemyBrain : ICarInputSource` | Owns the state machine, reaction delay and output smoothing. |

### Behaviour rules
1. **Rhythm:** attack for a burst (1.5 to 3 s), then disengage and circle (1.2 to 2.5 s). Aggression changes the ratio, not the existence of rests.
2. **Reaction delay:** target and state decisions are sampled every 0.15 to 0.45 s. Steering output moves toward the decision at a limited rate, so there is no instant snap.
3. **Lead:** approach aims at where the target will be, not where it is.
4. **Mistakes:** aim error and slow wobble (low frequency noise), shrinking with difficulty.
5. **Retreat:** under the courage health fraction, back off and circle away for 2 to 4 s.
6. **Recover:** if it barely moved for 1.2 s while pushing the throttle, reverse and turn away from the obstacle, then resume.
7. **Weapons:** fire only when aligned and in range, with a small reaction delay. Shield when health is low or a projectile is close. Boost for a charge from a distance.
8. **Tow:** if a hostile car is frozen nearby and no ally is closer, approach it, hook it, then drive to the nearest pad. If the rope breaks, go back to Approach.
9. **Safety:** wall avoidance and separation from other enemies at all times.

### Tests
Seeded headless runs: attacker cap, no long stuck time, rhythm (attack share under 65 percent), tow delivery of a frozen player, no NaN, determinism for the same seed.

## 2. Controls polish

### Steering model
* `SteeringMode`: **Tank** (stick X steer, stick Y throttle) or **Direction** (stick points where the car should go).
* Direction mode uses the camera yaw: desired heading = camera yaw + stick angle. This works for the rotating chase camera and the fixed top-down camera.
* `SteeringAssist` (pure, tested): direction to steer and throttle, speed-sensitive steering, counter-steer when sliding, auto-straighten.
* `AimAssist` (pure, tested): when a weapon slot is held and a hostile is inside a narrow cone, nudge the steer toward it.
* `PlayerInputSource` applies mode and assists. It reads `IControlPreferences` and `ICameraYaw`.

### Preferences and settings screen
* `ControlPreferences` (PlayerPrefs): steering mode, assist level, aim assist, left-handed, haptics on and strength.
* `SettingsPanelView` opened from the loadout screen. Toggle buttons only, big touch targets.
* Left-handed layout mirrors the joystick zone, the ring rest position and the weapon buttons.

## 3. Game feel and clarity

| Feature | Notes |
|---|---|
| Frozen countdown ring | Done: world-space pie ring and seconds over every frozen car. |
| Damage numbers | Pooled floating numbers. Red when you are hit, yellow when you hit. |
| Skid marks | Trail renderers on the rear wheels, active when sliding or braking hard. |
| Cooldown rings | Radial overlay on each weapon button: cooldown, active time, empty ammo. |
| Contextual hints | One-time toasts: "Frozen! Ram it to hook it", "Reach a pad before the timer ends", "It woke up! Hit it again". Stored in PlayerPrefs. |

## Order of work
1. Verify the frozen ring (build and screenshot).
2. AI: data, perception, steering, states, coordinator, tests. Then wire into `MatchBuilder`.
3. Controls: assists and direction mode, preferences, settings panel, left-handed layout.
4. Feel: damage numbers, skid marks, cooldown rings, hints.
5. Tests, screenshots, APK.
