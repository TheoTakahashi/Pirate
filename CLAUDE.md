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
- **No Unity lifecycle for game logic** — initialize via `Construct()`, per-frame logic via `IUpdatable` + `UpdateManager` (once those exist)
- **UI scripts** follow the **MVP pattern** (Presenter + View)
- **Tuning values** live in ScriptableObjects, not hardcoded

## Assemblies

```
Game.Library (no deps) — Assets/Scripts/Library: random, math/vector helpers, debug shapes, editor tools
```

Lower-level assemblies must never reference higher-level ones.

## Key Third-Party Packages

- **DOTween / DOTweenPro / DOTweenTimeline** — tweening (`DG.Tweening`)
- **Sirenix OdinInspector** — inspector attributes
- **Sonity** — sound system
- **AllIn1SpriteShader** — 2D sprite effects
- **R3 (Cysharp)** — reactive extensions (core DLL via NuGetForUnity, `Assets/packages.config`)
- **UniTask (Cysharp)** — async/await for Unity
- **MCP for Unity** — editor automation via MCP
