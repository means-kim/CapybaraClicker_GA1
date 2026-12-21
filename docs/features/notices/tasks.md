# 공지사항 작업 목록

- 근거: [spec-fixed.md](spec-fixed.md), [adr.md](adr.md)
- 나누는 기준: 태스크 하나를 끝내면 **Play에서 달라진 화면을 하나 이상** 볼 수 있다. 계층별(Domain만, Repository만)로 나누지 않는다. 대신 태스크마다 **설명을 계층별로 나눠** 무엇을 어느 계층에 만드는지 적는다.
- 순서: 번호 순서대로 만든다. 뒤 태스크는 앞 태스크가 끝난 상태를 전제로 한다.
- 완료 조건은 **EditMode 테스트**(`Assets/01_Script/Tests/Editor/Notice`)와 **Play로 확인**(GameScene)으로 나누고 Given-When-Then으로 쓴다.
- 지나가는 계층: 1.Presentation(UI) / 2.UseCase / 3.Manager / 4.Domain / 5.Repository / 씬·에셋
- `CLAUDE.md`의 범위는 이미 고쳤다(공지를 "만드는 것"으로 옮김). 구현 전에 따로 할 일은 없다.

---

## 이번에 만들지 않는 것

### 스펙 7장(범위 밖)
- 날짜 표시와 `notices` 작성일 컬럼
- 모두 읽음 버튼
- 서버 푸시, 실시간 구독(Realtime)
- 게임 안에서 공지 쓰기·고치기
- 이미지·링크가 들어간 공지
- 공지 노출 기간(시작·끝 시각)
- 상단 고정 공지
- GameScene 진입 시 공지 팝업 자동 열기
- Supabase RLS 정책 설정(보안 작업으로 따로 처리)

### 만들다 보면 더하고 싶어질 것 (스펙·ADR에 없음)
| 더하고 싶어질 것 | 하지 않는 이유 |
| --- | --- |
| 상세의 `Date` 켜고 날짜 넣기 | 스펙 3.3장: `Date`는 끈다. DB에 날짜 컬럼도 없다(스펙 7장). |
| `NoticeButton`을 누를 때마다 다시 읽기, 당겨서 새로고침 | 스펙 1장: 버튼을 누를 때는 다시 읽지 않는다. |
| `ErrorText` 옆에 「다시 시도」 버튼 | 스펙 5장: 다음 5분 주기에 다시 시도한다. 프리팹에도 버튼이 없다. |
| "불러오는 중" 문구나 로딩 표시 | 스펙 5장: 첫 읽기 전에는 빈 목록에 `ErrorText`를 끈다. |
| 공지 0개일 때 "공지가 없습니다" 문구 | 스펙 5장: 빈 목록을 보여 주고 `ErrorText`를 끈다. |
| 새 공지가 오면 창 자동 열기, 토스트 알림 | 스펙 7장: 자동 열기는 범위 밖이다. 알림은 HUD `RedDot`뿐이다. |
| 창 열기·닫기 애니메이션, 줄 누를 때 효과음 | 스펙에 없다. `SetActive`로만 연다. |
| 바깥 터치나 뒤로 가기 키로 창 닫기 | 스펙 3.2·3.3장: 닫기는 `CloseButton`, 돌아가기는 `ListButton`이다. |
| 상세에서 이전·다음 공지로 넘기기 | 스펙에 없다. 프리팹에도 버튼이 없다. |
| 종류별 탭이나 필터 | 스펙 1장: 목록은 `id` 순서 하나다. |
| 서버 쿼리로 정렬(`Order`) | ADR-2: 정렬은 `NoticeBoard`가 해서 EditMode로 검사한다. |
| `SupabaseApi`의 `Client` 재사용 | ADR-1: `SupabaseApi.cs`는 고치지 않는다. 5분 간격이라 비용이 작다(ADR-2). |
| 읽음 기록을 게임 서버(`PlayerData`)에 저장 | ADR-3: 출석과 같이 PlayerPrefs에 둔다. |
| 삭제된 공지의 읽음 기록 정리 | ADR-3: 지우지 않고 계산할 때만 무시한다. |
| 읽음 처리용 `ReadNoticeUseCase` | ADR-1: 도메인 하나만 바꾸는 쓰기라 매니저를 바로 부른다. |
| 공지 프리팹에 Canvas 붙이기, 창을 HUD 안에 넣기 | ADR-5: 씬의 `NoticeCanvas` 아래에 둔다. |
| `Instantiate`/`Destroy`로 줄 만들기 | ADR-5, `CLAUDE.md`: `PoolFactory`로 풀링한다. |
| 게임 안 "지금 갱신" 디버그 버튼 | 스펙 6장: 갱신을 강제하는 디버그 기능은 넣지 않는다. 주기는 SO 값을 잠시 바꿔 확인한다. |
| 매니저·Supabase 저장소 EditMode 테스트, PlayMode 자동 테스트 | ADR-6: EditMode는 4.Domain만 검사한다. |

