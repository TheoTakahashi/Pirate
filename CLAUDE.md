# CLAUDE.md

This file provides guidance to Claude Code (claude.ai/code) when working with code in this repository.

## Project Overview

**Pirate** — Unity 6000.3.11f1 project (URP, 2D packages installed). Game concept TBD.

Detailed conventions: `AGENTS.md`, `.claude/rules/`, `.cursor/rules/`.

## Development Environment

This is a Unity project — there is no CLI build or test command. All building, running, and testing is done through the **Unity Editor** (6000.3.11f1).

After modifying C# scripts, verify:
1. **Compile check**: Unity Console shows 0 errors
2. **Play Mode smoke test**: No errors on start/stop
3. **Serialized field check**: After changing serialized member names or types, verify scene/prefab values are still assigned correctly

## Code Style Rules (C# / Unity)

- **Omit the `private` keyword** — fields/methods are private by default in C#
- **Underscore prefix** for private members: `_rigidbody`, `_moveInput`
- **No null checks** for non-nullable types, `GetComponent()` results, or `[SerializeField]` fields
- **Singleton injection via Construct/constructor** — classes that use a singleton manager receive it through `Construct()` or constructor parameters and keep it in a field. Do not call `SomeManager.Instance` inside methods.
- **No new singletons** (`static Instance`) unless explicitly requested
- **Use `new()`** when the constructor type can be inferred (`List<int> list = new()`)
- **Async suffix** — methods returning an awaitable (`UniTask` / `UniTask<T>` / `UniTaskVoid` / `Task`) end with `Async`
- **Explicit enum values** — assign ints explicitly; add `None = 0` when serialized or used as a guard
- **No Unity lifecycle for game logic** — initialize via `Construct()`, per-frame logic via `IUpdatable` + `UpdateManager`
- **UI scripts** follow the **MVP pattern** (Presenter + View)
- **Tuning values** live in ScriptableObjects, not hardcoded

## Assemblies

```
Game.Data → Sonity        — Assets/Scripts/Data: ScriptableObjects, enums, plain data
Game.Library (no deps)   — Assets/Scripts/Library: random, math/vector helpers, debug shapes, editor tools
Game.Input → InputSystem  — Assets/Scripts/Input: generated InputSystem_Actions wrapper (do not edit by hand)
Game.Runtime → Game.Data, Game.Library, Game.Input, InputSystem, UniTask, R3, Sonity
Game.UI → Game.Runtime, Game.Data, UGUI, TextMeshPro, UniTask, R3, DOTween.Modules
Assembly-CSharp-Editor    — Assets/Scripts/Editor: editor tools (menu `Tools/Pirate/...`)
```

Lower-level assemblies must never reference higher-level ones. `Game.Runtime` cannot see `Game.UI`; UI receives runtime managers through `[SerializeField]` on `UIManager`.

## Architecture

### Bootstrap

`ManagerController` (`[DefaultExecutionOrder(-1)]`, `Awake`) is the single bootstrap entry point. It calls each manager's `Construct()` in dependency order, then invokes the `_ui` UnityEvent:

`TimeManager → UpdateManager → InputManager → SoundManager → VfxManager → ScreenTransitionManager → InteractionSystem → SaveService.Load → UI (UIManager.Construct)`

Add new managers as `[SerializeField]` fields on `ManagerController` and pass their dependencies through `Construct()`.

**Scene setup**: `Tools/Pirate/Setup Bootstrap Scene` builds the whole bootstrap in the open scene — `Managers` (all managers + Sonity SoundManager), `UI` canvas (pause/settings/toast/fade), `WorldUI` (floating text, interaction prompt), EventSystem, and `Assets/Data/SoundBankSO.asset` / `VfxDataSO.asset` — with every reference wired. It refuses to run if `Managers` already exists.

### IUpdatable

Game logic implements `IUpdatable` (and `IFixedUpdatable` for physics ticks) and registers with `UpdateManager` instead of using `MonoBehaviour.Update()`.

```csharp
public interface IUpdatable {
    UpdateOrder UpdateOrder { get; }   // Early → Player → Default → Late
    void OnUpdate(float deltaTime);
}
```

- Buckets run in `UpdateOrder` value order; registration changes during a tick are safe (snapshot iteration).
- While `TimeManager.IsGamePaused`, the whole frame is skipped; a pause raised mid-bucket stops the remaining calls.

### TimeManager

Nested `Pause()`/`Resume()`, `SetSlowMo()`/`ClearSlowMo()`, `ForceResume()`, plus `GameTime` and `FrameCount` advanced by `UpdateManager`.

### Sound / VFX (enum-keyed, data-driven)

