# ADR: 공지사항 구조

- 근거 스펙: [spec-fixed.md](spec-fixed.md)
- 작성일: 2026-12-21
- 모든 결정의 상태는 「확정」이다(2026-12-21).

| # | 결정 | 상태 |
| --- | --- | --- |
| ADR-1 | 출석·업그레이드와 같은 모양(엔티티, 매니저, 저장소, UI)으로 만든다. 유스케이스는 두지 않는다 | 확정 |
| ADR-2 | 공지는 Supabase 저장소가 읽고, 첫 읽기와 5분 갱신은 매니저의 `Update` 타이머가 맡는다. 실패는 매니저가 잡아 엔티티에 적는다 | 확정 |
| ADR-3 | 읽은 공지 `id`는 PlayerPrefs에 쉼표로 이어 저장한다. 형식 검사는 저장소, 삭제된 `id` 무시는 도메인이 한다 | 확정 |
| ADR-4 | 갱신 주기는 `Assets/07_Data`의 SO에 두고 매니저 `Awake`에서 검사한다 | 확정 |
| ADR-5 | 공지 창 두 개는 씬의 새 Canvas 아래에 꺼 둔다. 목록 줄은 `PoolFactory`로 만들고, 목록 창이 상세 창을 연다 | 확정 |
| ADR-6 | 종류·순서·안 읽음·저장값 복원은 EditMode로, 통신·갱신·화면은 Play로 확인한다 | 확정 |

---

## ADR-1. 출석·업그레이드와 같은 모양으로 만든다

- 상태: 확정

### Context
- 공지는 "서버에서 받아 화면에 보이고, 계정마다 읽음 기록이 남는 데이터"다. `.claude/rules/outgame.md`의 아웃게임 계층(1.Presentation → 2.UseCase → 3.Manager → 4.Domain ← 5.Repository)이 다루는 대상과 같다.
- 출석과 달리 **다른 도메인과 함께 움직이는 일이 없다.** 공지를 읽어도 재화나 업그레이드가 바뀌지 않는다. 바뀌는 상태는 "읽음 표시" 하나다.
- 지금 공지 코드는 시험용 세 개뿐이다.
  - `OutGame/Notice/NoticeDTO.cs`: `id`, `title`만 있다.
  - `OutGame/Notice/SupabaseNoticeTest.cs`: `Start`에서 읽어 로그를 찍는다.
  - `Core/Server/SupabaseApi.cs`: `GetAllAsync<T>`가 부를 때마다 Supabase `Client`를 만들어 테이블 전체를 읽는다.
- 이 코드는 사람이 받아서 읽고 검수한다. 이미 읽어 본 출석과 모양이 같아야 검수할 수 있다.

### Decision
아웃게임 도메인 `Notice`를 기존 폴더에 맞춰 정리하고, 출석과 같은 구성 요소로 만든다.

```
Assets/01_Script/OutGame/Notice/
    3.Manager/
        NoticeManager.cs                 첫 읽기·5분 갱신, 공지판 보관, 읽음 처리, 변경 알림
    4.Domain/
        Notice.cs                        값 객체: id, 제목, 종류, 내용(+ 한 줄 요약)
        NoticeType.cs                    종류 enum (Notice, Event, Update)과 문자열 → 종류, 종류 → 태그 문구 변환
        NoticeBoard.cs                   엔티티: 공지 목록(id 내림차순) + 읽은 id + 불러오기 상태
        IReadOnlyNoticeBoard.cs          UI에 넘기는 읽기 전용 인터페이스
        NoticeSettingsSO.cs              갱신 주기(초)
        INoticeRepository.cs             공지 목록 읽기 약속
        INoticeReadRepository.cs         읽음 기록 저장 약속
    5.Repository/
        NoticeDto.cs                     지금의 NoticeDTO.cs를 옮기고 type, description을 더함
        SupabaseNoticeRepository.cs      SupabaseApi로 읽어 Notice로 바꿈
        PlayerPrefsNoticeReadRepository.cs
Assets/01_Script/UI/Notice/
    UI_NoticeButton.cs                   HUD 버튼: 목록 열기, RedDot
    UI_NoticePopup.cs                    목록 창: 줄 만들기, ErrorText, CloseButton, 상세 열기
    UI_NoticeItem.cs                     목록 한 줄: 태그, 제목, 한 줄 내용, UnreadDot, 누름
    UI_NoticeDetailPopup.cs              상세 창: 태그, 제목, 본문, ListButton, CloseButton
```

