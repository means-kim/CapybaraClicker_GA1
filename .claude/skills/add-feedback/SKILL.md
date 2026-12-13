---
name: add-feedback
description: IFeedBack을 구현하는 새 피드백 컴포넌트를 추가할 때 쓴다. 예: 피드백 추가, 타격 시 화면 흔들기, 대미지 숫자 띄우기. 피드백 클래스 파일 하나만 만들고 기존 코드는 바꾸지 않는다.
---

# add-feedback

타격 연출(피드백) 컴포넌트를 하나 추가한다. 피드백은 `IFeedBack`을 구현하고, `FeedBackContainer`가 자식에서 모아 `Capybara.Hit`마다 재생한다.

## 이름 규칙

이 프로젝트의 실제 이름은 대소문자가 다음과 같다. 코드와 경로는 이 이름을 그대로 쓴다.

- 인터페이스 `IFeedBack`, 재생 메서드 `void Play(ClickInfo clickInfo)`
- 컨테이너 `FeedBackContainer`, 폴더 `Assets/01_Script/InGame/FeedBack/`
- 새 파일 이름은 `<이름>FeedBack.cs` (예: `ShakeFeedBack.cs`, `DamageTextFeedBack.cs`)

## 먼저 읽을 것

1. `CLAUDE.md` (코드 규칙, UI 규칙, 작업 방식)
2. `Assets/01_Script/InGame/FeedBack/IFeedBack.cs`, `FeedBackContainer.cs`
3. `Assets/01_Script/InGame/FeedBack/`의 기존 피드백(`ScaleFeedBack`, `FlashFeedBack`, `SoundFeedBack`)
4. `Assets/01_Script/InGame/Click/ClickInfo.cs` (`Play`로 넘어오는 값: `Damage`, `HitPosition`, `ClickType`)

## 작업 순서

1. `Play(ClickInfo)`의 매개변수 중 새 연출이 쓸 값과, 연출에 필요한 참조·조절값을 정리한다.
2. `Capybara`, `FeedBackContainer`, `IFeedBack`, `GameManager`나 기존 피드백을 바꿔야만 만들 수 있다면 **파일을 만들기 전에 멈추고** 무엇을 왜 바꿔야 하는지 알린다. 사용자 답을 받기 전에는 진행하지 않는다.
3. `Assets/01_Script/InGame/FeedBack/`에 `<이름>FeedBack.cs` **하나만** 만든다.
4. 서식 검사를 돌린다.
   `dotnet format style Tools/Lint/Lint.csproj --verify-no-changes --severity warn`
   Unity CLI가 연결돼 있으면 다시 컴파일해 Console을 확인한다. 연결이 없으면 "컴파일 미확인"으로 보고한다.

## 구현 규칙

- `Play`는 연출만 한다. 골드나 게임 데이터를 바꾸지 않고, 다른 피드백·`Capybara`·`GameManager`를 참조하지 않는다.
- 조절값은 기본값을 둔 `[SerializeField] private _camelCase` 필드로 둔다. 고정된 참조는 `Awake`에서 한 번만 찾는다.
- 같은 대상에 Tween을 다시 시작할 때는 이전 Tween을 끊고(`DOKill`) 기준값에서 시작한다. 기준값은 `Awake`에서 저장해 둔다(`ScaleFeedBack`처럼 `Vector3.one`으로 가정하지 않는다).
- 필수 Inspector 칸이 비어 있으면 조용히 건너뛰지 않는다. 컴포넌트 이름과 칸 이름이 들어간 `Debug.LogError`로 알린다.
- 씬과 프리팹은 건드리지 않는다.
- 그 밖의 서식·이름·주석 규칙은 `CLAUDE.md`를 따른다(`Awake` 등에도 `private`, 한국어 주석, 클래스 위 한 줄 설명).

## 보고할 것

- 새 파일과 기존 파일 변경 여부 (기존 파일은 바꾸지 않았다는 점 포함)
- 서식 검사 결과, Console 확인 여부(또는 컴파일 미확인)
- 붙일 오브젝트, 연결할 Inspector 칸, Play 모드에서 볼 동작
