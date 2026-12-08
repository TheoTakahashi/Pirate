---
paths:
  - "Assets/Scripts/**/*.cs"
---

# 신규 싱글톤 추가 금지

## 규칙

- **새로운** `static Instance` / 싱글톤 패턴을 추가하지 않는다.
- 이미 존재하는 매니저 싱글톤(`GameManager`, `UpdateManager`, `CreatureManager` 등)은 그대로 사용해도 된다.
- 새 전역 접근이 필요하면: 기존 매니저에 위임, 생성자/`Construct` 주입, SerializeField 참조, 이벤트를 사용한다.

## 금지 패턴

```csharp
// BAD — 새 클래스에 싱글톤 추가
public class FooService : MonoBehaviour
{
    public static FooService Instance { get; private set; }
    void Awake() => Instance = this;
}
```

```csharp
// BAD — 서비스 로케이터식 static 접근 신설
public static class FooLocator
{
    public static FooService Current { get; set; }
}
```

## 허용 / 대안

```csharp
// GOOD — 기존 매니저에 소유권 부여 후 접근
GameManager.Instance.RunLoop.GoToVillage();

// GOOD — 씬/프리팹 SerializeField로 참조
[SerializeField] RunLoopController _runLoop;

// GOOD — Construct / 생성자 주입
public void Construct(RunLoopController runLoop) => _runLoop = runLoop;
```

## 예외

- 기존 매니저 싱글톤의 **수정·유지**는 허용.
- 사용자가 명시적으로 싱글톤 추가를 요청한 경우에만 예외.