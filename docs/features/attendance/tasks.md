# 출석체크 작업 목록

- 근거: [spec-fixed.md](spec-fixed.md), [adr.md](adr.md)
- 나누는 기준: 태스크 하나를 끝내면 **Play에서 달라진 화면을 하나 이상** 볼 수 있다. 계층별(Domain만, Repository만)로 나누지 않는다.
- 순서: 번호 순서대로 만든다. 뒤 태스크는 앞 태스크가 끝난 상태를 전제로 한다.
- 완료 조건은 **EditMode 테스트**(`Assets/01_Script/Tests/Editor/Attendance`)와 **Play로 확인**(GameScene)으로 나누고 Given-When-Then으로 쓴다.
- 지나가는 계층: 1.Presentation(UI) / 2.UseCase / 3.Manager / 4.Domain / 5.Repository / 씬·에셋

---

## 이번에 만들지 않는 것

### 스펙 7장(범위 밖)
- 연속 출석과 연속 보너스
- 빠진 날 보상 보충
- 서버 시간 확인과 시계 조작 방지
- 출석 외 젬 사용처(상점 등)

### 만들다 보면 더하고 싶어질 것 (스펙·ADR에 없음)
| 더하고 싶어질 것 | 하지 않는 이유 |
| --- | --- |
| 칸 상태에 따라 칸 배경 그림 바꾸기(`Attend_DayCell_Done/Ready/Wait`) | 스펙 3.2장은 오브젝트 켜고 끄기만 정했다. 필요하면 스펙에 먼저 추가한다. |
| 받을 때 연출(`Confetti` 재생, 칸 튕기기, 재화 숫자 올라가기, 효과음) | 스펙 3.3장: 받은 칸 표시로 바뀌는 것 외의 연출은 없다. |
| Slot7의 `FxRays`/`FxGlow`/`FxSparkle`, `Confetti`를 상태에 따라 끄고 켜기 | 스펙에 없다. ADR-5대로 켜진 그대로 둔다. |
| 창 열기·닫기 애니메이션(DOTween 등) | 스펙에 없다. `SetActive`로만 연다. |
| 바깥(어두운 배경) 터치나 뒤로 가기 키로 창 닫기 | 스펙 3.3장: 닫기는 `CloseButton`으로 한다. |
| 다음 출석까지 남은 시간 표시 | 스펙에 없다. |
| `ClaimButton` 라벨 바꾸기("받기 완료" 등) | 스펙은 비활성화와 `MessageText` 안내만 정했다. |
| 받은 뒤 창 자동 닫기 | 스펙 3.3장: 받은 뒤에도 창을 열어 둔다. |
| 게임 안 날짜 바꾸기 버튼, 출석 초기화 버튼 | 스펙 6장: 날짜 조작 디버그 기능은 넣지 않는다. |
| 시계 이상 안내 문구 | 스펙 5장: 시계 이상을 따로 안내하지 않는다. |
| 시계 인터페이스(`IClock`), 서비스 패턴(`IAttendanceService`) | ADR-1, ADR-2에서 고르지 않았다. |
| 보상 테이블 `OnValidate` 에디터 경고 | ADR-4에서 고르지 않았다. 시작 시 예외만 둔다. |
| 매니저·저장소 EditMode 테스트, PlayMode 자동 테스트 | ADR-6: EditMode는 4.Domain만 검사한다. |
| 골드·젬 외 보상(아이템 등), 칸마다 다른 그림 | 스펙 2장 보상은 골드·젬뿐이다(ADR-4). |
| 로그아웃, 계정 전환 UI | 출석 범위가 아니다. 계정 전환 확인은 LoginScene으로 한다. |

---

## 1. 출석 버튼을 누르면 출석 창이 열리고 닫힌다

### 설명
출석 창 프리팹을 GameScene에 두고, HUD의 `AttendanceButton`으로 열고 `CloseButton`으로 닫는다. 칸 내용과 상태는 아직 프리팹의 예시 그대로다.

