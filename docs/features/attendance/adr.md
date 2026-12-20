# ADR: 출석체크 구조

- 근거 스펙: [spec-fixed.md](spec-fixed.md)
- 작성일: 2026-12-20
- 모든 결정의 상태는 「제안」이다. 읽고 확정하면 「확정」으로 바꾼다.

| # | 결정 | 상태 |
| --- | --- | --- |
| ADR-1 | 재화·업그레이드와 같은 모양(엔티티, 매니저, 유스케이스, 저장소)으로 만든다 | 제안 |
| ADR-2 | 오늘 날짜는 매니저만 `DateTime.Now`로 읽고, 규칙에는 날짜를 넘긴다 | 제안 |
| ADR-3 | PlayerPrefs에 두 값을 문자열·정수로 저장하고, 깨진 값 판단은 형식은 저장소, 범위와 조합은 도메인이 한다 | 제안 |
| ADR-4 | 보상 값은 `Assets/07_Data`의 SO 테이블에 두고, 매니저 `Awake`에서 검사한다 | 제안 |
| ADR-5 | 출석 창은 씬에 미리 두고 끄고 켠다. 칸마다 칸 컴포넌트를 붙이고, 자동 열기는 HUD 버튼이 맡는다 | 제안 |
| ADR-6 | 날짜·보상 규칙은 EditMode로, 화면·저장·자정은 Play로 확인한다 | 제안 |

---

## ADR-1. 재화·업그레이드와 같은 모양으로 만든다

- 상태: 제안

### Context
- 출석은 "계정마다 저장되고 화면에 보이는 게임 데이터"다. `.claude/rules/outgame.md`의 아웃게임 계층(1.Presentation → 2.UseCase → 3.Manager → 4.Domain ← 5.Repository)이 다루는 대상과 같다.
- 출석 수령은 두 도메인을 함께 움직인다. 출석 기록을 바꾸고 재화를 더한다. 업그레이드 구매(재화 빼기 + 레벨 올리기)와 같은 모양이다.
- 이 코드는 사람이 받아서 읽고 검수한다. 이미 읽어 본 재화·업그레이드와 모양이 같아야 검수할 수 있다.
- 나중에 서버 판정을 붙일 예정이지만, 그 작업은 따로 한다. 이번 선택의 기준으로 삼지 않는다.

### Decision
아웃게임 도메인 `Attendance`를 추가하고, 기존과 같은 네 가지 구성 요소로 만든다.

```
Assets/01_Script/Outgame/Attendance/
    2.UseCase/
        ClaimAttendanceUseCase.cs        출석 받기 = 출석 기록 저장 → 재화 더하기
    3.Manager/
        AttendanceManager.cs             출석 엔티티 보관, 오늘 날짜, 자정 감지, 변경 알림
    4.Domain/
        Attendance.cs                    엔티티: 받은 칸 수 + 마지막 수령일 + 날짜 규칙
        IReadOnlyAttendance.cs           UI에 넘기는 읽기 전용 인터페이스
        AttendanceSlotState.cs           칸 상태 enum (Claimed, Ready, Waiting)
        AttendanceRewardSpec.cs          보상 한 줄 기획 값 (재화 종류, 양)
        AttendanceRewardTableSO.cs       보상 7줄 테이블
        IAttendanceRepository.cs         저장소 약속
    5.Repository/
        PlayerPrefsAttendanceRepository.cs
Assets/01_Script/UI/Attendance/
    UI_AttendanceButton.cs               HUD 버튼: 창 열기, RedDot, 처음 들어올 때 자동 열기
    UI_AttendancePopup.cs                출석 창: 7칸 갱신, ClaimButton, CloseButton, MessageText
    UI_AttendanceSlot.cs                 칸 하나: 상태 표시, 일차·아이콘·양
```

