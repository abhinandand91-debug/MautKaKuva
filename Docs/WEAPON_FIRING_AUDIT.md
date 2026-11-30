# Weapon firing audit (30 Nov 2026)

## Firing flow (player)
1. `PlayerInputSource.Read` -> `CarInput`: `Slot0/Slot1` from the Fire and weapon buttons, `HasAim/AimTargetId` from `TargetLock`.
2. `InputSystem` copies it to `car.Input`. Gate systems (football/team battle) can zero it.
3. `WeaponSystem.Tick` -> `TickCar`: skips dead cars, ticks cooldowns, and only for `Phase == Normal` calls `UseHeldSlots`.
4. `Activate` -> `TryFire` (Projectile/Freeze): needs cooldown not running and `AmmoLeft > 0`; spends one ammo, starts
   `FireInterval`, calls `SpawnProjectile`.
5. `SpawnProjectile`: origin = `Position + Forward(Heading) * (Radius + HalfSegment + 0.4)`.
   Direction = forward, or (when `HasAim`) the lead-corrected direction from the origin to the target
   (`target.Position + target.Velocity * flightTime * 0.8`), accepted only if within 55 degrees of forward.
6. `ProjectileSystem.Tick`: moves `Speed * dt`, reduces `RangeLeft`; removed when range is spent, outside the arena, or on a hit.
   A hit needs a living, `Phase == Normal`, non-owner, hostile car within `Radius` of the hull capsule.
   Freeze shots call `CarFreezer.Freeze` (no damage); others call `DamageApplier.Apply` (damage x attacker DamageScale x target DamageTakenScale,
   blocked by shield/invulnerability).
7. `CleanupSystem` removes dead projectiles from the context; `MatchPresenter` removes their views on `ProjectileRemoved`.

Bots use the same steps with `HasAim = false`, so they always fire straight ahead.

## Defect fixed
`WeaponSystem.AimDirection` accepted frozen and doomed targets and self-targets. A stale or hostile lock on a frozen car could still bend the shot, which
contradicts `TargetLock` and `ProjectileSystem.CanBeHit`. It now falls back to forward unless the target exists, is not the shooter, is alive,
is `Phase.Normal` and is hostile. Bot behaviour is unchanged (bots never set `HasAim`).

## Visual turret versus simulated shot (exact difference, not changed)
| | Visual turret (`TurretMount`) | Simulated shot (`WeaponSystem`) |
|---|---|---|
| Pivot / origin | Gun object on the roof (prefab gun height) | Car centre + forward * (Radius + HalfSegment + 0.4) on the ground plane |
| Reference point | Angle from the car centre to the target's current position | Direction from the nose point to the lead-corrected position (lead fraction 0.8) |
| Over-limit target (> 55 degrees) | Turns to the 55 degree stop and stays there | Falls back to straight ahead (not clamped to 55) |
| Speed | Limited to 420 degrees per second | Instant (no turret state in the simulation) |
| Rotates origin | No effect on where shots start | Origin never follows the turret |
The limit value (55) is duplicated in `WeaponSystem.MaxAimAngle` and `TargetLock.MaxAimAngle`. Both were left unchanged.
The full fix is the deterministic `TurretSystem`/`CarState.TurretYaw` design in `TURRET_MUZZLE_DESIGN.md`.

## Tunnelling check
Projectiles are tested at their end-of-step position only (no swept test). Fastest shot is 34 u/s; fixed step is 0.02 s, so a shot moves 0.68 per tick.
The smallest vehicle radius is 0.95 (Tuk-Tuk), so a shot cannot skip a car at current data, and the hit radius is the hull capsule.
Two ways this could break: a fixed timestep of about 0.05 s or longer, or a projectile speed above about 47 u/s. A guard test fails first if either happens.
Proposed separate fix if needed: a swept segment test between `PreviousPosition` and `Position` against the hull capsule.

## Remaining limitations
- No weapon switching exists (fixed slots), so nothing can fire a "previous weapon".
- Shot origin and direction use the car heading, not the turret (see table).
- Muzzle flash and projectile view start at the simulated origin.


> Update (30 Nov 2026): the tunnelling concern above is resolved by swept collision. See `PROJECTILE_COLLISION_DESIGN.md`.