---

## 1. 공지 버튼을 누르면 빈 공지 창이 열리고 닫힌다

### 설명
HUD에 공지 버튼을 놓고, 공지 창 두 개를 씬에 둔다. 버튼으로 목록 창을 열고 `CloseButton`으로 닫는다. 목록은 아직 비어 있다.

- **씬·에셋**
  - HUD 프리팹 `TopBar`에서 `AttendanceButton`을 복제해 `NoticeButton`으로 이름을 바꾸고, `AttendanceButton` 왼쪽에 둔다. `Icon` 그림은 `UI_ic_Notice`로 바꾼다. 자식 `RedDot`은 꺼 둔다(ADR-5).
  - GameScene `---UI---` 아래에 `NoticeCanvas`를 만든다(Screen Space - Overlay, Canvas Scaler 1080×2400은 HUD와 같게, GraphicRaycaster, 정렬 순서는 HUD보다 위).
  - `NoticeCanvas` 아래에 `UI_NoticePopup`, `UI_NoticeDetailPopup` 프리팹을 두고 둘 다 꺼 둔다.
- **1.Presentation**
  - `UI_NoticeButton`: `NoticeButton`에 붙인다. 자기 `Button`과 `UI_NoticePopup`을 연결하고, 누르면 목록 창을 켠다.
  - `UI_NoticePopup`: 목록 창 루트에 붙인다. `CloseButton`을 연결하고, 누르면 창을 끈다.

### 지나가는 계층
1.Presentation, 씬·에셋

### 완료 조건 — EditMode 테스트
- 없음. 이 태스크에는 4.Domain 코드가 없다.

### 완료 조건 — Play로 확인
- [ ] **Given** 로그인 후 GameScene에 들어왔다 **When** HUD 오른쪽 위를 본다 **Then** `AttendanceButton` 왼쪽에 공지 아이콘(`UI_ic_Notice`) 버튼이 보이고, 공지 버튼의 `RedDot`은 꺼져 있다. 출석 버튼과 `RedDot`은 전과 같이 동작한다.
- [ ] **Given** 공지 창이 닫혀 있다 **When** `NoticeButton`을 누른다 **Then** "공지사항" 목록 창이 HUD 위에 열리고, 목록은 비어 있고, `ErrorText`는 보이지 않는다.
- [ ] **Given** 목록 창이 열려 있다 **When** `CloseButton`을 누른다 **Then** 창이 닫히고 게임 화면이 다시 보인다.
- [ ] **Given** 창을 한 번 열고 닫았다 **When** `NoticeButton`을 다시 누른다 **Then** 창이 다시 열린다(여러 번 반복해도 같다).
- [ ] **Given** 목록 창이 열려 있다 **When** 세로 화면(1080×2400)에서 본다 **Then** 창과 닫기 버튼이 화면 안에 깨지지 않고 보인다.

---

## 2. 공지 창에 Supabase 공지 목록이 보인다

### 설명
GameScene에 들어오면 Supabase `notices`를 한 번 읽어, 목록 창에 태그·제목·한 줄 내용을 `id` 큰 것부터 보여 준다. 첫 읽기가 실패하면 `ErrorText`를 켠다. 자동 갱신과 읽음 표시는 아직 없다(`UnreadDot`은 꺼진 채).

- **4.Domain**
  - `NoticeType`: enum(`Notice`, `Event`, `Update`), 문자열 → 종류(정확히 같을 때만, 그 밖은 `Notice`), 종류 → 태그 문구("공지", "이벤트", "업데이트")
  - `Notice`: 값 객체(`Id`, `Title`, `Type`, `Description`, `Summary`). `null` 제목·내용은 빈 문자열로 바꾸고, `Summary`는 줄바꿈을 공백으로 바꾼다.
  - `NoticeBoard`: 엔티티. 목록을 `Replace`하면 `id` 내림차순으로 들고, `MarkLoadFailed`, `HasLoaded`, `LastLoadFailed`, `ShowsError`를 계산한다(ADR-2).
  - `IReadOnlyNoticeBoard`: UI에 넘기는 읽기 전용 인터페이스
  - `INoticeRepository`: `UniTask<IReadOnlyList<Notice>> LoadAllAsync()`
