# Maut Ka Kuva: Gameplay Overview (draft, 30 Nov 2026)

## One line
Arcade car combat for mobile. Drive a customised vehicle, lock on, shoot to freeze rivals, hook and tow them into hazard pits, and win as a team. Offline now, network multiplayer later.

## Modes
| Mode | Goal | Status |
|---|---|---|
| Well of Death | Survive a circular arena. Freeze and tow rival cars into hazard pits. Levels, bosses, lives. | Playable |
| Team Battle (4v4) | Shoot to freeze, hook and tow the other squad into destruction zones. Last squad standing, timed tiebreaker on score. Bots fill all slots. | Playable |
| Car Football (2v2) | Boost, dash and drive the ball into the goal. 3 minutes, golden-goal overtime. | Playable, handling being tuned |
| Vehicle Lab | Test any vehicle, armour and weapons with live stats and dummy targets. | Playable (dev tool) |

## Core loop (Well of Death and Team Battle)
1. **Drive.** Fixed low chase camera behind the car. Left stick steers (left/right) and sets gas or brake (up/down).
2. **Lock on.** The game auto-locks the best enemy in front within 40 units (angle, distance, low health). The lock holds steady and drops if the enemy dies or leaves range. The turret tracks the target.
3. **Fire.** Pressing Fire shoots at the locked enemy, with the aim leading a moving target. Nothing fires by itself.
4. **Freeze.** Enough damage freezes a car for 10 seconds (15 in Team Battle). A frozen car cannot be shot. A ring on the ground shows its hookup area.
5. **Hook and tow.** A hostile car that drives into the ring attaches the frozen car automatically. The towed car rides behind it with no weight and no speed loss. Teammates never revive. They protect by ramming the hooker or breaking the tether.
6. **Finish.** Drag the frozen car into a hazard pit or destruction zone before the timer ends and it is destroyed. If the timer runs out, the car wakes up and fights again.

## Reading the fight
- A ground arrow in front of every moving car shows where it is turning. Cyan is yours or an ally, red is an enemy.
- Lock reticle on the target, minimap, health bar, freeze countdown over frozen cars.

## Vehicles
Street Buggy, Tuk-Tuk, Heavy SUV, Monster Truck and Super Car. Each has its own speed, acceleration, grip, steering, weight, health and weak points (the Tuk-Tuk tips over in hard corners). Tyre-slip handling, drifting, weight transfer and capsule hit boxes make collisions matter.

## Progression
- Coins from matches buy vehicles. Each vehicle has four upgrades, each up to level 5: Engine, Armor, Handling, Firepower.
- Two weapon slots: guns, melee, shields, boost, bombs, freeze.
- Garage: paint colour and stickers.

## Controls
- Touch: fixed joystick bottom-left, Fire and Boost buttons bottom-right, pause button top-right.
- Keyboard and gamepad supported. Back or Escape opens pause (resume, restart, exit to menu).

## Not built yet
- Real network multiplayer (the simulation is already deterministic and network-ready).
- Audio and music.
- HUD art pass: icon Fire and Boost buttons with cooldown arcs, HP bar at bottom centre, kill feed.
- Showroom-style 3D garage with a bottom tab bar.
- Proper Tuk-Tuk model, rockets and homing missiles, line-of-sight checks.
- Phone playtesting and balance.
