---
paths:
  - "Assets/01_Script/OutGame/**/*.cs"
  - "Assets/01_Script/UI/**/*.cs"
---

## 아웃게임 구조

아웃게임 기능은 모두 아래 공통 구조를 따른다. 새 기능도 같은 폴더와 계층으로 만든다.

### 도메인 폴더

- 기능 하나를 도메인 하나로 보고 `Assets/01_Script/OutGame/<도메인>` 폴더를 만든다(예: Account, Currency, Upgrade).
- 그 안에 계층 번호를 붙인 폴더(`2.UseCase`, `3.Manager`, `4.Domain`, `5.Repository`)를 두고, 그 도메인에 필요한 계층만 만든다.
- 1계층(Presentation)은 `Assets/01_Script/UI/<도메인>`에 둔다. 여러 도메인이 함께 쓰는 저장 데이터는 `OutGame/PlayerData`처럼 따로 둔다.

### 다섯 계층

- **1.Presentation(UI)**: 값을 보여 주고 입력을 받는다. 클래스 이름은 `UI_` 접두어를 붙인다.
  매니저 이벤트를 `Start`에서 구독하고 `OnDestroy`에서 해제하며, 이벤트를 받을 때만 다시 그린다. 상태를 바꾸는 입력은 유스케이스나 매니저에 넘긴다.
- **2.UseCase**: "재화로 업그레이드를 산다"처럼 여러 도메인이 협력하는 시나리오 하나를 맡는다.
  `CanExecute`로 가능한지 답하고 `Execute`로 실행한다. 상태는 들고 있지 않고 매니저 메서드만 부른다.
- **3.Manager**: 도메인 객체들을 들고 조회·변경(추가·사용·레벨업 등)을 맡는 `SingletonBehaviour`다.
  바뀐 값을 저장소에 저장하고 `On~Changed` 이벤트로 알린다. UI를 참조하지 않는다.
- **4.Domain**: 값 객체, 엔티티, 기획 값(Spec·테이블 SO), 열거형, 명세(`ISpecification`), 저장소 인터페이스를 둔다.
  Unity 씬이나 다른 계층을 모르는 순수 C#이며, 규칙 검사는 모두 여기서 한다.
- **5.Repository**: `4.Domain`의 저장소 인터페이스를 구현해 PlayerPrefs·서버 같은 실제 저장 방식을 맡는다.
  저장과 불러오기만 하고 게임 규칙은 판단하지 않는다.

### 참조 방향

- 위 계층이 아래 계층만 참조한다: UI → UseCase → Manager → Domain. 아래 계층은 위 계층을 모른다.
- Repository는 Domain의 인터페이스를 구현하는 쪽으로만 참조한다(의존성 역전). Manager는 인터페이스 타입으로만 들고, 어떤 구현을 쓸지는 Manager의 `Awake` 한 곳에서 정한다.
- 매니저끼리는 서로 부르지 않는다. 여러 도메인을 함께 다뤄야 하면 유스케이스를 만든다.

예외:

- UI는 읽기와 이벤트 구독을 위해 Manager를 직접 참조하고, Domain의 값 객체·읽기 전용 인터페이스·명세(입력 검사용)를 직접 쓴다.
- 도메인 하나만 바꾸는 단순한 쓰기는 유스케이스 없이 Manager를 바로 부른다(예: 인게임이 골드를 더할 때 `CurrencyManager.Add`).
- Domain은 다른 도메인의 값 객체와 열거형을 쓸 수 있다(예: 업그레이드 비용이 `Currency`). 다른 도메인의 Manager는 쓰지 않는다.
- Manager는 통합 저장소를 받기 위해 `PlayerDataManager`를 참조할 수 있다.

### 구성 요소

- **값 객체(4.Domain)**: 만든 뒤 바뀌지 않는다(`readonly struct`나 get만 있는 `sealed class`). 생성자에서 잘못된 값을 예외로 막아 잘못된 상태로는 만들어지지 않게 한다.
  연산은 새 값을 돌려주고, 같음은 값으로 비교한다(예: `Currency`, `Account`).
- **엔티티(4.Domain)**: 종류(Type) 같은 식별자로 구별되고, 상태(레벨 등)는 자기 메서드로만 바뀌며 그 메서드가 범위를 지킨다. 기획 값(Spec)은 읽기만 한다.
  밖으로는 읽기 전용 인터페이스(`IReadOnly~`)만 내보내고, 상태 변경 메서드는 그 인터페이스에 넣지 않는다. 변경은 Manager의 메서드로만 한다.
- **저장소**: 인터페이스(`I~Repository`)는 4.Domain에, 구현은 5.Repository에 둔다. 원시 값으로 저장하고 불러온다.
  불러온 값이 범위를 벗어나면 Manager가 바로잡아 도메인 객체를 만든다. 저장소는 Manager와 UI를 모른다.
- **유스케이스(2.UseCase)**: MonoBehaviour가 아닌 일반 클래스다. UI가 만들어 들고 있다가 호출한다.
  실행은 `Execute`로 하고 결과를 bool이나 결과 객체로 돌려준다. 미리 검사할 조건이 있으면 `CanExecute`로 나누고 `Execute`에서도 다시 검사한다.

### 지금 있는 도메인

- **Account**: 로그인·가입 유스케이스, `AccountManager`, 계정 값 객체와 이메일·비밀번호 명세, 인증 서비스(`IAuthService`)와 로컬·서버 구현.
- **Currency**: `CurrencyManager`(`Add`, `TrySpend`, `OnCurrencyChanged`), `Currency` 값 객체, 저장소. `UI_Currency`가 이벤트를 구독해 골드·젬을 그린다.
- **Upgrade**: 구매 유스케이스, `UpgradeManager`(`Get`, `TryLevelUp`, `OnUpgradeChanged`, 클릭·자동 파워 계산), `Upgrade` 엔티티와 기획 테이블, 저장소. `UI_UpgradeItem`이 항목 하나를 그린다.
- **PlayerData**: 재화와 업그레이드 저장소 인터페이스를 함께 구현해 서버에 저장하는 통합 저장소. 로그인 성공 뒤 `PlayerDataManager.LoadAsync`로 불러온다.