| 구성 요소 | 맡는 일 | 닮은 기존 코드 |
| --- | --- | --- |
| `Notice` (값 객체) | 생성자에서 `null` 제목·내용을 빈 문자열로, 알 수 없는 종류 문자열을 `NoticeType.Notice`로 바꾼다. `Summary`는 내용의 줄바꿈을 공백으로 바꾼 한 줄이다. | `Currency` |
| `NoticeBoard` (엔티티) | 공지 목록을 `id` 내림차순으로 들고, 읽은 `id` 집합을 들고, "이 공지를 안 읽었나", "안 읽은 공지가 있나", "`ErrorText`를 켜나"를 계산한다. 상태는 `Replace(공지들)`, `MarkLoadFailed()`, `TryMarkAsRead(id)`로만 바뀐다. | `Attendance` / `IReadOnlyAttendance` |
| `NoticeManager` | `Awake`에서 설정 검사, 로그인 확인, 저장소 생성, 읽음 기록 복원을 한다. `Update`에서 5분마다 읽는다(ADR-2). 읽음 처리 뒤 저장하고, 목록이나 읽음이 바뀌면 `OnNoticeChanged`로 알린다. | `AttendanceManager` |
| `SupabaseNoticeRepository` | `SupabaseApi.GetAllAsync<NoticeDto>()`로 읽어 `Notice` 목록으로 바꾼다. 순서나 규칙은 판단하지 않는다. | `ServerUpgradeSpecRepository` |
| `PlayerPrefsNoticeReadRepository` | 이메일을 붙인 키로 읽은 `id`를 저장하고 불러온다(ADR-3). | `PlayerPrefsAttendanceRepository` |

- **유스케이스는 두지 않는다.** 읽음 처리는 공지 도메인 하나만 바꾸는 단순한 쓰기다. `outgame.md`의 예외("도메인 하나만 바꾸는 단순한 쓰기는 유스케이스 없이 Manager를 바로 부른다")에 따라 `UI_NoticeDetailPopup`이 `NoticeManager.MarkAsRead(id)`를 바로 부른다.
- `SupabaseNoticeTest.cs`는 지운다. `NoticeDTO.cs`는 `5.Repository/NoticeDto.cs`로 옮기면서 이름을 기존 `UpgradeSpecDto`에 맞춘다. 옮길 때 `.meta`도 함께 옮겨 GUID를 유지한다.
- `SupabaseApi.cs`는 고치지 않는다.

### Alternatives
- **매니저 하나에 정렬·안 읽음 규칙까지 넣기**: 파일은 줄지만 스펙 6장의 EditMode 검증(종류 변환, 순서, 안 읽음, 깨진 저장값)을 하려면 매니저를 띄워야 한다. 출석과 모양도 달라진다.
- **읽음 처리용 `ReadNoticeUseCase` 만들기**: 출석과 파일 구성이 더 비슷해지지만, 유스케이스가 매니저 메서드 하나만 부르는 껍데기가 된다. `outgame.md`의 예외가 바로 이 경우다.
- **UI가 `SupabaseApi`를 직접 부르기(`SupabaseNoticeTest`를 키우기)**: 가장 빠르지만 HUD `RedDot`과 목록 창이 같은 데이터를 따로 읽게 되고, 갱신 타이머가 창이 꺼지면 멈춘다.