- **SoundManager** wraps Sonity. Call sites use `SoundKey` only; `SoundBankSO` maps `SoundKey → SoundEvent` (Odin flags duplicate/missing keys). Handles master/BGM/SFX volume (PlayerPrefs), SFX spam ducking, and BGM muffle via the exposed `MusicLowpassCutoff`/`MusicVolume` params on `Assets/Audio/GameAudioMixer.mixer`.
- **VfxManager** pools particle prefabs per `VfxKey` from `VfxDataSO`: one-shot `Play`, attached/manual bodies (`TryAttachBody`/`TrySpawnManual` + `ReleaseAttachedBody`), and trails (`TrySpawnTrail`, `TrySpawnParticleTrail`) that linger after their target is gone. Registers itself as an `IUpdatable` (`Late`).
- Add new sounds/effects by adding an enum value (explicit int, keep the bands) and wiring it in the SO — never hardcode asset references in code.

### Input

`InputManager` wraps the generated `InputSystem_Actions` (`Assets/InputSystem_Actions.inputactions`, wrapper regenerated into `Assets/Scripts/Input/`). It is an `IUpdatable` (`Early`) that samples polled state (`Move`, `Look`, `CursorPosition`, `Jump`, `Attack`, `LeftClick`, `RightPress`, `Wheel`) and exposes R3 `Subject<Unit>` streams (`JumpPerformed`, `SprintPerformed`, `InteractPerformed`, `EscapePerformed`). `SetGameplayInputEnabled(false)` disables the Player map (used during screen fades).

### Screen transitions

Runtime code requests a fade with `ScreenTransitionManager.Play(onCovered)` or `Play(ScreenTransitionRequest.Escape(onCovered, worldPos))` (iris into a world point via `Assets/Shaders/UI/EscapeTransition`). `ScreenFadePresenter` (UI) listens, blocks input while covered, runs `OnCovered` at full cover, then reveals.

### UI (MVP)

- `UIManager.Construct()` (wired to `ManagerController._ui`) creates presenters and owns their disposal (`DisposableBag`).
- **Escape routing**: `UIEscapeStack` (modals/overlays) → `UIScreenNavigator` (full-screen pages, `IUIScreen`) → pause toggle.
- `PauseMenuPresenter` pauses `TimeManager`, muffles BGM; Settings opens as an overlay, Quit exits play mode/app.
- `SettingsMenuPresenter`: master/BGM/SFX volume (via `SoundManager`), resolution, fullscreen; optional tabs.
- `UIManager.FloatingText` (`FloatingTextPool`, `IUpdatable`) shows pooled world-space text: `Show(text, color, worldPos)`.
- `UIManager.Toast.Show(message)` queues a top-of-screen toast.
- Reusable components: `UIHoverHighlight`, `UIHoverScale`, `UIVerticalGradient` (mesh effect).

### Interaction

`InteractionSystem` (on `Managers`, `IUpdatable` Late) picks the nearest registered `IInteractable` within its `PromptRadius` whose `CanInteract` is true, relative to the transform given via `SetPlayer(Transform)`. `InputManager.InteractPerformed` (F / gamepad north) calls `Interact()` on it. `InteractionPromptPresenter` shows a billboarded `[F]` prompt over the current target.

### Stats

`StatBlock<TKey>` (`Game.Runtime.Stat`, `TKey` = a stat enum): base values (`SetBase`/`AddBase`) plus source-tagged modifiers (`AddModifier(stat, amount, source)`, `RemoveModifiers(source)`). `Get` = base + modifier sum; `GetInt`/`ToInt` floor with an epsilon for integer stats.

### Helpers

- `HitFlash` (`Game.Runtime.Vfx`): `Construct(duration, color, intensity)` then `Play()` briefly raises `_EmissionColor` (or `_Brightness`) on child renderers.
- `RaycastHitBuffer` (shared NonAlloc arrays, 3D and 2D), `LayerHelper.Mask(params LayerEnum[])`, `Tag.Player`. Keep `LayerEnum` in sync with `ProjectSettings/TagManager.asset`.

### Save

`ManagerController.Save` (`SaveService`) loads `persistentDataPath/save.json` at boot. Writes go to a temp file then replace, so a crash mid-write never corrupts the save. Add persistent fields to `SaveData` (public fields, JsonUtility); bump `Version` only for breaking changes.

## Key Third-Party Packages

- **DOTween / DOTweenPro / DOTweenTimeline** — tweening (`DG.Tweening`)
- **Sirenix OdinInspector** — inspector attributes
- **Sonity** — sound system
- **AllIn1SpriteShader** — 2D sprite effects
- **R3 (Cysharp)** — reactive extensions (core DLL via NuGetForUnity, `Assets/packages.config`)
- **UniTask (Cysharp)** — async/await for Unity
- **MCP for Unity** — editor automation via MCP