- **5.Repository**
  - `OutGame/Notice/NoticeDTO.cs`를 `.meta`와 함께 `5.Repository/NoticeDto.cs`로 옮겨 이름을 바꾸고, `type`, `description` 컬럼을 더한다.
  - `SupabaseNoticeRepository`: `SupabaseApi.GetAllAsync<NoticeDto>()`로 읽어 `Notice`로 바꾼다. 실패하면 예외를 올린다.
  - `SupabaseNoticeTest.cs`는 `.meta`와 함께 지운다(씬에 붙어 있으면 먼저 뗀다).
- **3.Manager**
  - `NoticeManager`: `Awake`에서 로그인을 확인하고, 없으면 LoginScene으로 간다. 저장소를 만들고, 첫 `Update`에서 한 번 읽는다(반복 갱신은 태스크 5). 성공하면 `Replace`, 실패하면 `LogWarning` 뒤 `MarkLoadFailed`, 끝나면 `OnNoticeChanged`를 알린다. 끝났을 때 파괴되었으면 아무것도 하지 않는다. `Get()`으로 `IReadOnlyNoticeBoard`를 넘긴다.
  - GameScene `---Manager---` 아래에 `NoticeManager` 오브젝트를 둔다.
- **1.Presentation**
  - `UI_NoticeItem`: `UI_NoticeItem` 프리팹 루트에 붙인다. `Tag`(Image), `TypeText`, `TitleText`, `DescriptionText`, `UnreadDot`, 자기 `Button`, 태그 그림 3개(`Notice_Tag_Notice`/`Event`/`Update`)를 연결한다. `Bind(notice)`가 태그 그림·문구, 제목, `Summary`를 넣고 `UnreadDot`을 끈다.
  - `UI_NoticePopup`: `NoticeList`의 `Content`와 줄 프리팹을 연결한다. `Refresh()`가 들고 있던 줄을 `PoolFactory<UI_NoticeItem>.Release`로 모두 돌려보낸 뒤, 공지 수만큼 `Create`해 `Content` 아래에 순서대로 붙인다(`SetParent(content, false)`, 크기 1). `ErrorText`는 `ShowsError`로 켜고 끈다. `Start`에서 `OnNoticeChanged`를 구독하고, `OnDestroy`에서 해제하며, `OnEnable`에서도 다시 그린다.

### 지나가는 계층
1.Presentation, 3.Manager, 4.Domain, 5.Repository, 씬

### 완료 조건 — EditMode 테스트
- [ ] **Given** 종류 문자열 `"Notice"`, `"Event"`, `"Update"` **When** 종류로 바꾼다 **Then** 각각 `Notice`, `Event`, `Update`다.
- [ ] **Given** 종류 문자열 `"notice"`, `"EVENT"`, `"Foo"`, `""`, `null` **When** 종류로 바꾼다 **Then** 모두 `Notice`다.
- [ ] **Given** 종류 `Notice`, `Event`, `Update` **When** 태그 문구를 묻는다 **Then** 각각 "공지", "이벤트", "업데이트"다.
- [ ] **Given** 제목 `null`, 내용 `null`인 공지 **When** 만든다 **Then** 예외 없이 `Title`, `Description`, `Summary`가 모두 빈 문자열이다.
- [ ] **Given** 내용 `"a\nb\r\nc"` **When** `Summary`를 읽는다 **Then** `"a b c"`다.
- [ ] **Given** 빈 `NoticeBoard` **When** `id` 2, 5, 1인 공지로 `Replace`한다 **Then** 목록 순서가 5, 2, 1이다.
- [ ] **Given** 새 `NoticeBoard` **When** 아무것도 하지 않는다 **Then** `ShowsError`는 false다(첫 읽기 전).
- [ ] **Given** 새 `NoticeBoard` **When** `MarkLoadFailed` **Then** `ShowsError`는 true이고 목록은 0개다.
- [ ] **Given** 공지 3개로 `Replace`한 `NoticeBoard` **When** `MarkLoadFailed` **Then** `ShowsError`는 false이고 목록 3개가 그대로다.
- [ ] **Given** 새 `NoticeBoard` **When** 공지 0개로 `Replace` **Then** `ShowsError`는 false이고 목록은 0개다.
- [ ] **Given** 첫 읽기가 실패한 `NoticeBoard` **When** 공지 2개로 `Replace` **Then** `ShowsError`는 false다.

