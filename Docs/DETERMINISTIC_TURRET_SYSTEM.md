# Deterministic turret system (30 Nov 2026)

Supersedes the proposal in `TURRET_MUZZLE_DESIGN.md` and the "turret versus shot" table in `WEAPON_FIRING_AUDIT.md`.

## Simulation update order
`InputSystem` -> (gate systems) -> `CarTimerSystem` -> **`TurretSystem`** -> `WeaponSystem` -> `FlameSystem` -> `MovementSystem` -> ...
`TurretSystem` runs after input (so it sees this tick's aim intent) and before `WeaponSystem` (so a shot uses the turret yaw of the same tick).
Added to the Well of Death, Team Battle and Vehicle Lab builders. A test checks the order in every builder. Football has no weapons and no turret.

## State
- `CarState.TurretYaw`: degrees relative to the vehicle heading (0 = straight ahead, positive = clockwise, same convention as `Heading`).
- `CarState.PreviousTurretYaw`: value before the last tick, for presentation interpolation.
- Initial value 0. `PlayerLifeSystem.Respawn` resets both. Cars are created fresh each match, so a restart starts at 0.
- There is no snapshot or serialization code in the project yet, so none was changed. When network snapshots arrive, add one float (`TurretYaw`) per car.
- Per-vehicle data in `CarTuningData` (defaults keep old behaviour): `TurretRotationSpeed` 420 deg/s, `TurretSmoothingTime` 0.08 s,
  `TurretMaxAngle` 55 deg, `TurretMountOffset` (0,0), `TurretMuzzleDistance` 0 (0 = `Radius + HalfSegment + 0.4`).

## Shared limits (update 04B)
`Simulation/AimRules` is the one home for `AcquireRange` (40), `DropRange` (55) and `MaxAimAngle` (55). `TargetLock` aliases them.
`TurretSystem` rejects any target farther than `DropRange` from the car (inclusive boundary), so a stale or wrong target id from AI or any input
source cannot keep the turret tracking; the turret then returns to idle. The 40-unit acquisition range stays a `TargetLock` decision.
The per-vehicle angle limit is `CarTuningData.TurretMaxAngle`, used only by the simulation. `TurretMount.SetYaw` applies the simulated yaw
as given and has no limit of its own, so presentation cannot disagree with the simulation.

## Aim intent contract
`CarInput.HasAim` + `CarInput.AimTargetId` express where the turret should point. It is separate from `Slot0/Slot1` (Fire).
- Player: `PlayerInputSource` copies the `TargetLock` target id into the input. A lock alone never fires.
- AI: any bot can set the same two fields. The current AI does not, so bots keep their straight-ahead shots.
- The simulation never reads `TargetLock`, `MatchPresenter` or any presentation object.
- A missing, dead, frozen, doomed, friendly or self target counts as "no valid aim" and the turret returns to idle (yaw 0).

## Turret rotation
`TurretSystem.GoalYaw`: no valid target -> 0. Otherwise the goal yaw is the bearing, relative to the heading, from the muzzle to the lead point
`target.Position + target.Velocity * (distance / projectileSpeed) * 0.8` (lead fraction 0.8, speed of the car's first projectile/freeze weapon).
The 55 degree limit is checked from the muzzle at yaw 0 (the old nose point); beyond it the goal is straight ahead (unchanged gameplay rule).
Inside it, three fixed refinement steps re-aim from the rotated muzzle so the barrel line passes through the lead point.
`TurretMath.StepYaw` moves the current yaw toward the goal along the shortest path (`Mathf.DeltaAngle`), with exponential smoothing,
capped at `TurretRotationSpeed * dt`. Invalid or non-positive `dt` leaves the yaw unchanged. The vehicle heading is never modified.

## Muzzle and projectile (one orientation)
`TurretGeometry`: `Direction = Forward(Heading + TurretYaw)`; `Muzzle = MountPoint + Direction * MuzzleReach`.
`WeaponSystem.SpawnProjectile` uses exactly these two values, so origin and direction always share the same yaw.
At yaw 0 they equal the old formula, so bots and untargeted shots are unchanged. Speed, damage, range, cooldown and ammo are untouched.

## Presentation
`CarView.Render(alpha)` lerps `PreviousTurretYaw -> TurretYaw` and calls `TurretMount.SetYaw` (clamped to its configured maximum angle).
`MatchPresenter` no longer computes any turret goal. Presentation never writes simulation state. `TurretMount.Step` (visual smoothing)
is kept for prefab tooling and tests but is not used in play.
A prefab muzzle child, if added later, should sit on the barrel line at distance `MuzzleReach` from the mount so it matches the simulated muzzle.

## Determinism and performance
Only `Mathf`/`Vector2` value math, simulation `dt`, no random numbers, no Unity time, `Transform` or `Quaternion` in the simulation files.
`TurretSystem` allocates nothing per tick (plain loops, no LINQ or closures). A test replays identical inputs and requires identical yaw sequences.

## Limitations
- Lead speed uses the first projectile weapon; a car with two different projectile weapons leads for the first only.
- Beyond 55 degrees the turret snaps its goal back to straight ahead (smoothly, at the rotation speed) because shots there were always straight.
- Bots do not aim yet; giving them aim intent is a separate AI task.
- A shot now follows the actual barrel angle, so while the turret is still turning the shot is slightly behind the ideal line (at most one tick of 8.4 degrees at full speed).
- No snapshot or network serialization exists yet.
