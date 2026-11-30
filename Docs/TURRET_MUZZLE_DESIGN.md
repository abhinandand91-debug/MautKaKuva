# Turret and muzzle alignment: current state and proposed design (30 Nov 2026)

## Current state
- `WeaponSystem.SpawnProjectile` (simulation) builds the shot from the car's heading:
  origin = `car.Position + Forward(car.Heading) * (Radius + HalfSegment + 0.4)`.
  Direction = forward, or, when `CarInput.HasAim` is set, the lead-corrected direction to the locked target,
  limited to 55 degrees from the heading (`MaxAimAngle`).
- `TurretMount` (presentation) rotates the gun pivot toward the same locked target, with the same 55 degree
  limit, so the visible turret and the shot direction agree for the player's car.
- `TurretMount.Muzzle` is exposed but empty and unused. The shot origin does not follow the turret.
- Bots have no turret visual and shoot forward (no lock input), which is unchanged.

## Known limitations today
1. Shot origin is the car's front, not the rotated turret's muzzle. With the turret turned far to one side the
   projectile appears from the nose while the barrel points elsewhere.
2. Turret yaw is a presentation value only. The simulation does not know the turret's actual angle, so a shot
   fired while the turret is still turning uses the ideal direction, not the barrel's current direction.
3. The shot direction uses target lead; the visual turret points straight at the target (no lead).

## Proposed design (follow-up task, not implemented)
Make the turret part of the deterministic simulation, and make the presentation read it.
1. `TurretSettings` (plain data, in `CarTuningData` or `VehicleData`): max rotation speed, max angle,
   mount offset (local x, z), muzzle offset along the barrel. No Transform references.
2. `CarState.TurretYaw` (degrees, relative to heading) and a pure `TurretSystem` that steps it toward the
   locked target's bearing at the configured speed. It runs for every car, so bots can use it too.
3. `WeaponSystem` derives the shot from state only: direction = heading + `TurretYaw`,
   origin = position + rotate(mountOffset + muzzleOffset forward, heading + `TurretYaw`).
   Lead correction stays, applied to the turret goal rather than to the shot.
4. `TurretMount` displays `CarState.TurretYaw` (interpolated) and no longer decides the angle, so there is a
   single source of truth and presentation cannot drift from simulation.
5. Editor builder: read the prefab's muzzle child transform once, bake its local offset into `TurretSettings`.
   The `Muzzle` reference stays as authoring data only. The simulation never sees a Transform.
6. Tests: shot origin follows the turret yaw; deterministic across runs; bots unchanged when no lock;
   rotation speed honoured in simulation; damage, speed, range and cooldown unchanged.

Risks: changes the feel of firing while turning (a shot now leaves along the barrel's real angle), so it needs
a playtest. Network snapshots would add one float per car.
Status: implemented in DETERMINISTIC_TURRET_SYSTEM.md (30 Nov 2026).