### Consequences
- 좋은 점: 출석을 읽어 본 사람은 같은 순서(엔티티 → 매니저 → 저장소 → UI)로 검수할 수 있다.
- 좋은 점: 종류 변환, 순서, 안 읽음 계산이 4.Domain에 모여 있어 Supabase 없이 EditMode로 검사할 수 있다.
- 단점: 작은 기능치고 파일이 많다(아웃게임 11개, UI 4개).
- 단점: 출석에는 있는 유스케이스가 공지에는 없어서, "왜 여기만 없나"를 이 ADR로 설명해야 한다.

---

## ADR-2. 공지 읽기와 5분 갱신

- 상태: 확정

### Context
- 스펙 1장: GameScene에 들어오면 바로 읽고, 그 뒤 **5분마다** 다시 읽는다. 성공과 실패에 관계없이 **마지막 시도부터** 5분을 센다. 버튼을 누를 때는 다시 읽지 않는다.
- 스펙 5장: 실패했을 때 받은 목록이 있으면 그대로 두고, 받은 적이 없으면 `ErrorText`를 켠다. 첫 읽기 전에 창을 열면 빈 목록에 `ErrorText`를 끈다.
- `SupabaseApi.GetAllAsync<T>`는 `UniTask`이고, 실패하면 예외를 던진다. 끝나기를 기다리는 동안 씬이 바뀌어 매니저가 파괴될 수 있다.
- `AttendanceManager`는 이미 `Update`로 날짜를 감지한다.

### Decision
- **읽는 곳**: `INoticeRepository.LoadAllAsync()`가 `UniTask<IReadOnlyList<Notice>>`를 돌려준다. 구현인 `SupabaseNoticeRepository`가 `SupabaseApi.GetAllAsync<NoticeDto>()`를 부르고, DTO 한 줄씩 `new Notice(dto.Id, dto.Title, dto.Type, dto.Description)`로 바꾼다. 실패하면 예외를 그대로 올린다.
- **순서**: `id` 내림차순 정렬은 `NoticeBoard.Replace`가 한다. 서버 쿼리(`Order`)에 맡기지 않는다.
- **타이머**: `NoticeManager.Update`가 `Time.realtimeSinceStartup`이 `_nextLoadTime`을 넘으면 읽기를 시작한다.
  - 읽기를 **시작하는 순간** `_nextLoadTime = 지금 + 갱신 주기`로 정한다. 이것이 스펙의 "마지막 시도부터"다.
  - `Awake`에서 `_nextLoadTime = 0`으로 두어, 첫 `Update`에서 바로 첫 읽기가 시작된다.
  - 읽는 중(`_isLoading`)이면 새로 시작하지 않는다. 읽기가 5분보다 오래 걸려도 겹치지 않는다.
  - 시간 배율(`Time.timeScale`)과 관계없이 실제 시간으로 센다.
- **결과 처리**: 읽기는 `async UniTaskVoid LoadAsync()`로 하고 `Update`에서 `.Forget()`으로 부른다.
  - 끝난 뒤 매니저가 이미 파괴되었으면(`this == null`) 아무것도 하지 않는다.
  - 성공하면 `NoticeBoard.Replace(목록)` 뒤에 `OnNoticeChanged`를 알린다.
  - 예외가 나면 `Debug.LogWarning`으로 남기고, `NoticeBoard.MarkLoadFailed()` 뒤에 `OnNoticeChanged`를 알린다. 목록은 그대로 둔다.
- **불러오기 상태는 엔티티가 든다.** `NoticeBoard`에 `HasLoaded`(한 번이라도 성공)와 `LastLoadFailed`를 두고, `ShowsError => !HasLoaded && LastLoadFailed`로 계산한다. 첫 읽기 전에는 둘 다 `false`라서 `ErrorText`가 꺼진다.

### Alternatives
- **`UniTask.Delay(5분)` 반복 루프**: 타이머 변수가 없어지지만, 파괴 시 취소 토큰을 챙겨야 한다. 기존 매니저에는 이런 루프가 없다.
- **`InvokeRepeating`**: 짧지만 문자열 메서드 이름에 기대고, 읽는 중 겹침을 따로 막아야 한다.
- **끝난 시점부터 5분 세기**: 응답이 늦을 때 간격이 늘어난다. 스펙의 "마지막 시도부터"와 다르다.
- **서버에서 정렬(`Order("id", Descending)`)**: 통신량은 같고 코드가 짧지만, `SupabaseApi.GetAllAsync`를 고쳐야 하고 정렬을 EditMode로 검사할 수 없다.