### 완료 조건 — Play로 확인
- [ ] **Given** Supabase `notices`에 공지 3건이 있다 **When** 로그인 후 GameScene에서 `NoticeButton`을 누른다 **Then** 3줄이 `id` 큰 것부터 보이고, 줄마다 태그(그림과 문구), 제목, 내용 한 줄이 DB와 같다.
- [ ] **Given** `type`이 `Notice`, `Event`, `Update`인 공지가 하나씩 있다 **When** 목록을 본다 **Then** 태그가 각각 빨간 "공지", 보라 "이벤트", 파란 "업데이트"다(그림 3개 연결 확인).
- [ ] **Given** 한 공지의 `description`이 한 줄을 넘고 줄바꿈이 들어 있다 **When** 목록을 본다 **Then** 내용이 한 줄로 보이고 끝이 말줄임(…)으로 잘린다.
- [ ] **Given** Supabase 대시보드에서 한 공지의 `type`을 `notice`(소문자)로, 다른 공지의 `title`을 null로 바꿨다 **When** Play를 다시 시작해 목록을 연다 **Then** 앞 공지는 "공지" 태그로, 뒤 공지는 제목이 빈칸으로 보이고, 둘 다 목록에 남아 있다. 확인 뒤 값을 되돌린다.
- [ ] **Given** PC 네트워크를 끊었다 **When** Play를 시작해 목록을 연다 **Then** 목록은 비어 있고 `ErrorText`("공지를 불러오지 못했습니다.")가 보이며, Console에 경고가 하나 남는다.
- [ ] **Given** Play를 시작하자마자(첫 읽기가 끝나기 전) **When** `NoticeButton`을 누른다 **Then** 빈 목록에 `ErrorText`가 꺼져 있고, 읽기가 끝나면 창을 닫지 않아도 줄이 나타난다.
- [ ] **Given** 목록 창을 여러 번 열고 닫았다 **When** Hierarchy에서 `Content`를 본다 **Then** 줄 수가 공지 수와 같고 늘어나지 않는다(풀로 돌려보냄).
- [ ] **Given** 로그인하지 않았다 **When** GameScene을 바로 Play한다 **Then** LoginScene으로 돌아간다.

---

## 3. 공지 한 줄을 누르면 공지 내용이 열리고, 목록으로 돌아가거나 닫을 수 있다

### 설명
목록의 줄을 누르면 목록 창을 끄고 상세 창에 그 공지의 태그·제목·본문을 보여 준다. 「목록으로」는 목록으로 돌아가고, 상세의 X는 둘 다 닫는다. 읽음 처리는 아직 없다.

- **1.Presentation**
  - `UI_NoticeItem`: `Bind(notice, onClick)`으로 누름 콜백을 받아, 자기 `Button`을 누르면 그 공지를 넘긴다.
  - `UI_NoticePopup`: `UI_NoticeDetailPopup`을 연결한다. 줄을 누르면 `UI_NoticeDetailPopup.Open(notice)`를 부르고 목록 창을 끈다. 상세가 「목록으로」를 누르면 목록 창을 다시 켠다.
  - `UI_NoticeDetailPopup`: 상세 창 루트에 붙인다. `Tag`(Image), 태그의 `Label`, `Subject`, `Body`, `BodyScroll`, `ListButton`, `CloseButton`, 태그 그림 3개, `UI_NoticePopup`을 연결한다(이름이 겹치는 `Label`은 인스펙터에서 직접 연결). `Open(notice)`는 받은 공지를 들고 그리며, `BodyScroll`을 맨 위로 둔다. 갱신 이벤트는 구독하지 않는다. `Date`는 건드리지 않는다(프리팹에서 꺼져 있음).

### 지나가는 계층
1.Presentation

### 완료 조건 — EditMode 테스트
- 없음. 이 태스크에는 4.Domain 코드가 없다. 창 전환과 표시는 Play로 확인한다.

