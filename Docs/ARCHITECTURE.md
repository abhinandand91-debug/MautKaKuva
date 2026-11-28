# Maut Ka Kuva: Prototype Architecture

Unity 6000.3.10f1, Built-in render pipeline, landscape, Android first.
Rebuild all generated assets with the menu **MautKaKuva > Build Everything**.

## Layers

| Layer | Folder | Rule |
|---|---|---|
| Utils | `Runtime/Utils` | Small static helpers (math, angles, timers, pooling, tint). |
| Data | `Runtime/Data` | ScriptableObjects only. Designers edit these. No logic. |
| Simulation | `Runtime/Simulation` | Plain C#. No MonoBehaviour, no scene objects. The whole game rules live here. |
| Ai / Controls | `Runtime/Ai`, `Runtime/Controls` | Produce a `CarInput` per car per tick (`ICarInputSource`). |
| Presentation | `Runtime/Presentation` | Views that only read simulation state. They never change it. |
| UI | `Runtime/UI` | Dumb views (set text, raise events). |
| Flow | `Runtime/Flow` | State machine (Loadout, Playing, Result), match builder, composition root. |
| Persistence | `Runtime/Persistence` | `IProgressStore` behind an interface. |

## Why this is multiplayer ready

1. **Simulation is separate from Unity.** `MatchSimulation.Tick(dt)` advances a `MatchContext`.
   A server can run it headless. A client can run the same code for prediction.
2. **Input is one struct.** `CarInput` is four plain fields. `InputSystem` asks an
   `ICarInputSource` per car. Local player, AI and a future `NetworkInputSource` are interchangeable.
3. **Views are read only.** `MatchPresenter` listens to `MatchEvents` and renders `CarState`
   with interpolation. A client can feed it snapshots instead of local simulation state.
4. **Ids, not references.** Cars, projectiles and pads carry int ids. Events pass ids.
5. **Fixed step.** `PlayingState.FixedTick` calls `Tick(Time.fixedDeltaTime)`.

Next network steps: add a snapshot writer/reader for `CarState`, a `NetworkInputSource`,
and a host that owns the `MatchSimulation`. No gameplay code needs to move.

## Simulation systems (run in this order)

Input, CarTimer, Weapon, Flame, Movement, Collision, Projectile, Bomb, Pad, Freeze, PlayerLife, MatchRules, Cleanup.
Each implements `ISimulationSystem` and does one job.

## Designer workflow

* Weapons, hazards and levels are edited in `Assets/_Project/Data/Csv/*.csv` (Excel or Sheets),
  then **MautKaKuva > Data > Import CSV** updates the ScriptableObjects.
  **Export CSV** writes the assets back out.
* `GameConfig` holds every tuning number (health, freeze time, arena size, lives).
  `GameConfig.unlockEverything` is on for prototype testing; turn it off to use level unlocks.
* `CameraProfileData` assets define the three gameplay cameras.
* Catalog assets have a **Refresh** button that rescans their folder.
* `GameBootstrap` has an **Auto Assign Scene References** button.

## UI canvases

* **StaticCanvas**: frames, captions, joystick base, slot buttons, loadout and result panels. Rarely rebuilds.
* **DynamicCanvas**: health fill and text, kills, lives, joystick knob, slot status. Updated only when a value changes.

## Prototype decisions (change in the data or `MatchRulesSystem`)

* Weapon health cost is paid once at loadout.
* Enemies freeze at 20% of their max health and cannot die from damage; only pads kill them.
* A frozen car on a pad dies after the hazard kill delay (1 s). The last car that pushed it gets the kill.
* Level is won at the required player kills, or when every enemy is gone.
* Levels 26-30: enemies stop fighting each other. Siya (ally) is not implemented yet.
* Weapons in: Melee, Projectile, Boost, Fire, Shield, Freeze, Ground Bomb, Health Lock. Not in: hazard kill animations, death camera.

## Controls

Every device is a `ControlSource` (Touch, Keyboard, Gamepad). `ControlsHub` merges them,
smooths the stick (`StickSmoother`) and tracks the **active device** (`ActiveDeviceChanged`).
`TouchOverlayView` fades the touch hints when a keyboard or gamepad is being used.

* `ControlSettingsData`: dead zone, saturation, response curve, smoothing, joystick radius, fades, haptics.
* `ControlBindingsData`: keyboard keys, gamepad buttons and axis names. Remapping is data only.
* `JoystickView`: floating stick. Appears under the thumb, ring follows the finger past the radius,
  knob springs back, ring returns to its rest spot. Tracks one pointer id, so a second finger is ignored.
* `StickShaper`: radial dead zone, saturation and response curve. Pure functions, unit tested.
* Haptics: `IHaptics` (`HapticsPlayer`) over `IHapticDevice` (`AndroidHaptics`, `NullHaptics`).
  `MatchHaptics` turns sim events into pulses.
* Legacy gamepad axes `MKK_PadStickX/Y` are added to the Input Manager by `InputAxesSetup`.

Adding PS5 / Xbox properly: install the Input System package, set Active Input Handling to Both,
and add one `InputSystemGamepadSource : ControlSource` reading `Gamepad.current` (DualSense and Xbox
share one layout there; rumble goes through a new `IHapticDevice`). Nothing else changes.
