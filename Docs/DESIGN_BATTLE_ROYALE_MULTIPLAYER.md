# DECISIONS (29 Nov 2026) - these replace anything below that disagrees

Source of truth for numbers and rules: `Maut_Ka_Kuva_Mobile_Gameplay_Design_Pack.pdf` (v1.0). Your answers on top of it:

* **Format:** 4v4, compact fixed map, no respawn, last team standing, timed tiebreaker by squad score.
* **Frozen car cannot be shot.** Only the freeze countdown, a tow into a destruction zone, or a broken tether changes its state.
* **Hooking = attaching the tether.** It is automatic. When a hostile car enters the frozen car's capture circle, the tether attaches. No button.
* **Teammates never revive and never hook their own car.** They protect: ram the hooker, break the tether, block the route.
* **No multiplayer yet.** Teammates and the other team are all bots. The simulation stays network ready.
* **Build order:** offline Team Battle mode first (new mode, the campaign stays), then the network.

---

# Design: Well of Death as a Team Battle Royale

Status: design only. Nothing here is built yet. Written from the vision you described.

## The game in one paragraph
Many players (in teams) drop into one big arena. You fight other teams. If a car is shot enough, it **freezes** and a countdown starts. A frozen car has a **circle** around it.
* There is **no revive**. A frozen car always stays frozen until its countdown ends.
* An **enemy** who drives into the circle **hooks** it (no touching) and drags it away. If they drop it in a **danger area** before the countdown ends, the frozen car is destroyed.
* **Teammates only protect.** They fight off or ram the hooker, break the tether with hits, and block the way to the danger area. They cannot hook their own car.
* If the countdown ends, the car wakes up and fights again.

## Rules (proposed, change any of them)
| Rule | Proposal |
|---|---|
| Freeze trigger | A car freezes when its health drops under 20 percent, from any damage including long range. Same as today. |
| Countdown | 12 seconds (today 6). Visible to everyone as the ring over the car. |
| Hook circle | Radius about 4 units around the frozen car. No contact needed. |
| Hook | An enemy inside the circle for 0.5 seconds attaches a tether. Only one hooker at a time. |
| Tether | Length about 6 units, spring pulled. Breaks if the hooker is frozen, destroyed, or hit very hard. This is how teammates save the car. |
| Drag | Hooker is 25 percent slower while towing. |
| Danger area | Hooker brings the frozen car inside a hazard zone and it is destroyed after 1 second. Kill credit goes to the hooker's team. |
| Timer ends | The only way to wake up. Car wakes at 20 percent health, tether breaks, car fights again. |
| Win | Last team with a living or revivable car. Optional shrinking safe zone later. |

## What changes in the current code
| Today | New |
|---|---|
| `CarTeam` is `Player` or `Enemy` | Team ids (int) and squads. `AreHostile` compares team ids. Football already has teams. |
| Tow attaches by touching (`TowSystem`) | Zone based: `HookZoneSystem` (circle checks), reusing the rope constraint code from `TowSystem`. |
| One player, AI enemies | Many players. AI bots fill empty slots and use the same `ICarInputSource` interface. |
| Arena radius 30, about 5 cars | Large map, 16 to 30 cars. Needs spatial grid for collisions and interest management for the network. |
| Freeze counts down only | Freeze plus hook progress per frozen car. Only enemy teams can hook. |

Kept as is: pure C# `MatchSimulation`, `CarInput`, fixed step, ids not references, read only views, `MatchEvents`.

## Multiplayer approach
The simulation was built for this, so do not use object replication. Recommended:
1. **Dedicated authoritative server** runs `MatchSimulation` headless (no Unity scene) at a fixed tick (for example 30 Hz).
2. **Clients send only `CarInput`** (steer, throttle, slots) with a sequence number.
3. **Server sends snapshots** of `CarState` (position, heading, velocity, health, phase, tow ids, timers) a few times per second, delta compressed and filtered to nearby cars (interest management).
4. **Client** predicts its own car with the same `CarDynamics`, reconciles on each snapshot, and interpolates everyone else (views already render with an interpolation alpha).
5. **Transport:** Unity Transport or a small UDP library with our own message format. Hosting and matchmaking through Unity Gaming Services or another host.
6. Bots on the server keep matches full while the player count is low.

Gaps to fix first: snapshot read and write for `CarState`, no `UnityEngine.Random` inside simulation code (seed from the server), no direct reads of Unity time in systems, and a `NetworkInputSource`.

## Order of work
1. **Offline rules prototype (next).** Team ids, hook circle, tether, danger areas, teammate bots, a bigger arena with 12 to 16 cars. Tests for every rule. Play it on a phone.
2. **Network foundation.** Snapshot format, headless server, `NetworkInputSource`, 2 to 4 players on a LAN with prediction. Reuses the AfterHours lessons if wanted.
3. **Scale.** 16 to 30 players, interest management, bots, lobby and matchmaking, bandwidth budget for mobile.
4. **Live game.** Accounts, anti cheat basics, reconnect, spectate after elimination, shrinking zone, ranked.

## Open questions (need your answers before step 1)
1. Team size: solo, duos, squads of 4, or all?
2. Players per match and arena size (for example 20 players, radius 120)?
3. Is a frozen car invulnerable, or can it still be shot to death?
4. Do eliminated players spectate, or respawn?
5. Is there a shrinking safe zone like PUBG, or is the map fixed?
6. Is the freeze only from health loss, or also from a special long range weapon?