### 완료 조건 — Play로 확인
- [ ] **Given** 목록 창이 열려 있다 **When** "이벤트" 공지 줄을 누른다 **Then** 목록 창이 사라지고 상세 창에 "이벤트" 태그, 그 공지의 제목(`Subject`), 본문 전체(`Body`)가 보인다. 날짜(`Date`)는 보이지 않는다.
- [ ] **Given** 상세 창이 열려 있다 **When** 「목록으로」(`ListButton`)를 누른다 **Then** 상세 창이 닫히고 같은 목록 창이 다시 보인다.
- [ ] **Given** 상세 창이 열려 있다 **When** 상세의 `CloseButton`(X)을 누른다 **Then** 상세와 목록이 모두 닫혀 게임 화면이 보인다. `NoticeButton`을 다시 누르면 목록부터 열린다.
- [ ] **Given** 본문이 상자보다 긴 공지가 있다(Supabase에서 `description`을 길게 바꿈) **When** 상세를 열고 끝까지 스크롤한 뒤 「목록으로」 → 같은 공지를 다시 연다 **Then** 본문 전체를 스크롤로 읽을 수 있고, 다시 열면 맨 위부터 보인다.
- [ ] **Given** 목록 창이 열려 있다 **When** 줄 하나를 빠르게 여러 번 누른다 **Then** 상세 창은 하나만 열려 있고 그 공지가 보인다. 「목록으로」 → 다른 줄을 누르면 그 공지로 바뀐다.
- [ ] **Given** 제목·내용이 빈 공지가 있다 **When** 그 줄을 누른다 **Then** 상세가 열리고 제목·본문이 빈칸으로 보이며 오류가 없다.

---

## 4. 읽지 않은 공지에 점이 켜지고, 공지를 열면 꺼지며 다시 켜도 유지된다

### 설명
상세를 열면 그 공지를 읽음으로 바꿔 저장한다. 목록 줄의 `UnreadDot`과 HUD `NoticeButton`의 `RedDot`이 안 읽은 공지를 보여 준다. 읽음 기록은 계정마다 PlayerPrefs에 남는다.

- **4.Domain**
  - `NoticeBoard`: 읽은 `id` 집합을 들고 `IsUnread(id)`, `HasUnread`, `TryMarkAsRead(id)`(바뀌었을 때만 true)를 더한다. 읽은 `id` 목록(또는 `null`)으로 만들 수 있게 하고, `null`이면 빈 집합이다. 안 읽음은 지금 목록에 있는 공지만 놓고 계산한다(ADR-3).
  - `INoticeReadRepository`: 읽은 `id` 목록 불러오기(깨지면 `null`)와 저장
- **5.Repository**
  - `PlayerPrefsNoticeReadRepository`: 키 `<이메일>_Notice_ReadIds`, 값은 쉼표로 이은 `id`(InvariantCulture). 키가 없거나 빈 문자열이면 빈 목록, 한 조각이라도 `long`이 아니면 `null`. 저장 때 `PlayerPrefs.Save()`를 한 번 부른다.
- **3.Manager**
  - `NoticeManager`: `Awake`에서 로그인한 이메일로 읽음 저장소를 만들고, 불러온 값으로 `NoticeBoard`를 만든다. `MarkAsRead(id)`는 `TryMarkAsRead`가 true일 때만 저장하고 `OnNoticeChanged`를 알린다.
- **1.Presentation**
  - `UI_NoticeItem`: `Bind`가 안 읽음 여부를 받아 `UnreadDot`을 켜고 끈다.
  - `UI_NoticeDetailPopup`: `Open(notice)`에서 `NoticeManager.MarkAsRead(notice.Id)`를 부른다.
  - `UI_NoticeButton`: `RedDot`을 연결하고, `Start`에서 `OnNoticeChanged`를 구독해 `HasUnread`로 켜고 끈다. `OnDestroy`에서 매니저가 남아 있으면 해제한다.

### 지나가는 계층
1.Presentation, 3.Manager, 4.Domain, 5.Repository, 씬