- 씬: `UI_AttendancePopup` 프리팹을 `--- UI ---` 아래에 두고 꺼 둔다. 창의 Canvas 정렬 순서가 HUD보다 위인지 확인한다.
- `UI_AttendanceButton`: `AttendanceButton`에 붙여 창을 연결하고, 누르면 창을 켠다.
- `UI_AttendancePopup`: 창 루트에 붙여 `CloseButton`을 연결하고, 누르면 창을 끈다.

### 지나가는 계층
1.Presentation, 씬

### 완료 조건 — EditMode 테스트
- 없음. 이 태스크에는 4.Domain 코드가 없다.

### 완료 조건 — Play로 확인
- [ ] **Given** 로그인 후 GameScene에 들어왔다 **When** 화면을 본다 **Then** 출석 창은 보이지 않고 HUD만 보인다.
- [ ] **Given** 출석 창이 닫혀 있다 **When** HUD의 `AttendanceButton`을 누른다 **Then** 출석 창이 HUD 위에 열린다.
- [ ] **Given** 출석 창이 열려 있다 **When** `CloseButton`을 누른다 **Then** 창이 닫히고 HUD가 다시 보인다.
- [ ] **Given** 창을 한 번 열고 닫았다 **When** `AttendanceButton`을 다시 누른다 **Then** 창이 다시 열린다(여러 번 반복해도 같다).
- [ ] **Given** 출석 창이 열려 있다 **When** 세로 화면(1080×2400)에서 본다 **Then** 창과 7칸, 버튼이 화면 안에 깨지지 않고 보인다.

---

## 2. 출석 창의 7칸에 보상 데이터가 보인다

### 설명
보상 SO 테이블을 만들고, 7칸에 일차·아이콘·양을 데이터에서 읽어 표시한다. 잘못된 테이블은 게임 시작 시 오류로 막는다. 칸 상태(받은 칸, 오늘 칸)는 아직 모두 "아직 오지 않은 칸"으로 보인다.

- 4.Domain: `AttendanceRewardSpec`, `AttendanceRewardTableSO`, 보상 테이블 검사 규칙(7줄, 양 > 0, 정의된 재화 종류), 칸 보상을 `Currency`로 돌려주기
- 에셋: `Assets/07_Data/AttendanceRewardTable.asset`(젬 10, 젬 20, 골드 100,000, 젬 50, 젬 100, 젬 500, 젬 1,000)
- 3.Manager: `AttendanceManager`(`Awake`에서 테이블 검사, 로그인 확인 → 없으면 LoginScene), 칸 보상 조회. `--- Manager ---` 아래에 둔다.
- 1.Presentation:
  - `UI_AttendanceSlot`을 Slot1~Slot7에 붙인다(`Highlight`, `Check`, `Day`, `Coin`, `Amount` 연결).
  - `UI_AttendancePopup`에 칸 7개를 배열로 연결한다.
  - `Day` = "N일차", `Amount` = `ToFormattedString`, `Coin` = 골드·젬 그림
  - 갱신할 때 7칸 모두 `Highlight`, `Check`를 끈다(프리팹 예시 상태 지우기).

### 지나가는 계층
1.Presentation, 3.Manager, 4.Domain, 에셋·씬

### 완료 조건 — EditMode 테스트
- [ ] **Given** 스펙 2장의 7줄 테이블 **When** 검사한다 **Then** 통과한다.
- [ ] **Given** 6줄 또는 8줄 테이블 **When** 검사한다 **Then** 예외가 나고 메시지에 줄 수가 적혀 있다.
- [ ] **Given** 양이 0이거나 음수인 줄이 있는 테이블 **When** 검사한다 **Then** 예외가 난다.
- [ ] **Given** 시작 값 테이블 **When** 3일차 보상을 묻는다 **Then** `Currency(Gold, 100000)`이다.
- [ ] **Given** 시작 값 테이블 **When** 7일차 보상을 묻는다 **Then** `Currency(Gem, 1000)`이다.

