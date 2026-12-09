# CLAUDE.md

This file provides guidance to Claude Code (claude.ai/code) when working with code in this repository.

## 프로젝트 개요

CapybaraClicker는 카피바라를 주제로 한 2D 클리커(방치형) 게임 Unity 프로젝트입니다.

- Unity 에디터 버전: **6000.3.22f1** (Unity 6) — `ProjectSettings/ProjectVersion.txt` 참고
- 렌더 파이프라인: URP 17.3 (2D 렌더러, `Assets/Settings/` 에 설정 존재)
- 입력: `com.unity.inputsystem` 1.20 (Input System 패키지 사용)
- UI: uGUI + TextMeshPro (폰트: LilitaOne, ONE-Mobile-POP)
- 단일 씬: `Assets/00_Scene/GameScene.unity`

## 빌드 / 실행 / 테스트

- 이 저장소에는 별도의 빌드 스크립트, CLI 래퍼, 린터 설정이 없습니다. 열기·플레이·빌드는 Unity 에디터(6000.3.22f1)에서 `GameScene`을 열어 진행합니다.
- 현재 테스트 코드는 없습니다 (`com.unity.test-framework` 패키지만 설치됨). 테스트를 추가하면 Test Runner(EditMode/PlayMode)로 실행합니다.
- 에디터 조작용으로 `unity-editor-mcp` MCP 서버와 `unity` CLI 스킬을 사용할 수 있습니다 (씬/에셋 편집, 컴파일, 플레이 제어 등).
- IDE는 Rider/Visual Studio 모두 패키지가 설치되어 있습니다. `*.csproj`, `*.sln`, `Library/`, `Temp/`, `obj/`, `Logs/`, `UserSettings/` 는 생성물이므로 직접 수정하지 않습니다.

## 에셋 구조 (번호 접두사 폴더)

| 폴더 | 내용 |
|---|---|
| `00_Scene` | 씬 (`GameScene`) |
| `01_Script` | C# 스크립트 (현재 빈 템플릿 `test.cs` 뿐 — 게임 로직은 아직 초기 단계) |
| `02_Prefab/Ingame` | Capybara, Duck, Stage, DamageFloater |
| `02_Prefab/UI` | HUD, UI_Login, UI_AttendancePopup, UI_UpgradeItem |
| `03_Sprite` | `Ingame/`, `UI/`(Attendance, Icon, Login, Main) 스프라이트 |
| `04_Animation` | Capybara/Duck 애니메이터 컨트롤러 및 Idle 클립 |
| `05_Audio` | BGM(`Capybara_Hot_Spring.mp3`), 클릭 SFX(`Click.wav`) |
| `06_Font` | TMP 폰트 에셋 |
| `07_Data` | 데이터 에셋용 (현재 비어 있음) |

새 에셋은 위 번호 폴더 규칙에 맞춰 배치합니다. 프리팹 이름은 인게임은 이름 그대로, UI는 `UI_` 접두사(또는 `HUD`)를 사용하는 관례를 따릅니다.

## 구조상 참고 사항

- 프리팹 구성으로 보아 게임은 **인게임(Stage + Capybara/Duck 클릭, DamageFloater로 데미지 표시)** 과 **UI(로그인 → 출석 팝업 → HUD, 업그레이드 항목 리스트)** 로 나뉩니다. 이를 구동하는 스크립트는 아직 없으므로, 로직 추가 시 `01_Script` 아래에 기능별(Ingame/UI/Data 등)로 나누는 것을 권장합니다.
- 화면 기본 해상도는 1920x1080 (웹 960x600) 으로 설정되어 있습니다.

## Git 관련

- 현재 `main` 브랜치에 커밋이 없고 `Assets/`, `Packages/`, `ProjectSettings/` 등이 모두 미추적 상태입니다. `.gitattributes`/`.gitignore` 도 아직 커밋 전입니다.
- Unity 프로젝트이므로 `.meta` 파일은 반드시 에셋과 함께 커밋해야 합니다 (GUID 참조 유지).
- `.unity`, `.prefab`, `.anim`, `.controller` 는 YAML 텍스트이므로 직접 편집하기보다 에디터/MCP 도구로 수정하는 것이 안전합니다.
