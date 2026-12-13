---
paths:
  - "Assets/01_Script/InGame/**"
  - "Assets/01_Script/UI/**"
---

## 인게임 구조

인게임 스크립트는 `Assets/01_Script/InGame` 아래에 기능별 폴더로 둔다(Capybara, Click, DamageFloater, FeedBack). 전역 값은 `Assets/01_Script/OutGame/GameManager.cs`가 맡는다.

- 클릭 흐름: `Clicker`(`Pointer.current`로 누름을 받아 `Physics2D.OverlapPoint`로 카피바라를 찾음)와 `AutoClicker`(`_interval`마다 오리의 자동 공격)가 `Capybara.Hit(damage, hitPosition, clickType)`을 부른다. 수동 클릭은 `GameManager.ClickPower`, 자동 공격은 `GameManager.AutoPower`를 대미지로 쓴다.
- `Capybara.Hit`은 `ClickInfo`(대미지, 타격 위치, `ClickType.Manual`/`Auto`를 담은 읽기 전용 구조체)를 만들고, `GameManager.AddGold`로 골드를 올린 뒤, `FeedBackContainer.PlayAll`로 피드백을 재생한다.
- 피드백: `IFeedBack.Play(ClickInfo)`를 구현한 컴포넌트를 `FeedBackContainer`가 자신과 자식에서 모아 한꺼번에 재생한다(현재 `ScaleFeedBack`, `FlashFeedBack`, `CameraShakeFeedBack`, `DamageFloaterFeedBack`, `EffectFeedBack`, `SoundFeedBack`). 새 피드백은 클래스 하나를 추가해 붙이고 `Capybara`는 고치지 않는다. 수동 클릭에만 반응할지는 `clickInfo.ClickType`으로 각 피드백이 정한다.
- 풀링: `DamageFloaterFeedBack`과 `EffectFeedBack`은 `PoolFactory<T>`로 대미지 플로터와 이펙트를 꺼내고 돌려보낸다.
- 재화: `GameManager`가 골드·젬을 들고 있다가 바뀌면 `OnCurrencyChanged`를 발생시키고, `UI_Currency`가 구독해 갱신한다. 매니저는 UI를 참조하지 않는다.