### 완료 조건 — Play로 확인
- [ ] **Given** 로그인 후 GameScene **When** 출석 창을 연다 **Then** 칸마다 "1일차" ~ "7일차"가 보인다.
- [ ] **Given** 출석 창이 열려 있다 **When** 칸의 아이콘과 양을 본다 **Then** 3일차만 골드 그림에 "100K"이고, 나머지는 젬 그림에 10, 20, 50, 100, 500, "1K"이다.
- [ ] **Given** 출석 창이 열려 있다 **When** 7칸을 본다 **Then** 어떤 칸에도 `Check`와 `Highlight`가 켜져 있지 않다(프리팹 예시 상태가 남지 않음).
- [ ] **Given** SO에서 1일차 양을 15로 바꿨다 **When** Play로 창을 연다 **Then** 1일차 양이 15로 보인다.
- [ ] **Given** SO에서 한 줄을 지웠다 **When** Play를 누른다 **Then** Console에 줄 수가 틀렸다는 예외가 뜬다(확인 뒤 되돌린다).
- [ ] **Given** 로그인하지 않았다 **When** GameScene을 바로 Play한다 **Then** LoginScene으로 이동한다.

---

## 3. 처음 출석을 받으면 칸이 체크되고 보상이 들어온다

### 설명
처음 접속한 계정이 1일차를 받는 흐름을 만든다. 오늘 받을 칸을 강조하고, `ClaimButton`으로 받으면 기록을 저장한 뒤 재화를 더한다. 같은 날 다시 받을 수 없고, 다시 켜도 기록이 유지된다.

- 4.Domain:
  - `Attendance` 엔티티(받은 칸 수, 마지막 수령일)
  - `IReadOnlyAttendance`, `AttendanceSlotState`
  - 규칙: `CanClaim(today)`, `GetSlotState(index, today)`, `TryClaim(today, out Currency reward)`
  - `IAttendanceRepository`
- 5.Repository: `PlayerPrefsAttendanceRepository`(이메일 키, 받은 칸 수 정수, 수령일 `yyyy-MM-dd`, `Save()` 한 번)
- 3.Manager: `Awake`에서 불러오기, 오늘 날짜(`DateTime.Now.Date`) 보관, `TryClaim`(저장 후 `OnAttendanceChanged`)
- 2.UseCase: `ClaimAttendanceUseCase`(`CanExecute`, `Execute` = 기록 저장 → `CurrencyManager.Add`)
- 1.Presentation:
  - 칸 상태 표시(받은 칸 `Check`, 오늘 칸 `Highlight`)
  - `ClaimButton`의 `interactable` = `CanExecute()`
  - `MessageText` 두 문구(`[SerializeField]`)
  - 창은 `Start`에서 구독, `OnDestroy`에서 해제, `OnEnable`에서 갱신

### 지나가는 계층
1.Presentation, 2.UseCase, 3.Manager, 4.Domain, 5.Repository

### 완료 조건 — EditMode 테스트
- [ ] **Given** 받은 적 없는 출석(받은 칸 0, 수령일 없음) **When** 오늘 받을 수 있는지 묻는다 **Then** 받을 수 있고, 1번 칸이 Ready, 나머지는 Waiting이다.
- [ ] **Given** 받은 적 없는 출석 **When** 2026-12-20에 받는다 **Then** 성공하고, 받은 칸 1, 마지막 수령일 2026-12-20, 보상 `Currency(Gem, 10)`이다.
- [ ] **Given** 2026-12-20에 1일차를 받았다 **When** 같은 날 다시 받는다 **Then** 실패하고 값이 바뀌지 않는다.
- [ ] **Given** 2026-12-20에 1일차를 받았다 **When** 같은 날 칸 상태를 묻는다 **Then** 1번 칸 Claimed, 나머지 Waiting이고 Ready인 칸이 없다.

