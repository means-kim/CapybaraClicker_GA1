# 공지 사항 기능 정의서

## 기능 개요
- 공지 사항 버튼을 통해 공지사항을 확인할 수 있다.

## 기능 요구사항
- notices 테이블에 종류(type)와 내용(description) 컬럼 추가.
  - 종류는 Notice, Event, Update

- HUD에 공지 버튼을 놓고, 누르면 UI_NoticePopup 오픈
- 종류에 따라 태그 (공지, 이벤트, 업데이트 노출)
- N분 한 번 자동 데이터 읽어오기

## 비고
- 수파베이스 DB를 사용한다.
- 기본 기능은 다음과 같이 정의 되어있다. (필요에 의하면 수정 진행)
  - Assets/01_Script/Core/Server/SupabaseApi.cs
  - Assets/01_Script/OutGame/Notice/NoticeDTO.cs
  - Assets/01_Script/OutGame/Notice/SupabaseNoticeTest.cs 