### Consequences
- 좋은 점: 타이머, 겹침 방지, 실패 처리가 매니저 한 곳에 있다. 화면은 `OnNoticeChanged` 하나만 구독하면 된다.
- 좋은 점: `ErrorText` 조건이 엔티티에 있어 EditMode로 검사한다.
- 단점: `SupabaseApi`가 부를 때마다 `Client`를 새로 만든다. 5분 간격이라 비용은 작지만 연결을 재사용하지 않는다.
- 단점: 앱이 백그라운드에 있는 동안은 `Update`가 돌지 않는다. 돌아오면 바로 한 번 읽는다(실제 시간은 흘렀으므로).
- 단점: 타이머와 실패 처리는 EditMode로 검사하지 않고 Play로 확인한다(ADR-6).

---

## ADR-3. 읽음 기록의 저장 방식과 깨진 값 처리 위치

- 상태: 확정

### Context
- 스펙 4장: **읽은 공지의 `id` 목록**을 계정마다 저장하고, 게임을 다시 켜도 유지한다. 저장값이 깨지면 읽은 공지가 없는 것으로 본다.
- 스펙 5장: 삭제된 공지의 읽음 기록은 남아 있어도 무시한다. 같은 `id`의 내용이 바뀌어도 읽음은 유지된다.
- 출석은 `<이메일>_Attendance_...` 키로 PlayerPrefs에 저장하고, 저장소는 형식만, 도메인은 범위와 조합을 판단한다.

### Decision
- **키**: `<이메일>_Notice_ReadIds`
- **형식**: 읽은 `id`를 쉼표로 이은 문자열(InvariantCulture)이다. 예: `"1,2,5"`. 읽은 공지가 없으면 빈 문자열이다.
- **저장**: 읽음 처리로 집합이 바뀔 때만 문자열 전체를 다시 써서 `PlayerPrefs.Save()`를 한 번 부른다. 이미 읽은 공지를 다시 열면 저장하지 않는다.
- **불러오기는 두 단계로 나눈다.**
  1. **저장소(형식)**: 키가 없거나 빈 문자열이면 빈 목록을 돌려준다. 한 조각이라도 `long`으로 바꾸지 못하면 **`null`(깨짐)**을 돌려준다.
  2. **매니저·도메인**: `null`이면 빈 집합으로 `NoticeBoard`를 만든다. 겹친 `id`는 집합이 하나로 합친다.
- **삭제된 `id`는 지우지 않는다.** 저장값에 그대로 두고, `NoticeBoard`가 "지금 목록에 있는 공지"만 놓고 안 읽음을 계산한다. 잠시 내렸다가 다시 올린 공지가 다시 안 읽음이 되지 않는다.

### Alternatives
- **`PlayerData` 통합 저장소(게임 서버)에 넣기**: 기기를 바꿔도 읽음이 유지되지만, 출석이 아직 PlayerPrefs라 기준이 갈린다. 스펙도 서버 저장을 요구하지 않는다. 읽음 표시는 잃어도 손해가 없다.
- **JSON 배열(`[1,2,5]`)**: 형식이 분명하지만 Newtonsoft가 저장소에 들어오고, Play 확인 때 레지스트리에서 고치기 번거롭다.
- **`id`마다 키 하나(`<이메일>_Notice_Read_5`)**: 파싱이 없지만 키가 끝없이 늘고, 한 계정의 기록을 한 번에 지울 수 없다.
- **삭제된 `id`를 불러올 때 정리**: 저장값이 커지지 않지만, 불러오기에 실패한 순간이나 잠시 내린 공지 때문에 읽음 기록을 잃을 수 있다.