### 완료 조건 — Play로 확인
- [ ] **Given** 처음 로그인한 이메일 **When** 출석 창을 연다 **Then** 1일차 칸에 `Highlight`(`ReadyBg`, `Sparkle`)가 켜지고, `ClaimButton`이 활성이며, "오늘 출석 보상을 받으세요."가 보인다.
- [ ] **Given** 1일차를 받을 수 있다 **When** `ClaimButton`을 누른다 **Then** 1일차 칸이 `Check`(`DoneCover`)로 바뀌고, HUD 젬이 10 늘며, 창은 열린 채로 남는다.
- [ ] **Given** 방금 받았다 **When** 창을 본다 **Then** `ClaimButton`이 비활성이고, "오늘은 이미 받았어요."가 보인다.
- [ ] **Given** 오늘 이미 받았다 **When** 창을 닫았다가 다시 연다 **Then** 같은 상태(1일차 체크, 버튼 비활성, 이미 받았다는 안내)다.
- [ ] **Given** 오늘 이미 받았다 **When** Play를 끄고 다시 켠 뒤 창을 연다 **Then** 1일차가 체크된 채이고 다시 받을 수 없으며, HUD 젬도 유지된다.
- [ ] **Given** A 이메일로 오늘 받았다 **When** 다른 B 이메일로 로그인해 창을 연다 **Then** B는 1일차를 받을 수 있다.

---

## 4. 날짜가 바뀌면 다음 칸을 받고, 7일차 다음 날 판이 비워진다

### 설명
날짜에 따른 규칙을 모두 채운다. 다음 날·며칠 뒤에는 다음 칸 하나를 받는다. 7일차를 받은 당일에는 7칸이 모두 체크된 판을 보여 주고, 다음 날 판을 비운다. 시계가 거꾸로 가면 받을 수 없다. 깨진 저장값은 처음 상태로 본다.

- 4.Domain:
  - 누적 출석(다음 칸 하나)과 7일 주기·판 비우기 규칙
  - 시계 역행(오늘 < 마지막 수령일이면 받을 수 없음)
  - 저장값 복원 규칙(값 없음, 0~7 밖, 두 값이 서로 맞지 않음 → 처음 상태)
- 5.Repository: 형식 검사(정수·날짜로 못 바꾸면 "값 없음"으로 돌려줌)
- 1.Presentation: 시계 역행 때 버튼 비활성과 "오늘은 이미 받았어요." 안내. 기존 표시로 처리되는지 확인한다.

### 지나가는 계층
4.Domain, 5.Repository, 3.Manager(복원 연결), 1.Presentation(확인)

### 완료 조건 — EditMode 테스트
- [ ] **Given** 2026-12-20에 1일차를 받았다 **When** 2026-12-21에 묻는다 **Then** 받을 수 있고 2번 칸이 Ready다. 받으면 보상은 `Currency(Gem, 20)`이다.
- [ ] **Given** 2026-12-20에 2일차를 받았다 **When** 2026-12-25에 받는다 **Then** 3일차(골드 100,000)를 받고, 받은 칸은 3이다(빠진 날 보상 없음).
- [ ] **Given** 2026-12-20에 7일차를 받았다(받은 칸 7) **When** 같은 날 칸 상태를 묻는다 **Then** 7칸 모두 Claimed이고 받을 수 없다.
- [ ] **Given** 2026-12-20에 7일차를 받았다 **When** 2026-12-21에 묻는다 **Then** 7칸 모두 비워지고 1번 칸이 Ready다. 받으면 받은 칸 1, 보상 `Currency(Gem, 10)`이다.
- [ ] **Given** 마지막 수령일 2026-12-20 **When** 2026-12-19에 묻는다 **Then** 받을 수 없고 Ready인 칸이 없다.
- [ ] **Given** 마지막 수령일 2026-12-20, 시계가 2026-12-19로 갔었다 **When** 2026-12-21에 묻는다 **Then** 받을 수 있다.
- [ ] **Given** 저장값이 없음 / 받은 칸 -1 / 받은 칸 8 **When** 복원한다 **Then** 모두 처음 상태(받은 칸 0, 수령일 없음)다.
- [ ] **Given** 받은 칸 3 + 수령일 없음 / 받은 칸 0 + 수령일 2026-12-20 **When** 복원한다 **Then** 모두 처음 상태다.
- [ ] **Given** 받은 칸 3 + 수령일 2026-12-20(오늘보다 미래인 경우 포함) **When** 복원한다 **Then** 값이 그대로 유지된다(깨진 값으로 보지 않음).

### 완료 조건 — Play로 확인
저장값은 Windows 레지스트리의 에디터 PlayerPrefs(`<이메일>_Attendance_ClaimedCount`, `<이메일>_Attendance_LastClaimDate`)를 바꿔 확인한다. Play를 끈 상태에서 바꾼다.

