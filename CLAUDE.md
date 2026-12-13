# CLAUDE.md

This file provides guidance to Claude Code (claude.ai/code) when working with code in this repository.

## 게임

세로 화면(1080×2400) 2D 클리커다. 카피바라를 눌러 골드를 벌고, 골드로 업그레이드를 산다. Unity 6000.3.22f1과 URP 2D Renderer를 기준으로 하며, 씬은 `Assets/00_Scene/GameScene.unity` 하나다.

- 세로 1080×2400은 HUD와 UI_Login 프리팹의 Canvas Scaler 기준 해상도다. `ProjectSettings`의 기본 창 크기(1920×1080, 웹 960×600)와는 별개다.

## 범위

- 만드는 것: 카피바라 클릭, 오리 자동 공격, 골드와 젬, 손맛 연출과 대미지 플로터, 업그레이드 5종, 이메일 로그인과 회원가입, 출석체크 7칸, 게임 서버 저장
- 만들지 않는 것: 피버, 동료 3종과 동료 탭, 상점·결제·광고, 룰렛·퀘스트, 랭킹·공지·펀챗, 소셜 로그인, 보너스 카피바라, 통계 화면
- 요청에 없는 기능은 추가하지 않는다.

## 용어

| 기획의 말 | 코드 이름 |
| --- | --- |
| 카피바라 | Capybara |
| 오리의 자동 공격 | AutoClicker |
| 골드·젬 | CurrencyType.Gold, CurrencyType.Gem |
| 재화 | Currency |
| 클릭 파워·자동 파워 | ClickPower, AutoPower |
| 업그레이드 | UpgradeType, UpgradeSpec |
| 계정 | Account |
| 출석 | AttendanceManager |

## 파일 자리

- 새 에셋은 `Assets` 아래의 기존 번호 폴더에 둔다. 스크립트는 `Assets/01_Script`, 기획 값은 `Assets/07_Data`(현재 비어 있음)에 둔다. 스크립트는 현재 빈 템플릿 `test.cs` 하나뿐이다.
- 프리팹은 `Assets/02_Prefab`의 `Ingame`(Stage, Capybara, Duck, DamageFloater)과 `UI`(HUD, UI_UpgradeItem, UI_Login, UI_AttendancePopup)로 나눈다. `Assets/04_Animation`의 클립과 Animator Controller는 요청 없이 고치지 않는다.
- GameScene의 Hierarchy는 `---Manager---`, `---Click---`, `---Game---`, `---UI---` 네 묶음이다(실제 오브젝트 이름에는 공백 패딩이 있다). Main Camera는 묶음 밖에 있다. 새 오브젝트도 맞는 묶음 아래에 둔다. Global Light 2D는 현재 씬에 없다.
- Stage, Capybara, Duck 프리팹 인스턴스는 `---Game---` 아래에, HUD와 EventSystem은 `---UI---` 아래에, BGM(AudioSource)은 `---Manager---` 아래에 있다. Capybara 프리팹은 루트에 Box Collider 2D가 있고 자식 `Visual`에 Sprite Renderer와 Animator가 있다.
- Unity가 생성한 파일과 폴더(`*.csproj`, `*.sln`, `Library`, `Temp`, `obj`, `Logs`, `UserSettings`)는 손으로 고치지 않는다. 씬·프리팹(YAML) 수정과 에셋 이동은 Unity Editor 또는 `unity-editor-mcp`로 하고, `.meta` 파일은 에셋과 함께 관리한다.

## 인게임 구조

인게임 스크립트는 `Assets/01_Script/InGame` 아래에 기능별 폴더로 둔다(Capybara, Click, DamageFloater, FeedBack). 전역 값은 `Assets/01_Script/OutGame/GameManager.cs`가 맡는다.