### Consequences
- 좋은 점: 출석과 같은 키 모양, 같은 저장소·도메인 분담이라 검수하기 쉽다.
- 좋은 점: 깨진 값과 삭제된 `id` 규칙을 PlayerPrefs 없이 EditMode로 검사할 수 있다(저장소의 파싱만 빼고).
- 단점: 저장값은 계속 늘어난다. 공지가 수천 개가 되기 전에는 문제가 없다고 본다.
- 단점: 한 조각만 깨져도 기록 전체를 버린다. 스펙 4장이 허용한 동작이다.

---

## ADR-4. 갱신 주기를 둘 곳

- 상태: 확정

### Context
- 스펙 2장: 갱신 주기 5분(300초)은 기획 데이터로 `Assets/07_Data`에 둔다. 0보다 커야 하고, 어기면 게임 시작 시 오류로 알린다.
- 출석은 `AttendanceRewardTableSO`를 `AttendanceManager`의 `[SerializeField]`로 받고, `Awake`에서 검사해 예외를 던진다.

### Decision
- 4.Domain에 `NoticeSettingsSO`(`float RefreshIntervalSeconds`)를 두고, 에셋은 `Assets/07_Data/NoticeSettings.asset`(값 300)이다.
- `NoticeManager`가 `[SerializeField] private NoticeSettingsSO _settings`로 받는다. `Awake`에서 다음이면 무엇이 틀렸는지 적어 예외를 던진다.
  - 연결되지 않음
  - 주기가 0 이하

### Alternatives
- **`NoticeManager`의 `[SerializeField] float`로 두기**: 파일이 하나 줄지만 값이 씬 파일에 들어가 스펙 2장("`Assets/07_Data`에 둔다")을 어긴다.
- **Supabase 설정 테이블에서 읽기**: 운영 중에 바꿀 수 있지만, 공지를 읽기도 전에 주기를 읽어야 해서 순서가 복잡해진다. 스펙 범위 밖이다.

### Consequences
- 좋은 점: 출석 보상 테이블과 같은 방식이라 검수하기 쉽다.
- 단점: 값 하나를 위해 SO 파일과 에셋이 생긴다.
- 단점: 잘못된 값은 Play를 눌러야 알 수 있다.

---

## ADR-5. 공지 창과 HUD 버튼의 화면 구성

- 상태: 확정

### Context
프리팹을 읽어 확인한 내용이다.

```
UI_NoticePopup                          ← Canvas 없음
  Window
    TitleIcon, Title("공지사항")
    NoticeList [ScrollRect]
      Viewport [RectMask2D]
        Content [VerticalLayoutGroup]   ← 줄이 들어갈 곳
      Scrollbar
    ErrorText (off) "공지를 불러오지 못했습니다."
    CloseButton [Button]
UI_NoticeItem  [Button, LayoutElement]
  Tag [Image] ─ TypeText
  TitleText                         (한 줄, 말줄임)
  DescriptionText                   (한 줄, 말줄임 — 스펙 3.2와 이미 같음)
  UnreadDot (off)
UI_NoticeDetailPopup                    ← Canvas 없음
  Window
    TitleIcon, Title("공지사항")
    ContentBox
      Tag ─ Label, Subject, Date (off), Divider
      BodyScroll ─ Viewport ─ Content ─ Body   (ScrollRect, Scrollbar 있음)
    ListButton [Button] ─ Label("목록으로")
    CloseButton [Button]
HUD  [Canvas(Screen Space - Overlay, 정렬 0), CanvasScaler]
  TopBar
    AttendanceButton [Button] ─ Icon, RedDot (off)
```

- 공지 창 두 개에는 **Canvas가 없다**(출석 창에는 있었다). 혼자 씬에 두면 그려지지 않는다.
- 상세 창에 `Label`이 두 개 있다(태그 문구, 「목록으로」 버튼 문구).
- 공지 프리팹은 **아직 GameScene에 없다.** HUD에는 `NoticeButton`이 없다.
- 목록 줄의 개수는 서버 데이터에 따라 달라지고, 5분마다 다시 그린다. `CLAUDE.md`: 반복해서 생기고 사라지는 오브젝트는 `PoolFactory<T>`로 풀링한다. 코드로 UI를 새로 만들지 않는다.
- 태그 그림 `Notice_Tag_Notice`/`Event`/`Update`와 아이콘 `UI_ic_Notice`가 있다.