### 완료 조건 — EditMode 테스트
- [ ] **Given** 읽은 `id` {1, 2, 3}, 공지 `id` 1, 2, 3 **When** `HasUnread`를 묻는다 **Then** false다.
- [ ] **Given** 읽은 `id` {2}, 공지 `id` 1, 2, 3 **When** 묻는다 **Then** `HasUnread`는 true, `IsUnread(2)`는 false, `IsUnread(1)`·`IsUnread(3)`은 true다.
- [ ] **Given** 읽은 `id` {}, 공지 0개 **When** `HasUnread`를 묻는다 **Then** false다.
- [ ] **Given** 읽은 `id` {9}, 공지 `id` 1, 2 (9는 삭제됨) **When** 묻는다 **Then** `HasUnread`는 true, `IsUnread(1)`·`IsUnread(2)`는 true다.
- [ ] **Given** 읽은 `id` {}, 공지 `id` 1 **When** `TryMarkAsRead(1)` **Then** true를 돌려주고 `IsUnread(1)`은 false다.
- [ ] **Given** 이미 1을 읽음 **When** `TryMarkAsRead(1)` **Then** false를 돌려준다(저장하지 않음).
- [ ] **Given** 1을 읽음 **When** `id` 1의 제목·내용을 바꾼 목록으로 `Replace` **Then** `IsUnread(1)`은 여전히 false다.
- [ ] **Given** 읽은 `id` 목록 {1, 1, 2}(겹침) **When** `NoticeBoard`를 만든다 **Then** 예외 없이 1, 2가 읽음이다.
- [ ] **Given** 읽은 `id` 목록이 `null`(깨진 저장값), 공지 `id` 1, 2 **When** `NoticeBoard`를 만든다 **Then** `IsUnread(1)`·`IsUnread(2)`는 true다.

### 완료 조건 — Play로 확인
- [ ] **Given** 처음 들어온 계정이다 **When** GameScene에서 첫 읽기가 끝난다 **Then** HUD 공지 버튼의 `RedDot`이 켜지고, 목록의 모든 줄에 `UnreadDot`이 켜져 있다.
- [ ] **Given** 목록 창이 열려 있다 **When** 줄을 누르지 않고 닫는다 **Then** `UnreadDot`과 `RedDot`은 그대로 켜져 있다(목록 열기만으로는 읽음이 아님).
- [ ] **Given** 안 읽은 공지가 3개다 **When** 하나의 상세를 열고 「목록으로」를 누른다 **Then** 그 줄의 `UnreadDot`만 꺼지고, `RedDot`은 켜져 있다.
- [ ] **Given** 남은 두 공지도 열었다 **When** 목록을 본다 **Then** 모든 `UnreadDot`이 꺼지고, HUD `RedDot`도 꺼져 있다.
- [ ] **Given** 모두 읽었다 **When** Play를 다시 시작한다 **Then** `RedDot`과 `UnreadDot`이 꺼진 채다.
- [ ] **Given** A 계정으로 모두 읽었다 **When** Play를 다시 시작해 LoginScene에서 B 계정으로 들어온다 **Then** B 계정에서는 `RedDot`과 모든 `UnreadDot`이 켜져 있다. 다시 A로 들어오면 꺼져 있다.
- [ ] **Given** 모두 읽었다 **When** Supabase에서 읽은 공지의 `title`을 고치고 Play를 다시 시작한다 **Then** 그 공지는 읽음(점 꺼짐) 그대로다.
- [ ] **Given** 모두 읽었다 **When** Supabase에 새 공지 한 건을 추가하고 Play를 다시 시작한다 **Then** 새 공지만 맨 위에 `UnreadDot`이 켜지고, HUD `RedDot`이 켜진다.
- [ ] **Given** 레지스트리(에디터 PlayerPrefs)의 `<이메일>_Notice_ReadIds`를 `1,a`로 바꿨다 **When** Play를 시작한다 **Then** 오류 없이 모든 공지가 안 읽음으로 보인다.

---

## 5. 5분마다 공지가 다시 읽혀, 열린 창과 알림 점이 바로 바뀐다

### 설명
갱신 주기 SO를 만들고, `NoticeManager`가 읽기를 시작한 순간부터 5분마다 다시 읽는다. 열린 목록과 `RedDot`은 갱신 이벤트로 바로 다시 그려지고, 보던 상세는 그대로다. 받은 뒤의 실패는 목록을 유지한다.

- **4.Domain**
  - `NoticeSettingsSO`: `float RefreshIntervalSeconds`
- **씬·에셋**
  - `Assets/07_Data/NoticeSettings.asset`(값 300)을 만들어 `NoticeManager`에 연결한다.