| 구성 요소 | 맡는 일 | 닮은 기존 코드 |
| --- | --- | --- |
| `Attendance` (엔티티) | 받은 칸 수와 마지막 수령일을 들고, "오늘 받을 수 있는가", "칸 상태", "판 비우기", "받기"를 계산한다. 상태는 `TryClaim(today, ...)`으로만 바뀐다. | `Upgrade` / `IReadOnlyUpgrade` |
| `AttendanceManager` | `Awake`에서 테이블 검사 → 로그인 확인 → 저장소 생성 → 불러오기. 받으면 저장한 뒤 `OnAttendanceChanged`로 알린다. 다른 매니저는 부르지 않는다. | `UpgradeManager` |
| `ClaimAttendanceUseCase` | `CanExecute`로 버튼 상태를 알려 준다. `Execute`는 다시 확인한 뒤 `AttendanceManager.TryClaim` → `CurrencyManager.Add` 순서로 부르고 `bool`을 돌려준다. | `PurchaseUpgradeUseCase` |
| `PlayerPrefsAttendanceRepository` | 이메일을 붙인 키로 저장하고 불러온다. 게임 규칙은 판단하지 않는다. | `PlayerPrefsCurrencyRepository` |

- 수령 순서는 스펙 4장대로 **출석 기록 저장 → 보상 지급**이다. 매니저의 `TryClaim`이 저장까지 끝낸 뒤에 유스케이스가 재화를 더한다.

### Alternatives
- **매니저 하나에 규칙까지 모두 넣기**: 파일은 줄지만 날짜 규칙을 EditMode로 따로 검사하기 어렵다. 스펙 6장은 날짜 규칙의 EditMode 검증을 요구한다. 매니저가 `CurrencyManager`를 직접 부르게 되어 "매니저끼리 부르지 않는다" 규칙도 깨진다.
- **UI가 규칙을 계산하기(`UI_AttendancePopup`이 날짜 비교)**: 가장 빨리 화면이 나오지만 "UI는 게임 규칙을 계산하지 않는다" 규칙을 어긴다. RedDot, 자동 열기, 창이 같은 계산을 각자 하게 된다.
- **서버 판정을 염두에 둔 서비스 패턴(`IAttendanceService`)**: 서버를 붙일 때는 편하지만, 이번 기준(검수할 수 있는 같은 모양)에 맞지 않는다. 서버 판정은 따로 붙이기로 했다.

### Consequences
- 좋은 점: 재화·업그레이드를 읽어 본 사람은 같은 순서(엔티티 → 매니저 → 유스케이스 → UI)로 검수할 수 있다.
- 좋은 점: 날짜 규칙이 엔티티에 모여 있어 EditMode 테스트 대상이 분명하다.
- 단점: 작은 기능치고 파일이 많다(아웃게임 9개, UI 3개).
- 단점: 서버 판정을 붙일 때 "누가 받을 수 있는지 판정하는가"가 매니저에서 서버로 옮겨 가므로, 그때 매니저와 유스케이스를 다시 손봐야 한다.

---

## ADR-2. 오늘 날짜는 매니저만 읽고, 규칙에는 날짜를 넘긴다

- 상태: 제안

### Context
- 스펙 1장: 하루 기준은 **기기 로컬 시간의 자정**이다.
- 스펙 6장: 날짜 규칙을 EditMode로 검증해야 한다(처음, 같은 날, 하루 뒤, 며칠 뒤, 시계 역행, 7일차 다음 날, 깨진 값). 게임 코드에 날짜를 조작하는 디버그 기능은 넣지 않는다.
- 스펙 5장: 게임을 켜 둔 채 자정이 지나면 `RedDot`과 열린 창을 바로 갱신한다. 창을 자동으로 다시 열지는 않는다.

### Decision
- **엔티티의 규칙 메서드는 모두 `DateTime today`(날짜만)를 매개변수로 받는다.** 예: `CanClaim(today)`, `GetSlotState(index, today)`, `TryClaim(today, out Currency reward)`. 엔티티는 시계를 직접 읽지 않는다.
- **`DateTime.Now.Date`를 읽는 곳은 `AttendanceManager` 한 곳**이다. 매니저는 오늘 날짜를 들고 있다가 규칙을 부를 때 넘긴다. UI는 날짜를 모른 채 매니저에게 묻는다.
- **자정 감지**: `AttendanceManager.Update`에서 `DateTime.Now.Date`가 들고 있는 날짜와 다르면 날짜를 바꾸고 `OnAttendanceChanged`를 알린다. RedDot과 열린 창은 이 이벤트로 갱신된다. 자동 열기는 이 이벤트에 반응하지 않는다.
- 날짜가 **뒤로 가도**(시계 역행) 똑같이 날짜를 바꾸고 알린다. 받을 수 있는지는 엔티티 규칙(오늘 > 마지막 수령일)이 판단한다.