### Decision
- **창 배치**: GameScene `---UI---` 아래에 Canvas 오브젝트 `NoticeCanvas`를 하나 만든다(Screen Space - Overlay, HUD와 같은 Canvas Scaler 1080×2400, GraphicRaycaster). 정렬 순서는 HUD보다 위로 둔다. 그 아래에 `UI_NoticePopup`과 `UI_NoticeDetailPopup`을 놓고 **둘 다 꺼 둔 채** 시작한다. 공지 프리팹 자체는 고치지 않는다.
- **HUD 버튼**: HUD 프리팹 `TopBar`에서 `AttendanceButton`을 복제해 `NoticeButton`으로 이름을 바꾸고, 그 왼쪽에 둔다. `Icon` 그림은 `UI_ic_Notice`로 바꾸고, 자식 `RedDot`은 그대로 쓴다.
- **스크립트 위치와 연결**:
  - `UI_NoticeButton` → `NoticeButton`: 자기 `Button`, `RedDot`, `UI_NoticePopup`
  - `UI_NoticePopup` → 목록 창 루트: `CloseButton`, `ErrorText`, `NoticeList`의 `Content`, 줄 프리팹 `UI_NoticeItem`, `UI_NoticeDetailPopup`
  - `UI_NoticeItem` → `UI_NoticeItem` 프리팹 루트: 자기 `Button`, `Tag`(Image), `TypeText`, `TitleText`, `DescriptionText`, `UnreadDot`, 태그 그림 3개
  - `UI_NoticeDetailPopup` → 상세 창 루트: `Tag`(Image), 태그의 `Label`, `Subject`, `Body`, `BodyScroll`, `ListButton`, `CloseButton`, 태그 그림 3개, `UI_NoticePopup`
  - 이름이 겹치는 `Label`은 인스펙터에서 직접 연결하고, 이름으로 찾지 않는다.
- **목록 그리기**: `UI_NoticePopup.Refresh()`가 들고 있던 줄을 모두 `PoolFactory<UI_NoticeItem>.Release`로 돌려보내고, 공지 수만큼 `Create`해 `Content` 아래에 붙인다.
  - `SetParent(content, false)`, 크기 1, 순서대로 맨 뒤에 붙인다.
  - 줄마다 `Bind(공지, 안 읽음 여부, 누름 콜백)`을 부른다.
  - `ErrorText`는 `IReadOnlyNoticeBoard.ShowsError`로 켜고 끈다.
- **태그**: 문구는 도메인의 `NoticeType` → 문구 변환("공지", "이벤트", "업데이트")을 쓴다. 그림은 UI가 종류마다 `[SerializeField] Sprite` 3개를 들고 고른다. 출석의 골드·젬 그림과 같은 방식이다.
- **창 전환**: `UI_NoticePopup`이 상세 창을 맡는다.
  - 줄을 누르면 `UI_NoticeDetailPopup.Open(notice)` → 목록 창 끔
  - `ListButton` → 상세 끔, 목록 켬
  - 상세 `CloseButton` → 상세 끔(목록은 이미 꺼져 있음)
  - 상세는 하나뿐이라, 연타하면 마지막으로 누른 공지로 내용이 바뀐다.
- **상세 표시**: `Open(notice)`가 받은 `Notice`를 그대로 들고 그린다. 갱신 이벤트를 구독하지 않으므로, 보는 중에 공지가 사라지거나 바뀌어도 그대로다(스펙 5장).
  - 열 때 `BodyScroll.verticalNormalizedPosition = 1`로 맨 위로 둔다.
  - `NoticeManager.MarkAsRead(notice.Id)`를 부른다.
  - `Date`는 프리팹에서 이미 꺼져 있고, 코드에서 건드리지 않는다.
