# Combat feedback design (30 Nov 2026)

## Architecture
Simulation raises events; presentation turns them into effects. Gameplay never depends on any effect, sound or camera response.
```
MatchEvents (simulation, pure C#)
   |  ProjectileSpawned, ProjectileHit(outcome), CarFrozen, CarEscaped/CarRecovered, CarDestroyed, CarsCollided, DamageDealt ...
   v
CombatFeedbackRouter (dedupe + throttle)  -- fans out to sinks -->  CombatEffectsSink   pooled particle bursts
                                                                    CombatAudioSink     -> CombatAudio (voice pool, cue throttle)
                                                                    CombatHudSink       -> HitMarkerView
                                                                    CombatVehicleSink   -> CarView.FireRecoil / HitFlash
CameraImpulses (existing, extended) listens to the same events directly -> ICameraImpact (CameraRig)
```
`CombatFeedbackHub` builds the sinks once per match (Well of Death, Team Battle, Vehicle Lab), and `End()` destroys everything.
New simulation addition: `ProjectileHit(projectile, victim, ProjectileOutcome {Damaged, Frozen, Blocked})`, raised after the hit is resolved.
`DamageApplier.Apply` now returns whether damage was applied (callers that ignore it are unaffected). No damage values changed.

## Event to feedback table
| Gameplay event | Visual | Audio | Camera | UI |
|---|---|---|---|---|
| Player fires | muzzle burst at the simulated muzzle, turret recoil kick | `FireGun` / `FireFreeze` | tiny impulse (`FireTrauma` 0.015, 0.07 s cooldown) | none |
| Bot fires | muzzle burst, recoil | same cue, 55% volume | none | none |
| Confirmed damage | orange spark burst, victim flashes white for 0.09 s | `HitDamage` | existing: `DealHitTrauma` when player hits, scaled trauma when player is hit | hit marker (white X, 0.14 s) when the player hits; damage numbers (existing) |
| Blocked hit (shield, invulnerable) | small grey burst | `HitBlocked` | none | dim short marker |
| Freeze hit | cyan burst on victim | `HitFreeze` | `FreezeDealTrauma` 0.10 when the player froze it | cyan marker |
| Car frozen | existing authoritative treatment: ice tint, countdown ring, hookup circle | `FreezeOn` | only if the player froze: `FrozenSelfTrauma` 0.25, FOV punch, 0.05 s hit-stop | existing hint text |
| Freeze ends | white-cyan thaw burst | `FreezeOff` | none | none |
| Car destroyed | orange explosion burst (once per car) | `Destroy` | existing kill and death impulses and hit-stop | existing |
| Car collision | spark burst (impulse >= 2.5, 0.12 s throttle) | `Collision` | existing collision trauma | none |
| Target lock gained / lost | existing lock marker | `LockOn` / `LockLost` (quiet) | none | existing |
Invalid hits (friendly, dead, frozen, doomed, self) never produce a `ProjectileHit`, so they get no effect, no sound and no marker.

## Dedupe and throttling
- Shots are announced once per projectile id; freeze, thaw and destruction are tracked per car, so a repeated or doubly-reported event does nothing.
- Collisions are throttled in the router. Audio cues are throttled per cue (`CueThrottle`, 0.05 to 0.3 s). Camera impulses keep their existing cooldowns plus a fire cooldown.
- The router clears its state on `Begin` and unsubscribes on `End`.

## Pooling and mobile performance
- Seven fixed pools of `ParticleSystem` objects (4 to 12 each, 52 in total), created once per match and reused round-robin. No `Instantiate` or `Destroy` during combat.
- Eight `AudioSource` voices reused round-robin. Clips are created once. Particles use one shared sprite material (`Resources/CombatFxParticle.mat`), at most 32 particles per burst, lifetimes 0.1 to 0.7 s, no shadows.
- The hit marker is one small UI image; there are no full-screen effects.
- `End()` stops all particles and destroys the hub, so nothing leaks across matches. Tests check the pool and voice counts do not grow after 400 shots.

## Audio
Cues: `FireGun, FireFreeze, HitDamage, HitFreeze, HitBlocked, FreezeOn, FreezeOff, Destroy, Collision, LockOn, LockLost`.
If `Assets/_Project/Resources/CombatAudio/<CueName>.wav` (or .ogg) exists it is used; otherwise a short synthesised placeholder tone plays.
Volume and pitch vary slightly per play. Player-involved events are louder than bot events.

## Camera tuning (in `CameraFeelData`, all designer-editable)
`FireTrauma` 0.015, `FireCooldownSeconds` 0.07, `FreezeDealTrauma` 0.10, `FrozenSelfTrauma` 0.25, `FrozenSelfHitStopSeconds` 0.05.
The existing trauma budget (`MaxTrauma` 0.8) still caps stacked impulses, and all impulses decay with the existing recovery rate.

## Remaining placeholder assets
- All sounds are synthesised placeholders. Final clips are needed for the 11 cues (drop them into `Resources/CombatAudio`).
- Particles are plain circle sprites. Final muzzle flash, spark, ice and explosion textures or VFX prefabs are needed.
- Not implemented: directional damage indicator, permanent damage stages, a kill feed, wreck models, per-weapon-type sounds beyond gun and freeze.