### Alternatives
- **시계 인터페이스(`IClock`)를 만들어 매니저에 주입**: 매니저까지 테스트할 수 있지만, 이번 검증 대상은 날짜 규칙이고 그 규칙은 날짜 매개변수로 충분히 검사된다. 기존 코드에 없는 추상화가 하나 늘어난다.
- **엔티티가 `DateTime.Now`를 직접 읽기**: 테스트에서 날짜를 정할 수 없어 스펙 6장 검증이 불가능하다.
- **UI(`UI_AttendancePopup`)에서 자정 감지**: 창이 꺼져 있으면 감지하지 못해 RedDot이 갱신되지 않는다.
- **자정까지 남은 시간만큼 기다렸다 한 번 갱신(`Invoke`)**: 매 프레임 비교는 없앨 수 있지만, 시계를 바꾸는 경우(역행, 수동 변경)를 놓친다.

### Consequences
- 좋은 점: 날짜 규칙을 원하는 날짜로 EditMode에서 검사할 수 있다. 디버그 기능 없이 스펙 6장을 지킨다.
- 좋은 점: 시계를 읽는 곳이 한 곳이라, 나중에 서버 시각으로 바꿀 때 고칠 곳이 분명하다.
- 단점: 기존 매니저와 달리 `Update`가 있는 첫 매니저가 된다. 매 프레임 날짜를 한 번 비교한다(비용은 아주 작다).
- 단점: 매니저의 자정 감지 자체는 EditMode로 검사하지 않는다. Play에서 PC 시계를 바꿔 확인한다(ADR-6).

---

## ADR-3. 저장 방식과 깨진 값 처리 위치

- 상태: 제안

### Context
- 스펙 4장: 저장하는 값은 **이번 판에서 받은 칸 수(0~7)**와 **마지막 수령일(날짜만)** 두 개다. 지금은 PlayerPrefs, 나중에 서버로 바꿀 수 있어야 한다. 계정(이메일)마다 따로 저장한다.
- 스펙 5장: 숫자가 아님, 0~7 밖, 날짜 형식이 틀림, **두 값이 서로 맞지 않음**(받은 칸 1~7인데 수령일 없음, 받은 칸 0인데 수령일 있음)은 처음 상태로 본다.
- `outgame.md`: 저장소는 형식 변환만 하고, 읽은 값이 깨졌으면 기본값을 돌려준다. 기획 범위에 맞추는 일은 매니저(와 도메인)가 한다.

### Decision
- **키**: 기존 저장소처럼 이메일을 앞에 붙인다.
  - `<이메일>_Attendance_ClaimedCount`: 정수(`PlayerPrefs.SetInt`)
  - `<이메일>_Attendance_LastClaimDate`: `yyyy-MM-dd` 문자열(InvariantCulture). 받은 적이 없으면 빈 문자열이다.
- **저장**: 두 키를 쓴 뒤 `PlayerPrefs.Save()`를 **한 번** 부른다. 받을 때 이 저장이 끝난 뒤에 보상을 지급한다.
- **불러오기는 두 단계로 나눈다.**
  1. **저장소(형식)**: 키가 없거나 숫자·날짜로 바꾸지 못하면 "값 없음"으로 돌려준다. 이것을 `int?`와 `DateTime?`으로 표현한다. 범위나 조합은 판단하지 않는다.
  2. **도메인(범위와 조합)**: `Attendance`를 저장값으로 복원하는 생성 메서드가 다음을 처음 상태(받은 칸 0, 수령일 없음)로 바꾼다.
     - 값 없음
     - 0~7 밖
     - 두 값이 서로 맞지 않음
- 시계가 거꾸로 가서 수령일이 오늘보다 미래인 경우는 **깨진 값으로 보지 않는다.** 스펙 5장대로 받을 수 없는 상태가 될 뿐이다.