- **구독**: 출석처럼 `Start`에서 `OnNoticeChanged`를 구독하고 `OnDestroy`에서 해제한다. 꺼져 있는 동안 놓친 변경을 반영하도록 `OnEnable`에서도 한 번 다시 그린다.
  - `UI_NoticeButton`: `RedDot`(`HasUnread`)
  - `UI_NoticePopup`: 목록
- **한 줄 내용**: `DescriptionText`에는 `Notice.Summary`(줄바꿈 → 공백)를 넣는다. 말줄임은 프리팹 설정(줄바꿈 끔, Ellipsis)이 맡는다.

### Alternatives
- **공지 프리팹에 Canvas 붙이기(출석 창처럼)**: 씬에 바로 둘 수 있지만 받은 프리팹을 고쳐야 하고, 창마다 Canvas Scaler를 맞춰야 한다.
- **공지 창을 HUD 프리팹 안에 넣기**: Canvas를 하나 덜 만들지만 HUD 프리팹이 커지고, 출석 창처럼 씬에서 따로 보이지 않는다.
- **줄을 미리 N개 만들어 두고 끄고 켜기**: 풀이 필요 없지만, 공지 수 상한을 정해야 한다. 스펙에는 상한이 없다.
- **`Instantiate`/`Destroy`로 줄 만들기**: 가장 짧지만 `CLAUDE.md`의 풀링 규칙을 어긴다(5분마다 다시 그림).
- **목록 창과 상세 창을 다른 스크립트가 조율(`UI_NoticeRoot`)**: 역할이 깔끔하지만 스크립트가 하나 늘고, 스펙의 흐름(목록 → 상세 → 목록)은 목록 창 하나로 충분히 표현된다.

### Consequences
- 좋은 점: 받은 공지 프리팹과 자식 이름을 그대로 쓴다. 새로 만드는 UI는 `NoticeCanvas` 하나와, 출석 버튼을 복제한 `NoticeButton`뿐이다.
- 좋은 점: 상세가 받은 공지를 들고 그리므로 "보는 중 사라짐"과 "보는 중 바뀜" 규칙이 따로 코드 없이 지켜진다.
- 단점: LeanPool로 만든 UI 줄은 처음에 풀 아래에 생기므로, 부모·크기·순서를 매번 맞춰야 한다. 빠뜨리면 줄 크기가 틀어진다.
- 단점: 태그 그림 3개를 `UI_NoticeItem`과 `UI_NoticeDetailPopup` 두 곳에서 따로 연결한다. 하나라도 틀리면 Play에서야 드러난다.
- 단점: HUD 프리팹이 바뀌어 출석 작업과 같은 파일을 건드린다.

---

## ADR-6. EditMode로 확인할 것과 Play로 확인할 것

- 상태: 확정

### Context
- 스펙 6장: 종류 → 태그 변환, 목록 순서, 안 읽음·`RedDot` 판단, 깨진 읽음 저장값은 EditMode로 검증한다. 불러오기 실패, 자동 갱신, 열린 창 다시 그리기는 Play로 확인한다. 갱신을 강제하는 디버그 기능은 넣지 않는다.
- 기존 테스트는 `Assets/01_Script/Tests/Editor/<도메인>/`에 있고, 4.Domain만 검사한다. 한국어 메서드 이름과 준비·실행·확인 주석을 쓴다.

### Decision
**EditMode** (`Assets/01_Script/Tests/Editor/Notice/`) — 4.Domain만 검사한다.

