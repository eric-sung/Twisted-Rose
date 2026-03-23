# CLAUDE.md

This file provides guidance to Claude Code (claude.ai/code) when working with code in this repository.

## Project Overview

This is a Unity 2022.3.3f1 mobile puzzle game called "Nut And Bolt Sort". Players sort colored rings/nuts onto poles by stacking them in color-matched groups. The game uses the Universal Render Pipeline (URP).

**Target Platforms:** Mobile (Android/iOS)

## Key Architecture

### Core Game Loop Scripts (Assets/Scripts/)

- **GameManager.cs** - Singleton managing overall game state:
  - Tracks pole completion status
  - Manages ring transfer operations
  - Controls winning conditions and confetti effects
  - Handles wave animations for completed poles

- **LevelManager.cs** - Scene and level progression:
  - Manages scene loading/transition between 40+ levels
  - Handles "Undo" power-up (reverse moves via rewarded ads)
  - Handles "New Pole" power-up (adds extra pole via rewarded ads)
  - PlayerPrefs for level persistence (`PlayerPrefsManager.Level`, `levelnumber`)
  - Power-up counts stored as `NewPole` and `UndoCount`

- **PoleScript.cs** - Core pole and ring stacking logic:
  - Ring selection/validation via `checkRings()` - stacks same-color rings from top
  - `OnMouseDown()` handles tap input: first click lifts rings, second click places on target
  - Ring transfer via `RingsSelected()` and `MoveRingsWithDelay()`
  - Winning condition check per pole
  - Blocked pole mechanic (rings can't move past block)

- **Ring_Movement.cs** - Ring animation and tweening:
  - `MoveRings()` - handles ring movement between poles with DOTween
  - `PerformJump()` - parabolic jump animation
  - Rotation and scaling effects during transfer

- **TransferData.cs** - Stack-based undo system:
  - `Push()` - records ring transfers for undo
  - `PopData()` - retrieves previous state for undo operation
  - `RemoveTravalData()` - clears history on level complete

### Plugin Integrations (Assets/Scripts/PluginScripts/)

- **ISManager.cs** - IronSource ad integration:
  - Rewarded video ads for Undo/New Pole power-ups
  - Interstitial ads
  - Banner ads
  - `AdState` enum tracks which reward to grant

- **GAScript.cs** - GameAnalytics integration:
  - Level start/complete/fail events tracking

### Supporting Scripts

- **SoundManager.cs** - Audio management with centralized sound clips
- **Vibration.cs** - Haptic feedback wrapper
- **ColourEnum.cs** - Color enumeration for rings
- **SkipButton.cs** - Level skip functionality
- **TrainerScript.cs** - Tutorial system integration
- **BlockScript.cs** - Blocked pole mechanic

## Development Workflow

### Building & Running

This is a standard Unity project. Use Unity Hub to open the project with Unity 2022.3.3f1.

**Build Settings:**
- Scenes are organized in Build Settings (loader, 40+ levels, level map)
- Use Unity's Build Settings window to configure target platform
- For Android/iOS, ensure IronSource SDK is properly configured

### Level Structure

Levels are named `Level 1.unity` through `Level 40.unity` plus `Special Level 1-3.unity` for bonus content. Each level scene contains:
- Pole objects with PoleScript components
- Ring objects with Ring_Movement components
- LevelManager GameObject
- GameManager GameObject
- UI elements (buttons, panels)

### Common Tasks

**Adding a New Level:**
1. Create new scene `Level N.unity`
2. Add required GameObjects (LevelManager, GameManager, Poles, Rings)
3. Add scene to Build Settings
4. Update scene count logic in LevelManager.cs if needed

**Modifying Power-up Behavior:**
- Undo logic: `LevelManager.ReverseMoving()` coroutine
- New Pole logic: `LevelManager.FirstClickNewPOle()` coroutine, handles pole repositioning

**Adjusting Ring Mechanics:**
- Ring selection logic: `PoleScript.checkRings()`
- Movement validation: `PoleScript.CheckAvailable()`
- Animation timing: Modify DOTween durations in `Ring_Movement.cs`

### Third-Party Dependencies

- **DOTween** (Assets/DoTween) - Animation tweening
- **IronSource** (Assets/IronSource) - Ad monetization
- **GameAnalytics** (Assets/GameAnalytics) - Analytics
- **Dreamteck Splines** - Spline/path tools
- **Toony Colors Pro** - Custom shaders
- **Post-processing** - Visual effects

## Important Patterns

### Singleton Pattern
GameManager, LevelManager, TransferData, SoundManager, ISManager, and GAScript all use singletons accessed via `.instance`.

### Ring Transfer State Machine
The game uses a state machine for ring movement:
1. `Upward = false` - No ring selected
2. First click on pole → `Upward = true`, rings lift up
3. Second click on target pole → rings transfer, `Upward = false`

### Undo System
Every ring transfer pushes a `GameObjectData` record to `TransferData.stackList`. Undo pops the last record and reverses the animation with `ReverseMoving()`.

### PlayerPrefs Keys
- `PlayerPrefsManager.Level` - Current unlocked level
- `levelnumber` - Display level number
- `NewPole` - New pole power-up count
- `UndoCount` - Undo power-up count

## Known Issues & Notes

- Gameanalytics events track level progression (`LevelStart`, `LevelEnd`)
- IronSource ads require valid `appKey` in ISManager inspector
- Hidden rings mechanic (`hiidenRings`) shows question marks until revealed
- Blocked poles prevent rings above the block from moving
- Training mode displays feedback UI (Tick/Cross/Full objects)