### Alternatives
- **두 값을 JSON 문자열 하나로 저장**: 한 번에 쓰고 읽을 수 있지만, 기존 저장소(값마다 키 하나)와 모양이 달라진다. 깨졌을 때 어느 값이 깨졌는지 가리기도 어렵다.
- **날짜를 `Ticks`(long)나 정수(yyyyMMdd)로 저장**: 파싱은 쉽지만, PlayerPrefs에 long이 없고 사람이 레지스트리에서 읽고 고치기 어렵다. Play 테스트에서 저장값을 바꿔 보는 데 불리하다(ADR-6).
- **범위·조합 판단까지 저장소에서 하기**: 저장소 하나로 끝나지만 "저장소는 규칙을 판단하지 않는다"를 어긴다. 서버 저장소로 바꿀 때 같은 규칙을 다시 써야 하고, 스펙 6장의 "깨진 저장값" 검증을 EditMode로 하기 어렵다.

### Consequences
- 좋은 점: 깨진 값 규칙이 도메인에 있어서, PlayerPrefs 없이 EditMode로 모든 경우를 검사할 수 있다.
- 좋은 점: 서버로 바꿀 때 저장소 구현만 바꾸면 되고, 복원 규칙은 그대로 쓴다.
- 단점: 두 키를 따로 쓰므로, `SetInt`와 `SetString` 사이에서 앱이 꺼지면 두 값이 어긋날 수 있다. `Save()`를 한 번만 불러 그 가능성은 매우 낮다. 어긋나더라도 "서로 맞지 않음" 규칙에 걸려 처음 상태가 된다(스펙 5장이 허용한 예외).
- 단점: 저장소의 형식 검사(파싱 실패)는 EditMode로 검사하지 않는다(ADR-6).

---

## ADR-4. 보상 값을 둘 곳

- 상태: 제안

### Context
- 스펙 2장: 보상 값은 기획 데이터로 `Assets/07_Data`에 둔다. 정확히 7줄이고 양은 0보다 커야 한다. 어기면 **게임 시작 시 오류**로 알린다. 칸의 양과 아이콘은 이 데이터에서 읽는다.
- 업그레이드는 `[Serializable] UpgradeSpec` 목록을 담은 `UpgradeSpecTableSO`를 쓰고, `UpgradeManager.Awake`에서 검사해 예외를 던진다.

### Decision
- `[Serializable] AttendanceRewardSpec`(재화 종류 `CurrencyType`, 양 `double`)과, 그 목록을 담은 `AttendanceRewardTableSO`를 4.Domain에 둔다.
- 에셋은 `Assets/07_Data/AttendanceRewardTable.asset`이다. 시작 값은 스펙 2장 표(젬 10, 젬 20, 골드 100,000, 젬 50, 젬 100, 젬 500, 젬 1,000)다. **목록 순서가 곧 일차**다.
- **검사**: `AttendanceManager.Awake`가 테이블을 검사한다. 어기면 무엇이 틀렸는지 적어 예외를 던진다.
  - 테이블이 연결되지 않음
  - 7줄이 아님
  - 양이 0 이하
  - 정의되지 않은 재화 종류

  검사 규칙은 엔티티 생성 쪽(도메인)에 두어 EditMode로도 검사한다.
- 한 칸의 보상은 `Currency` 값 객체로 돌려준다. 받은 보상은 유스케이스가 그대로 `CurrencyManager.Add`에 넘긴다.
- **아이콘 그림은 SO에 넣지 않는다.** 재화 종류만 데이터에 두고, 골드·젬 그림(`UI_ic_gold`, `UI_ic_gem`)은 UI가 들고 있다가 재화 종류로 고른다.

### Alternatives
- **칸마다 그림까지 SO에 넣기**: 칸마다 다른 그림을 쓸 수 있지만, 스펙은 아이콘이 "골드/젬"뿐이다. 재화 종류와 그림이 어긋날 수 있다(골드 보상에 젬 그림).
- **`OnValidate`로 에디터 경고 추가(룰렛처럼)**: 입력 즉시 알 수 있지만, 스펙은 "게임 시작 시 오류"만 요구하고 업그레이드에도 없다. 같은 모양을 유지하려고 넣지 않는다.
- **코드에 상수로 7줄 적기**: 스펙 2장("코드에 직접 쓰지 않는다")을 어긴다.

### Consequences
- 좋은 점: `UpgradeSpecTableSO`와 같은 모양이라 검수하기 쉽다. 기획자가 코드를 고치지 않고 보상을 바꿀 수 있다.
- 좋은 점: 칸 표시와 실제 지급이 같은 데이터를 읽어 화면과 보상이 어긋나지 않는다.
- 단점: 값을 잘못 넣으면 Play를 눌러야 알 수 있다.
- 단점: 나중에 골드·젬이 아닌 보상(아이템 등)이 생기면 데이터 모양을 바꿔야 한다.