- [ ] **Given** 1일차를 받고 수령일을 어제로 바꿨다 **When** Play로 창을 연다 **Then** 1일차 체크, 2일차 `Highlight`, `ClaimButton` 활성이다. 받으면 HUD 젬이 20 는다.
- [ ] **Given** 받은 칸 2, 수령일을 5일 전으로 바꿨다 **When** 3일차를 받는다 **Then** HUD 골드가 100,000 늘고 3칸이 체크된다.
- [ ] **Given** 받은 칸 6, 수령일 어제 **When** 7일차를 받는다 **Then** 7칸 모두 체크되고, 버튼 비활성, 이미 받았다는 안내가 보인다.
- [ ] **Given** 받은 칸 7, 수령일 어제 **When** Play로 창을 연다 **Then** 7칸이 비워지고 1일차가 `Highlight`이며 받을 수 있다.
- [ ] **Given** 수령일을 내일로 바꿨다(시계 역행과 같은 상태) **When** 창을 연다 **Then** 버튼 비활성, "오늘은 이미 받았어요."가 보이고 Ready인 칸이 없다.
- [ ] **Given** 받은 칸을 `9`로, 또는 수령일을 `abc`로 바꿨다 **When** 창을 연다 **Then** 처음 상태로 보이고 1일차를 받을 수 있다.

---

## 5. RedDot과 자동 열기, 켜 둔 채 자정 갱신

### 설명
HUD에서 받을 보상이 있는지 알려 주고, 처음 들어올 때 자동으로 창을 연다. 게임을 켜 둔 채 자정이 지나면 RedDot과 열린 창을 바로 갱신한다.

- 3.Manager: `Update`에서 `DateTime.Now.Date`가 들고 있는 날짜와 다르면(앞이든 뒤든) 날짜를 바꾸고 `OnAttendanceChanged`를 알린다.
- 1.Presentation(`UI_AttendanceButton`):
  - `RedDot` 연결. 받을 수 있을 때만 켠다(`Start` 구독, `OnDestroy` 해제).
  - `Start`에서 받을 수 있으면 창을 연다. 자정 이벤트로는 열지 않는다.

### 지나가는 계층
1.Presentation, 3.Manager

### 완료 조건 — EditMode 테스트
- 새로 추가할 것은 없다. 자정 감지는 매니저에 있어 Play로 확인한다(ADR-6). 받을 수 있는지 판단하는 규칙은 태스크 3·4의 테스트가 이미 검사한다.

### 완료 조건 — Play로 확인
- [ ] **Given** 오늘 받을 보상이 있는 계정 **When** 로그인 후 GameScene에 들어온다 **Then** 출석 창이 자동으로 열리고, HUD `RedDot`이 켜져 있다.
- [ ] **Given** 자동으로 열린 창에서 받았다 **When** 창을 본다 **Then** HUD `RedDot`이 바로 꺼진다.
- [ ] **Given** 오늘 이미 받은 계정 **When** Play를 다시 켜 GameScene에 들어온다 **Then** 창이 자동으로 열리지 않고 `RedDot`도 꺼져 있다.
- [ ] **Given** 오늘 받았고 창을 열어 둔 채 PC 시계를 23:59:50으로 맞췄다 **When** 자정이 지난다 **Then** 다음 칸이 `Highlight`가 되고, `ClaimButton`이 활성, 안내가 "오늘 출석 보상을 받으세요."로 바뀌며, `RedDot`이 켜진다.
- [ ] **Given** 오늘 받았고 창을 닫아 둔 채 위처럼 자정을 넘긴다 **When** 자정이 지난다 **Then** `RedDot`만 켜지고 창은 자동으로 열리지 않는다.
- [ ] **Given** 받을 수 있는 상태에서 PC 시계를 마지막 수령일보다 과거로 돌렸다 **When** 몇 초 기다린다 **Then** `RedDot`이 꺼지고, 열린 창의 버튼이 비활성이 된다(확인 뒤 시계를 되돌린다).