- 클릭 흐름: `Clicker`(`Pointer.current`로 누름을 받아 `Physics2D.OverlapPoint`로 카피바라를 찾음)와 `AutoClicker`(`_interval`마다 오리의 자동 공격)가 `Capybara.Hit(damage, hitPosition, clickType)`을 부른다. 수동 클릭은 `GameManager.ClickPower`, 자동 공격은 `GameManager.AutoPower`를 대미지로 쓴다.
- `Capybara.Hit`은 `ClickInfo`(대미지, 타격 위치, `ClickType.Manual`/`Auto`를 담은 읽기 전용 구조체)를 만들고, `GameManager.AddGold`로 골드를 올린 뒤, `FeedBackContainer.PlayAll`로 피드백을 재생한다.
- 피드백: `IFeedBack.Play(ClickInfo)`를 구현한 컴포넌트를 `FeedBackContainer`가 자신과 자식에서 모아 한꺼번에 재생한다(현재 `ScaleFeedBack`, `FlashFeedBack`, `CameraShakeFeedBack`, `DamageFloaterFeedBack`, `EffectFeedBack`, `SoundFeedBack`). 새 피드백은 클래스 하나를 추가해 붙이고 `Capybara`는 고치지 않는다. 수동 클릭에만 반응할지는 `clickInfo.ClickType`으로 각 피드백이 정한다.
- 풀링: `DamageFloaterFeedBack`과 `EffectFeedBack`은 `PoolFactory<T>`로 대미지 플로터와 이펙트를 꺼내고 돌려보낸다.
- 재화: `GameManager`가 골드·젬을 들고 있다가 바뀌면 `OnCurrencyChanged`를 발생시키고, `UI_Currency`가 구독해 갱신한다. 매니저는 UI를 참조하지 않는다.

## UI

- 제공 UI 프리팹과 자식 이름을 그대로 사용한다. 코드로 UI를 새로 만들지 않는다.
- uGUI와 TextMeshPro를 사용한다. 기본 TMP 글꼴 대신 `Assets/06_Font`의 `LilitaOne SDF`와 `ONE-Mobile-POP SDF` 에셋을 쓰고, 세로 화면에서 배치를 확인한다.

## 입력

- 신형 Input System만 쓴다(`ProjectSettings`의 Active Input Handling이 Input System Package). 누름은 `Pointer.current`로 받고 `Input.GetMouseButtonDown`은 쓰지 않는다.
- 액션 파일은 `Assets/Settings/InputSystem_Actions.inputactions`다. uGUI의 EventSystem에는 `InputSystemUIInputModule`을 쓴다(GameScene에 이미 붙어 있다).

## 코드 규칙

Microsoft .NET 코딩 컨벤션을 따른다. 아래 서식·이름 규칙 중 private 필드(`_camelCase`)·const·static readonly(PascalCase)·접근성 한정자·들여쓰기·중괄호는 `.editorconfig`(`Assets/01_Script/**.cs`에만 적용)로 검사된다.

| 대상 | 규칙 | 예 |
| --- | --- | --- |
| 클래스·메서드·프로퍼티·이벤트 | PascalCase | Capybara, Hit, ClickPower |
| private 필드 | _camelCase | _clickPower |
| 매개변수·지역 변수 | camelCase | damage |
| const·static readonly | PascalCase | MaxLevel |
| 인터페이스 | I + PascalCase | IFeedback |
| 들여쓰기 | 공백 4칸 | |
| 중괄호 | 새 줄에서 연다 | |

Unity에서 더 지키는 것:

- 인스펙터로 내보낼 필드는 `[SerializeField] private _camelCase`로 쓴다. public 필드를 쓰지 않는다.
- `Awake`, `Update` 같은 Unity 메서드에도 `private`을 적는다.
- 싱글톤은 `_instance`와 `Awake` 중복 검사를 직접 쓰지 않고 `Assets/01_Script/Core/SingletonBehaviour.cs`를 상속한다(예: `public class GameManager : SingletonBehaviour<GameManager>`). `Awake`나 `OnDestroy`를 재정의할 때는 `protected override`로 쓰고 `base.Awake()`·`base.OnDestroy()`를 호출한다.
- 매니저는 UI를 모른다. 매니저 코드에서 UI 클래스나 UI 컴포넌트(`TextMeshProUGUI` 등)를 참조하지 않는다. 데이터가 바뀌면 매니저는 `public event Action On~Changed`를 발생시키고, UI가 그 이벤트를 구독해 스스로 갱신한다(옵저버 패턴, 예: `GameManager.OnCurrencyChanged` → `UI_Currency.Refresh`). UI는 `Update`에서 매 프레임 값을 다시 그리지 않는다.
- 이벤트 구독은 `Start`에서 하고 해제는 `OnDestroy`에서 한다. 해제할 때는 매니저 인스턴스가 이미 사라졌을 수 있으니 null을 확인한다.
- 반복해서 생기고 사라지는 오브젝트(이펙트, 대미지 플로터 등)는 `Instantiate`/`Destroy`를 쓰지 않고 오브젝트 풀링을 쓴다. 풀링은 LeanPool(`Assets/Plugins/CW/LeanPool`, `Lean.Pool`)을 쓰되 `Assets/01_Script/Core/PoolFactory.cs`의 `PoolFactory<T>`(`Create`/`Release`)로 감싸서 호출한다. 피드백 같은 사용처에서 `LeanPool`을 직접 부르지 않는다. 풀링할 프리팹은 끝나면 스스로 파괴되지 않게 한다(예: ParticleSystem Stop Action을 `None`으로).
- 함수를 나눌 때 재사용하지 않는 코드는 잘게 추상화하지 않는다. 분리는 진입 메서드(`Update` 등)에서 1~2단계 깊이까지만 한다. 예: `Update` → `HandleClick`.
- 코드에 한국어 주석을 단다. 클래스 위에 무엇을 하는 클래스인지 한 줄, 메서드 안에는 단계마다 한 줄을 적는다.

## 커밋

- 브랜치를 따로 만들지 않고 기능 개발·수정·커밋·푸시를 모두 `main`에서 한다. 사용자가 요청하지 않으면 새 브랜치를 만들지 않는다.
- 변경사항을 한 번에 커밋하지 않고 의미 있는 작업 단위(기능 하나, 수정 하나, 설정 하나)로 나눠 커밋한다. 그 기능에 딸린 씬·프리팹 변경은 같은 커밋에 넣고, 푸시는 나눈 커밋을 모두 만든 뒤 한 번에 해도 된다.

`core.hooksPath`가 `.husky`로 설정되어 있고 두 훅이 동작한다. `core.hooksPath`는 `.git/config`에 있어 저장소에 포함되지 않으므로, 새로 클론하면 `git config core.hooksPath .husky`를 다시 설정해야 한다.

- `commit-msg`: 첫 줄이 `type: 설명` 형식이어야 한다. type은 `feat`(기능 추가), `fix`(버그 수정), `refactor`(동작은 그대로 구조 변경), `chore`(설정·패키지 등 기타)이며 예는 `feat: 카피바라 클릭 구현`이다. `Merge`, `Revert`, `fixup!`, `squash!`로 시작하면 검사하지 않는다.
- `pre-commit`: 스테이징된 `Assets/01_Script/*.cs`를 `dotnet format style Tools/Lint/Lint.csproj --verify-no-changes --severity warn`으로 검사한다. 자동 수정은 `--verify-no-changes`를 뺀 같은 명령이다. `Tools/Lint/Lint.csproj`는 검사 전용이며 빌드에 쓰지 않는다.
- `.husky/task-runner.json`은 Husky.Net 예제 작업만 있고 훅에서 쓰이지 않는다.

## 작업 방식

- 요청받은 범위 밖의 파일을 고치지 않는다.
- 코드를 고친 뒤에는 Console에 컴파일 오류가 없는지 확인한다.
- 테스트 코드는 없다(`com.unity.test-framework` 패키지만 설치됨).