---

## ADR-5. 출석 창과 HUD 버튼의 화면 구성

- 상태: 제안

### Context
`UI_AttendancePopup.prefab`과 `HUD.prefab`을 읽어 확인한 내용이다.

```
UI_AttendancePopup  [Canvas, GraphicRaycaster, Image(어두운 배경)]
  Confetti
  Window
    TitleRibbon, TitleIcon, Title("출석체크")
    Days
      Slot1 ~ Slot6
        Highlight (off) ─ ReadyBg, Sparkle
        Day [TMP]  "1일차\n+100 골드" (예시 문구)
        Coin [Image]
        Amount [TMP]  "100"
        Check (off) ─ DoneCover, CheckIcon
    Slot7  ← Days 밖, Window 바로 아래
      Highlight (off) ─ ReadyGlow, Sparkle   ← ReadyBg 대신 ReadyGlow
      Panel, FxRays, FxGlow, Coin, FxSparkle, Day, Amount
      Check (off) ─ DoneCover, CheckIcon
    ClaimButton [Button] ─ Label
    CloseButton [Button]
    MessageText [TMP] "오늘 출석 보상을 받으세요."
HUD
  TopBar
    AttendanceButton [Button]
      Icon
      RedDot (off)
```

- 프리팹의 예시 상태가 칸마다 다르다. Slot1은 `Check`가 켜져 있고, Slot2는 `Highlight`가 켜져 있다.
- `DoneCover`는 `Check`의 자식이고, `ReadyBg`/`ReadyGlow`와 `Sparkle`은 `Highlight`의 자식이다. 자식들은 늘 켜져 있다.
- 출석 창 프리팹은 **아직 GameScene에 없다**(HUD만 있다).
- `CLAUDE.md`: 제공 프리팹과 자식 이름을 그대로 쓰고, 코드로 UI를 만들지 않는다. UI는 `Start`에서 구독하고 `OnDestroy`에서 해제한다.

### Decision
- **창 배치**: `UI_AttendancePopup` 프리팹을 GameScene의 `--- UI ---` 아래에 두고 **꺼 둔 채** 시작한다. 열기·닫기는 `SetActive`로 한다. 창은 자체 Canvas라서 HUD보다 위에 그려지도록 정렬 순서를 확인한다.
- **스크립트 위치**:
  - `UI_AttendancePopup`: 창 루트에 붙는다. `ClaimButton`, `CloseButton`, `MessageText`, 칸 7개를 연결한다.
  - `UI_AttendanceSlot`: Slot1~Slot7에 하나씩 붙는다. `Highlight`, `Check`, `Day`, `Coin`, `Amount`를 연결한다.
  - `UI_AttendanceButton`: HUD의 `AttendanceButton`에 붙는다. `RedDot`과 창(`UI_AttendancePopup`)을 연결한다.
- **칸 7개는 배열로 직접 연결한다.** Slot7이 `Days` 밖에 있으므로, 계층을 훑어 찾지 않는다.
- **칸 상태 표시는 부모 두 개만 끄고 켠다.**
  - 받은 칸: `Check` 켬 → `DoneCover`도 보인다.
  - 오늘 받을 칸: `Highlight` 켬 → `ReadyBg`(Slot7은 `ReadyGlow`)와 `Sparkle`도 보인다.
  - 아직 오지 않은 칸: 둘 다 끔.

  갱신할 때마다 **7칸 모두** 상태를 다시 정해, 프리팹의 예시 상태가 남지 않게 한다.
- **칸 문구**:
  - `Day`에는 "N일차"만 적는다.
  - `Amount`에는 양을 `NumberExtension.ToFormattedString`으로 적는다(100,000 → "100K"). HUD 골드 표시와 같은 방식이다.
  - `Coin`에는 재화 종류에 맞는 골드·젬 그림을 넣는다(ADR-4).