| 대상 | 확인할 것 |
| --- | --- |
| 종류 변환 | `"Notice"`/`"Event"`/`"Update"` → 각 종류 / `"notice"`, `"Foo"`, `""`, `null` → `Notice` / 각 종류 → "공지"·"이벤트"·"업데이트" |
| 값 정리 | 제목·내용 `null` → 빈 문자열 / 내용 `"a\nb\r\nc"` → `Summary` `"a b c"` |
| 목록 순서 | `id` 2, 5, 1을 넣으면 5, 2, 1 |
| 안 읽음·`RedDot` | 전부 읽음 → `HasUnread` false / 일부 읽음 → true, 읽은 `id`만 안 읽음 아님 / 공지 0개 → false / 읽은 `id`에 삭제된 공지만 있음 → 남은 공지는 안 읽음 |
| 읽음 처리 | 처음 읽음 → 바뀜(true) / 같은 공지 다시 → 안 바뀜(false) / 같은 `id`로 목록을 바꿔도 읽음 유지 |
| `ErrorText` | 처음 → 꺼짐 / 처음 실패 → 켜짐 / 성공 뒤 실패 → 꺼짐, 목록 유지 / 0개 성공 → 꺼짐 |
| 깨진 저장값 | 읽은 `id` 목록이 `null` → 모두 안 읽음 |

**Play** (GameScene) — 매니저, 저장소, Supabase, UI, 씬 연결을 사람이 확인한다.

| 확인할 것 | 방법 |
| --- | --- |
| `NoticeButton`으로 목록 열기·닫기, 태그·제목·한 줄 내용, `id` 큰 것이 위 | 그대로 Play |
| 줄 → 상세, 「목록으로」, 상세 X로 모두 닫힘, 긴 본문 스크롤, 다시 열면 맨 위 | 그대로 Play |
| 읽음: `UnreadDot`, HUD `RedDot`이 바로 꺼짐, 다시 켜도 유지, 계정마다 따로 | Play 재시작, 다른 이메일로 로그인 |
| 5분 갱신, 열린 목록 다시 그리기 | 창을 열어 둔 채 Supabase 대시보드에서 행 추가·삭제 → 5분 안에 반영. 기다리기 길면 `NoticeSettings.asset`의 주기를 10초로 바꿔 확인하고 되돌린다 |
| 보는 중 삭제·수정 | 상세를 연 채 그 행을 지우거나 고침 → 상세 그대로, 「목록으로」에서 반영 |
| 실패: 받은 적 없음 → `ErrorText` / 받은 뒤 실패 → 목록 유지 | 네트워크를 끄고 Play 시작 / Play 중 네트워크 끄기 |
| 알 수 없는 `type`, 빈 제목·내용 | Supabase에서 `type`을 `notice`나 빈 값으로, `title`을 null로 바꿈 |
| 깨진 저장값 | 레지스트리의 `<이메일>_Notice_ReadIds`를 `1,a`로 바꾸고 Play → 모두 안 읽음 |
| 주기 오류 | SO 값을 0으로 바꾸고 Play → 시작 시 예외 |
| 로그인 없이 GameScene | GameScene을 바로 Play → LoginScene으로 이동 |

### Alternatives
- **`SupabaseNoticeRepository`까지 테스트**: 실제 DB를 읽어 데이터에 따라 결과가 흔들린다. 기존 테스트도 도메인만 검사한다.
- **매니저에 가짜 저장소를 넣어 타이머 테스트**: 갱신을 자동으로 검사하지만, 매니저가 `MonoBehaviour`라 EditMode에서 `Update`를 돌리기 어렵고 시간 추상화가 하나 늘어난다.

### Consequences
- 좋은 점: 스펙 6장의 EditMode 항목 중 태그 **그림**을 뺀 모두를 Supabase 없이 자동 테스트로 검사한다.
- 단점: 통신, 타이머, 저장소 파싱, 씬 연결은 Play로만 확인한다.
- 단점: 갱신 확인을 짧게 하려면 SO 값을 잠시 바꿨다가 되돌려야 하고, 되돌리기를 잊을 수 있다.

---

## 확정하며 정한 것 (2026-12-21)
- **태그 그림의 검증 방법**: 스펙 6장을 "태그 문구 변환은 EditMode, 태그 그림은 Play로 확인"으로 고쳤다. ADR-6과 맞는다.
- **"마지막 시도부터 5분"의 기준점**: ADR-2대로 **읽기를 시작한 순간**부터 센다.
