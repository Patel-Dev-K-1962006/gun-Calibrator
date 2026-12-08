# Firing Range: Weapon Tuning (Unity project assets)

A static first-person sniper range in a white room. Five targets at 10, 20, 35, 50 and 70 m.
Press **Tab** to tune six linked weapon stats (Damage, Fire Rate, Magazine, ADS Speed, Control, Zoom):
moving one slider moves the others through a coupling matrix so the weapon stays balanced.

## Setup (about 2 minutes)
1. Create a new **3D project** (Built-in or URP; Unity 2021.3 or newer, Unity 6 is fine).
2. Unzip this archive into the project root so that `Assets/FiringRange` sits inside your project's `Assets` folder.
3. Wait for Unity to compile. A dialog appears: **"Build the prefabs, materials and playable scene now?"** Click **Build now**.
   (Missed it? Use the menu **Firing Range > Build Prefabs and Scene**.)
4. The builder creates the materials, textures, prefabs, the weapon config asset and `Scenes/FiringRange.unity`, and opens the scene.
5. Click the Game view and press **Play**.

If the console reports an input error, set **Project Settings > Player > Active Input Handling** to **Both**.

## Controls
Mouse aim | LMB fire (hold for auto) | RMB scope | R reload | Tab tuning menu

## What gets generated (Assets/FiringRange)
| Folder | Contents |
|---|---|
| Prefabs | `Player` (camera rig, stats, weapon), `Rifle`, `Target`, `BulletHole`, `RangeRoom` (room, light, markers), `GameUI` |
| Materials, Textures | Pipeline-independent materials; generated floor grid and target face |
| Data | `DefaultWeaponStats.asset`: all balance numbers and the coupling matrix |
| Scenes | `FiringRange.unity` |

## Scripts (one job each)
| Script | Job |
|---|---|
| Core/StatType, WeaponStatsConfig | Stat list; ScriptableObject with ranges, defaults and the coupling matrix |
| Core/WeaponStats | Runtime stat values, coupling logic, derived numbers (damage, RPM, mag, ADS time, recoil, zoom) |
| Core/GameState, GameInput, SceneUtil | Menu-open state and cursor, input wrapper (old and new Input System), helpers |
| Player/PlayerAim | Mouse look, recoil recovery, zoom field of view |
| Player/WeaponController | Fire rate, ammo, reload, ADS blend, spread, raycast hits, bullet holes |
| Player/RifleViewModel | Hip and scoped poses, kick, reload dip, muzzle flash, hides model when scoped |
| Targets/RangeTarget | Health, bullseye (double damage), hit flash, fall over and reset |
| Targets/RangeManager | Spawns targets from the prefab at set distances, counts downed |
| UI/UiDraw, HudView, TuningMenu, ScopeOverlay | Drawing helpers, HUD, Tab menu, scope picture |
| Environment/RoomAtmosphere, ProceduralTextures | White fog and ambient light; generated textures |
| Editor/FiringRangeBuilder | The one-click prefab and scene builder |

## Rebalancing
Select `Data/DefaultWeaponStats.asset`. Edit the value ranges, starting sliders, or the 36-number coupling matrix
(row = stat you move, column = stat that reacts, negative = trade-off). No code changes needed.
Move targets: select `RangeManager` in the scene and edit `Distances` and `Lateral Offsets`
(the floor markers and wall signs are part of the `RangeRoom` prefab).

## Using your own rifle model
Open the `Player` prefab, find `RifleHolder`, replace the `Rifle` child with your model and drag it into the
`Model` slot on `RifleViewModel` (put a child named `MuzzleFlash` on it, or assign one). Adjust `Ads Position`
so the scope sits at screen centre. Remove colliders from the model.
