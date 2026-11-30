# Projectile collision design (30 Nov 2026)

## Previous approach and its limits
`ProjectileSystem` moved a projectile by `Speed * dt` and then tested only its end position against each car's hull (`HullGeometry.DistanceToPoint <= Radius`).
It also skipped the hit test entirely on the tick the projectile ran out of range (range check came first). Limits:
- a shot could jump over a car between two positions (tunnelling) if the step exceeded the hull size;
- a car crossing the shot's path during the tick was ignored unless it ended up overlapping the end point;
- the first car in list order that overlapped the end point was hit, not the nearest along the path.
Current weapon data kept this safe (fastest shot 34 u/s, 0.68 per tick, smallest hull radius 0.95), but it was one tuning change away from failing.

## Lifecycle (unchanged outside the hit test)
1. `WeaponSystem` creates the projectile at the turret muzzle with `Forward(Heading + TurretYaw)` (see `DETERMINISTIC_TURRET_SYSTEM.md`).
2. `ProjectileSystem.Tick` runs after `MovementSystem` and `CollisionSystem`, so car positions are already updated.
3. `Advance` (unchanged): `PreviousPosition = Position; Position += Direction * Speed * dt; RangeLeft -= Speed * dt`.
4. Swept hit test (new) -> hit filtering (unchanged `CanBeHit`) -> `ApplyHit` (freeze or damage, unchanged) -> `Remove`.
5. If nothing was hit: expiry/arena check (unchanged). `CleanupSystem` later removes dead projectiles.
Coordinates: world XY plane, heading 0 = +Y, clockwise positive. Hull = capsule: segment `Position +/- Forward(Heading) * HalfSegment`, radius `Radius`.

## Swept collision mathematics
Within one tick both bodies move linearly over the same interval. Let the projectile go `S0 -> S0 + travel`, and the car go `C0 -> C1`
(`PreviousPosition -> Position`). For `t` in [0,1] (fraction of the projectile's valid segment, which covers fraction `f` of the tick):
`rel(t) = (S0 - C0) + t * (travel - f * (C1 - C0))`.
This is a single moving point against a fixed capsule centred at the origin, so the car's own motion is removed (no radius inflation).
Rotate `rel` into the car's frame (axis = forward, side = perpendicular), then the first contact time is the minimum of:
1. segment against the rectangle `|u| <= HalfSegment, |v| <= Radius` (slab clipping on both axes, inclusive bounds);
2. segment against the front circle centre `(+HalfSegment, 0)`, radius `Radius`;
3. segment against the rear circle centre `(-HalfSegment, 0)`, radius `Radius`.
Circle entry solves `|p0 + d t - c|^2 = r^2` and takes the smaller root; a start already inside returns `t = 0`.
Zero movement is safe: a zero-length relative movement degenerates to the inside-or-not test (`a < 1e-6` skip; slab with `|d| < 1e-6` tests containment).
The capsule orientation is the car's heading at the end of the tick (heading changes within one tick are small; see limitations).

## How tunnelling is prevented
Contact is found anywhere along the segment, not at its end, so a shot cannot jump over a hull however large the step.
Relative motion makes it equally correct when the car moves across the shot's path. No radius inflation, no sub-stepping.

## Range and expiry
`Advance` is unchanged, so range exhaustion and arena exit happen on exactly the same ticks as before.
The hit test only uses the valid part of the step: `reach = clamp(rangeBefore, 0, step)`, so a car beyond the weapon's range cannot be hit
even if it lies inside the full step. Hit has priority over expiry on the same tick (before, expiry came first and swallowed the hit).
The arena test remains `Position.magnitude > ArenaRadius`. Arena and `ArenaBounds` are both origin-centred in the current configuration
(`GameConfig` has no centre offset), so no change was made; add a centre to `GameConfig` and both checks together if an off-centre arena is ever needed.

## Collision ordering and tie-breaking
All cars are evaluated; the winner has the smallest contact time `t`. Times closer than `1e-5` count as equal and the lower car `Id` wins.
The result depends only on `(t, Id)`, never on list order, dictionary order or insertion order (tested with reversed lists).
Only the first hit is resolved; the projectile is then removed (no weapon pierces). The projectile's `Position` is set to the contact point.

## Hit rules (unchanged)
`CanBeHit`: car alive, not the owner, `Phase == Normal`, hostile to the owner's team. Freeze projectiles freeze with no damage;
others call `DamageApplier.Apply`. Weapon speed, damage, range, cooldown and ammo were not touched.

## Performance
Per projectile per tick: one pass over the car list with a handful of multiplies, two square roots at most per candidate
(only when the segment reaches a circle), no allocation, no LINQ, no Unity physics. Spatial partitioning is not needed at the current
car count (at most about 10 cars).

## Remaining limitations
- Capsule orientation uses the end-of-tick heading; a car spinning very fast could mis-place the hull by a few degrees within one tick.
- Cars pushed by `CollisionSystem` or towed in the same tick contribute their whole `PreviousPosition -> Position` displacement as motion.
- Projectiles still hit only cars (no obstacles exist in the simulation).
- Bombs and flames use their own checks and were not changed.