- **`MessageText` 문구**: 받을 수 있을 때와 받을 수 없을 때의 두 문구를 `UI_AttendancePopup`의 `[SerializeField]` 문자열로 둔다. 기본값은 "오늘 출석 보상을 받으세요."와 "오늘은 이미 받았어요."다. 시계 역행 때도 뒤 문구를 그대로 쓴다(스펙 5장).
- **`ClaimButton`**: `interactable`을 `ClaimAttendanceUseCase.CanExecute()`로 정한다. 누르면 `Execute()`가 다시 확인하므로, 화면이 늦게 바뀌었어도 두 번 받지 않는다(스펙 5장).
- **구독**: 창은 처음 켜질 때 `Start`에서 `OnAttendanceChanged`를 구독하고 `OnDestroy`에서 해제한다(`CLAUDE.md` 규칙). 꺼져 있는 동안 놓친 변경을 반영하도록 `OnEnable`에서도 한 번 갱신한다.
- **자동 열기는 `UI_AttendanceButton.Start`가 맡는다.** 창은 꺼져 있어 `Start`가 돌지 않기 때문이다. GameScene이 열릴 때 받을 수 있으면 창을 연다. 자정 이벤트로는 열지 않는다.
- 프리팹에만 있는 `Confetti`, Slot7의 `FxRays`/`FxGlow`/`FxSparkle`/`Panel`은 스펙에 없으므로 **건드리지 않는다**(켜진 그대로 둔다).

### Alternatives
- **필요할 때 프리팹을 `Instantiate`**: 씬이 가벼워지지만 프리팹 참조, 생성·파괴 관리가 늘어난다. 이미 있는 HUD처럼 씬에 두는 편이 검수하기 쉽다.
- **창 하나의 스크립트가 7칸의 자식을 모두 직접 연결(배열 5개)**: 파일은 하나 줄지만 연결할 칸이 35개가 되어 인스펙터에서 틀리기 쉽다. 칸 컴포넌트를 두면 칸마다 5개씩 같은 모양으로 연결한다.
- **`ReadyBg`, `Sparkle`, `DoneCover`까지 각각 끄고 켜기**: 스펙 문구와 글자 그대로 맞지만, Slot7에는 `ReadyBg`가 없어 칸마다 연결이 달라진다. 부모를 끄면 자식도 함께 안 보이므로 결과가 같다.
- **창의 `OnEnable`/`OnDisable`에서 구독**: 꺼져 있을 때 놓치는 일은 없지만 `CLAUDE.md`의 "Start에서 구독" 규칙과 달라진다.

### Consequences
- 좋은 점: 프리팹 이름을 그대로 쓰고 칸마다 같은 모양으로 연결해, 검수할 때 칸 하나만 보면 나머지도 같은지 알 수 있다.
- 좋은 점: 표시 결과는 스펙 3.2장과 같다(받은 칸에 `Check`·`DoneCover`, 오늘 칸에 `Highlight`·`ReadyBg`·`Sparkle`).
- 단점: 씬에 연결할 칸이 많다(칸 7개 × 5개 + 창 3개 + 버튼 2개). 하나라도 빠지면 Play에서야 드러난다.
- 단점: 처음 들어온 판단을 HUD 버튼이 맡으므로, HUD 버튼이 씬에서 빠지면 자동 열기도 사라진다.
- 단점: 메시지 문구가 씬(인스펙터)에 있어서, 문구를 바꾼 기록이 씬 파일의 변경으로 남는다.

---

## ADR-6. EditMode로 확인할 것과 Play로 확인할 것

- 상태: 제안

### Context
- 스펙 6장: 날짜 규칙은 EditMode로 검증한다. 게임 코드에 날짜 조작 디버그 기능은 넣지 않는다.
- 기존 테스트는 `Assets/01_Script/Tests/Editor/<도메인>/`에 있고, 4.Domain(값 객체, 엔티티, 명세)만 검사한다. 한국어 메서드 이름과 준비·실행·확인 주석을 쓴다.

### Decision
**EditMode** (`Assets/01_Script/Tests/Editor/Attendance/`) — 4.Domain만 검사한다. 날짜는 테스트에서 정해 넣는다.

