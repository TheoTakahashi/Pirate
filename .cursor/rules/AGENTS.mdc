# AGENTS.md

## 프로젝트 개요

- **프로젝트**: Pirate (기획 미정)
- **엔진 버전**: Unity 6000.3.11f1 (URP)

---

## 작업 원칙

- 수정 전에 반드시 파일을 먼저 읽는다.
- 요청된 범위만 변경한다. 불필요한 리팩터링, 코멘트 추가, 기능 확장은 금지.
- 직렬화된 필드 이름이나 타입을 변경할 경우, 씬/프리팹 재할당이 필요하다는 점을 명시한다.
- 요청하지 않은 에러 핸들링, fallback, null 체크를 추가하지 않는다.

---

## 코드 작성 규칙 (C# / Unity)

- `private` 한정자는 반드시 생략한다.
- private 멤버는 underscore prefix를 사용한다: `_rigidbody`, `_moveInput`.
- nullable이 아닌 타입이나 `GetComponent()` 결과는 null 체크를 하지 않는다.
- 타입 추론으로 생성자 생략이 가능하면 `new()`를 사용한다: `List<int> list = new()`.
- awaitable을 반환하는 메서드는 `Async` 접미사를 붙인다.
- 새 enum 멤버에는 명시적 int를 할당한다.
- Unity 라이프사이클(`Awake`/`Start`/`OnEnable`/`Update` 등)에 게임 로직·초기화를 넣지 않는다.
  - 초기화 → `Construct()` (부트스트랩 진입점 하나에서만 `Awake` 사용)
  - 프레임 로직 → `IUpdatable` + `UpdateManager`
- 싱글톤 `Xxx.Instance`는 필드/로컬에 한 번 받아 재사용한다.
- 신규 싱글톤(`static Instance`)은 추가하지 않는다. 주입·SerializeField·기존 매니저 위임을 사용한다.

---

## 폴더/파일 규칙

- UI 코드 구조: **MVP 패턴** (Presenter + View 분리). 이벤트를 구독하는 Presenter는 `IDisposable`로 해제한다.
- 튜닝 값은 ScriptableObject에 보관한다. 코드에 하드코딩 금지.
- 어셈블리 의존성 방향을 준수한다. 하위 어셈블리가 상위 어셈블리를 참조하지 않는다.

```
Game.Data (의존 없음)
Game.Library (의존 없음)
Game.Input (InputSystem 래퍼 자동 생성 코드, 직접 수정 금지)
Game.Runtime → Game.Data, Game.Library, Game.Input
Game.UI → Game.Runtime, Game.Data
```

UI는 Runtime 매니저를 `UIManager`의 SerializeField로 받는다. Runtime에서 UI를 참조하지 않는다.

---

## 아키텍처 핵심 패턴

### 부트스트랩
`ManagerController.Awake()`가 유일한 진입점이다. 매니저를 의존 순서대로 `Construct()`한 뒤 UI 이벤트를 호출한다.
`TimeManager → UpdateManager → InputManager → SoundManager → VfxManager → ScreenTransitionManager → InteractionSystem → SaveService → UI`
씬 구성은 `Tools/Pirate/Setup Bootstrap Scene` 메뉴로 자동 생성한다.
새 매니저는 `ManagerController`에 SerializeField로 추가하고 의존성은 `Construct()` 인자로 넘긴다.

### IUpdatable 패턴
프레임 로직은 `IUpdatable`(물리 틱은 `IFixedUpdatable`)을 구현하고 `UpdateManager`에 등록한다.
`UpdateOrder`: `Early → Player → Default → Late` 순서로 실행된다.

```csharp
// 등록: _update.Register(this);
// 해제: _update.Unregister(this);
```

일시정지(`TimeManager.IsGamePaused`) 중에는 프레임 전체가 스킵되고, 버킷 도중 Pause가 걸리면 남은 호출도 끊긴다.

### 데이터 주도 설계
튜닝 값과 에셋 참조는 ScriptableObject에 보관한다. 코드에 하드코딩 금지.
- `SoundBankSO` — `SoundKey` → Sonity `SoundEvent` 매핑
- `VfxDataSO` — `VfxKey`/`TrailVfxKey`/`ParticleTrailVfxKey` → VFX 프리팹 매핑

새 사운드·이펙트는 enum 값(명시적 int, 대역 유지)을 추가하고 SO에서 연결한다.

### 공용 유틸
- **상호작용**: `IInteractable`을 구현해 `InteractionSystem.Register`로 등록한다. 플레이어 Transform은 `SetPlayer`로 넘긴다. F 입력은 가장 가까운 대상으로 전달되고, `[F]` 프롬프트가 그 위에 뜬다.
- **스탯**: `StatBlock<TStatEnum>`. 기본값은 `SetBase`/`AddBase`, 출처가 있는 보정은 `AddModifier`/`RemoveModifiers`로 넣는다.
- **UI**: `UIManager.Toast.Show(msg)`, `UIManager.FloatingText.Show(...)`, `UIHoverHighlight`/`UIHoverScale`/`UIVerticalGradient`
- **기타**: `HitFlash`(피격 발광), `RaycastHitBuffer`, `LayerHelper.Mask`, `Tag.Player`. `LayerEnum`은 TagManager와 맞춰 유지한다.

---

## 변경 전/후 확인 체크리스트

- **컴파일 확인**: Unity Console에 error 0
- **Play Mode smoke test**: 시작/정지 시 에러 없음

---

## 의존성/패키지

| 패키지 | 네임스페이스 | 용도 |
|--------|-------------|------|
| DOTween / DOTweenPro | `DG.Tweening` | 애니메이션 트위닝 |
| Sirenix OdinInspector | `Sirenix.OdinInspector` | 인스펙터 강화 |
| Sonity | `Sonity` | 사운드 시스템 |
| AllIn1SpriteShader | — | 2D 스프라이트 셰이더 |
| R3 (Cysharp) | `R3` | 반응형 스트림 |
| UniTask (Cysharp) | `Cysharp.Threading.Tasks` | Unity용 async/await |