- **3.Manager**
  - `NoticeManager.Awake`: 설정이 연결되지 않았거나 주기가 0 이하이면 무엇이 틀렸는지 적어 예외를 던진다.
  - `NoticeManager.Update`: `Time.realtimeSinceStartup`이 `_nextLoadTime`을 넘고 읽는 중이 아니면 읽기를 시작한다. 시작하는 순간 `_nextLoadTime = 지금 + 주기`로 정한다. 태스크 2의 "첫 `Update`에서 한 번"을 이 타이머로 바꾼다(`_nextLoadTime = 0`으로 시작해 첫 읽기도 같은 길로 간다). 성공·실패 처리는 태스크 2와 같다.
- **1.Presentation**
  - 바꿀 것 없음. 태스크 2·4의 `OnNoticeChanged` 구독으로 열린 목록과 `RedDot`이 다시 그려지는지, `UI_NoticeDetailPopup`이 갱신에 반응하지 않는지 확인한다.

### 지나가는 계층
3.Manager, 4.Domain(SO), 씬·에셋

### 완료 조건 — EditMode 테스트
- 없음. 타이머, 겹침 방지, 설정 검사는 매니저에 있어 Play로 확인한다(ADR-6). 실패 뒤 목록 유지와 `ErrorText` 규칙은 태스크 2의 `NoticeBoard` 테스트로 이미 검사한다.

### 완료 조건 — Play로 확인
> 5분을 기다리기 길면 `NoticeSettings.asset`의 주기를 **10**으로 바꿔 확인하고, 끝나면 **300**으로 되돌린다.

- [ ] **Given** 주기 10초, 목록 창을 열어 둔 채다 **When** Supabase 대시보드에서 새 공지를 추가한다 **Then** 10초 안에 창을 닫지 않아도 새 공지가 맨 위에 `UnreadDot`과 함께 나타나고, HUD `RedDot`이 켜진다.
- [ ] **Given** 주기 10초, 목록 창이 열려 있다 **When** Supabase에서 공지 하나를 지운다 **Then** 10초 안에 그 줄이 목록에서 사라진다. 남은 공지를 모두 읽었다면 `RedDot`이 꺼진다.
- [ ] **Given** 주기 10초, 공지 A의 상세를 보고 있다 **When** Supabase에서 A를 지운다 **Then** 10초가 지나도 상세는 A의 내용 그대로다. 「목록으로」를 누르면 A가 없는 새 목록이 보인다.
- [ ] **Given** 주기 10초, 공지 A의 상세를 보고 있다 **When** Supabase에서 A의 `description`을 고친다 **Then** 보던 상세는 그대로이고, 「목록으로」 → A를 다시 열면 새 내용이 보인다.
- [ ] **Given** 주기 10초, 공지를 한 번 받은 뒤 **When** PC 네트워크를 끊고 20초를 기다린다 **Then** 목록과 점이 그대로이고 `ErrorText`는 꺼져 있으며, Console에 갱신마다 경고가 남는다. 네트워크를 다시 연결하면 다음 주기에 정상으로 읽는다.
- [ ] **Given** 네트워크를 끊고 Play를 시작해 `ErrorText`가 보인다 **When** 네트워크를 다시 연결하고 한 주기를 기다린다 **Then** 창을 열어 둔 채로 `ErrorText`가 꺼지고 목록이 나타난다.
- [ ] **Given** 주기 10초 **When** 목록 창을 닫은 채 30초를 둔 뒤 Supabase에 공지를 추가하고 10초를 더 기다린다 **Then** 창을 열지 않아도 HUD `RedDot`이 켜진다(창이 꺼져 있어도 갱신됨).
- [ ] **Given** 주기 300초 **When** Play를 시작하고 Supabase에 공지를 추가한다 **Then** `NoticeButton`을 눌러도 바로 나타나지 않고, 첫 읽기 시작부터 5분이 지나면 나타난다(버튼으로 다시 읽지 않음).
- [ ] **Given** `NoticeSettings.asset`의 주기를 0으로 바꿨다 **When** Play를 시작한다 **Then** 시작 시 주기가 잘못되었다는 예외가 Console에 뜬다. 확인 뒤 300으로 되돌린다.
- [ ] **Given** `NoticeManager`에서 설정 연결을 뺐다 **When** Play를 시작한다 **Then** 연결되지 않았다는 예외가 뜬다. 확인 뒤 다시 연결한다.
