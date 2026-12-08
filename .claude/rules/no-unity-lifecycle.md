---
paths:
  - "Assets/Scripts/**/*.cs"
---

# Unity 라이프사이클 사용 금지

## 규칙

- `Awake` / `Start` / `OnEnable` / `OnDisable` / `Update` / `FixedUpdate` / `LateUpdate`에 **게임 로직·초기화를 넣지 않는다.**
- 초기화는 `Construct()`로 하고, `ManagerController.Awake`에서만 부트스트랩 호출한다.
- 프레임 로직은 `IUpdatable` + `UpdateManager`를 사용한다.

## 금지 패턴

```csharp
// BAD
void Awake()
{
    _villageRoot.SetActive(false);
}

void Start() { Init(); }
void Update() { Tick(); }
```

## 허용 패턴

```csharp
// GOOD — Construct로 초기화
public void Construct()
{
    _villageRoot.SetActive(false);
}

// GOOD — ManagerController만 Awake 부트스트랩
void Awake()
{
    _runLoop.Construct();
    _game.Construct(...);
}
```

## 예외

- `ManagerController.Awake` — 유일한 부트스트랩 진입점
- `UpdateManager.Update` / `FixedUpdate` — IUpdatable 디스패처
- 물리/트리거 콜백 (`OnTriggerEnter` 등) — 상호작용용, 초기화 아님
- 사용자가 명시적으로 요청한 경우