| 대상 | 확인할 것 |
| --- | --- |
| 받기 규칙 | 처음 받기(1일차) / 같은 날 다시 받기 불가 / 하루 뒤 다음 칸 / 며칠 뒤에도 다음 칸 하나만 |
| 시계 역행 | 오늘 < 마지막 수령일이면 받을 수 없음 / 마지막 수령일 다음 날이 되면 받을 수 있음 |
| 7일 주기 | 7일차 받은 당일: 7칸 모두 받은 칸, 받을 수 없음 / 다음 날: 판이 비고 1일차가 오늘 칸 / 받으면 받은 칸 1 |
| 칸 상태 | 받은 칸 수와 오늘 날짜에 따라 Claimed / Ready / Waiting이 맞게 나옴 |
| 깨진 저장값 복원 | 값 없음, -1, 8, 받은 칸 3 + 수령일 없음, 받은 칸 0 + 수령일 있음 → 모두 처음 상태 |
| 보상 테이블 검사 | 6줄·8줄, 양 0, 양 음수 → 예외 / 시작 값 7줄 → 통과 |
| 받은 보상 | 3일차를 받으면 `Currency(Gold, 100000)`을 돌려줌 |

**Play** (GameScene) — 매니저, 저장소, UI, 씬 연결을 사람이 확인한다.

| 확인할 것 | 방법 |
| --- | --- |
| 버튼으로 창 열기·닫기, 7칸의 일차·아이콘·양이 데이터와 같음 | 그대로 Play |
| 처음 들어올 때 자동 열기 / 받은 뒤 다시 들어오면 열리지 않음 | 로그인 후 GameScene 진입, Play 재시작 |
| 받기: 칸 체크, `ClaimButton` 비활성, 안내 문구, HUD 재화 증가, 창 유지 | `ClaimButton` 누르기 |
| RedDot 켜고 끄기 | 받기 전후 비교 |
| 저장 유지, 계정마다 따로 | Play 재시작, 다른 이메일로 로그인 |
| 다음 날, 7일차 다음 날 판 비우기 | 저장값 `LastClaimDate`를 어제로 바꾸고 Play (Windows 레지스트리의 에디터 PlayerPrefs) |
| 켜 둔 채 자정 | PC 시계를 23:59:50으로 맞추고 창을 열어 두기 → 자정에 갱신, 자동으로 다시 열리지 않음 |
| 깨진 저장값 | 저장값을 `abc`나 `9`로 바꾸고 Play → 1일차를 받을 수 있음 |
| 보상 테이블 오류 | SO에서 한 줄 지우고 Play → 시작 시 예외 |
| 로그인 없이 GameScene | GameScene을 바로 Play → LoginScene으로 이동 |

### Alternatives
- **매니저·저장소까지 EditMode로 검사(PlayerPrefs 사용)**: 더 많이 자동화되지만, 테스트가 실제 PlayerPrefs를 쓰고 지워 개발 중인 저장값을 건드린다. 기존 테스트도 도메인만 검사한다.
- **PlayMode 테스트로 화면까지 자동화**: 회귀를 잡기 좋지만 이 프로젝트에 PlayMode 테스트 구성이 없고, 씬 연결 확인은 사람 눈으로 하는 편이 빠르다.
- **게임 안에 날짜 바꾸기 버튼(디버그 기능)**: Play 확인이 쉬워지지만 스펙 6장이 금지한다.

### Consequences
- 좋은 점: 스펙 6장이 요구한 날짜 규칙과 깨진 값을 모두 자동 테스트로 검사한다. `4.Domain`을 고치면 도는 기존 Stop 훅과도 맞는다.
- 단점: 저장소의 파싱, 매니저의 자정 감지, 씬 연결은 자동 테스트가 없어 Play로만 확인한다.
- 단점: 날짜가 걸린 Play 확인은 PC 시계나 레지스트리를 바꿔야 해서 번거롭다.

---

## 스펙과 맞춰 볼 것 (스펙은 고치지 않음)
- **Slot7의 이름 차이**: 스펙 3.2장은 오늘 칸에 `ReadyBg`를 켠다고 적었지만, Slot7에는 `ReadyBg`가 없고 `ReadyGlow`가 있다. ADR-5처럼 `Highlight`만 끄고 켜면 결과는 같다. 스펙에 "Slot7은 `ReadyGlow`"라고 적을지 정해 주세요.
- **칸 배경 그림**: `03_Sprite/UI/Attendance`에 `Attend_DayCell_Done/Ready/Wait` 그림이 있다. 스펙에는 칸 배경을 바꾸는 규칙이 없어서 ADR에는 넣지 않았다. 상태에 따라 칸 배경도 바꿔야 한다면 스펙 3.2장에 추가가 필요하다.
