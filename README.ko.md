# Switchboard

[English](README.md) | [한국어](README.ko.md) | [中文](README.zh-CN.md) | [日本語](README.ja.md)

Switchboard는 Windows 11에서 창 전환을 더 선명하고 안정적으로 만드는 데스크톱 오버레이입니다. 열려 있는 창을 읽기 쉬운 제목과 잘리지 않는 미리보기로 표시하고, 창 개수와 화면 공간에 맞춰 레이아웃을 조절합니다.

**현재 버전:** [v0.4.2](https://github.com/ai-blink/alt-tab/releases/tag/v0.4.2) · **배포 형식:** Windows 11 x64 Portable

> 설치 프로그램 없이 압축을 풀어 실행하는 포터블 프리뷰입니다. 코드 서명이 적용되지 않은 빌드에서는 Windows SmartScreen 경고가 표시될 수 있습니다.

## 주요 기능

- Alt+Tab 한 번으로 Switchboard 표시/숨김 전환
- 대기 중인 Alt+Tab 요청이 몰려 깜빡이는 것을 방지하고, 트레이에서 열면 이전 대기 요청을 취소
- 원본 창 전체가 보이는 DWM 미리보기
- 25개를 넘는 창도 표시하는 반응형 행·열 및 스크롤
- 격자, 압축, 목록 보기
- 빈 공간 드래그로 저장되는 오버레이 위치, 9방향 일회성 위치 리모컨, 저장 위치 복귀
- 최근 사용, 앱, 모니터, 제목, 즐겨찾기 정렬
- 투명·어두움·밝음 테마, 투명도, 전체 UI 배율(60/70/80/100/125/150/200%), 썸네일 크기 설정
- 사용자 지정 보조 단축키(기본값: Ctrl+Alt+Space)
- 항상 위에 표시 설정, 시스템 트레이 상주, 창 전환을 알리는 전용 앱 아이콘
- 각 창 카드에서 대상 창에 정상 종료를 요청하는 닫기 버튼
- 창 목록이 바뀐 경우에만 갱신해 폴링 깜빡임 최소화

## 설치 및 실행

1. Switchboard-v0.4.2-win-x64-Portable.zip의 압축을 새 폴더에 풉니다.
2. Switchboard.App.exe를 실행합니다.
3. SmartScreen 경고가 나오면 출처를 확인한 뒤 **추가 정보 → 실행**을 선택합니다.
4. 종료하려면 작업 표시줄 알림 영역의 Switchboard 아이콘을 우클릭하고 **Exit**를 선택합니다.

자체 포함 배포본에는 .NET 런타임이 포함되므로 별도 설치가 필요하지 않습니다.

## 조작법

| 입력 | 동작 |
| --- | --- |
| Alt+Tab | 오버레이 표시/숨김 전환 |
| Ctrl+Alt+Space | 오버레이 표시(기본 보조 단축키) |
| Tab 또는 방향키 | 창 카드 선택 이동 |
| Enter | 선택한 창 활성화 |
| Esc | 오버레이 숨기기 |
| 마우스 더블 클릭 | 해당 창 활성화 |
| 창 카드의 X 버튼 | 해당 창에 정상 종료 요청 |

상단 설정 버튼은 별도 모달 창을 엽니다. 왼쪽 탭에서 위치와 이동, 모양과 크기, 기본 동작을 나누어 설정할 수 있습니다. 오버레이의 빈 공간을 드래그하면 위치가 자동 저장되며, 위치 리모컨은 저장 위치를 바꾸지 않고 한 번만 이동합니다. 전체 배율은 글씨·버튼·여백·창 크기를 함께 조절하고, 압축 모드에서는 별도의 추가 축소 배율을 적용하지 않습니다. 핀 버튼은 **항상 위에 표시**를 켜거나 끕니다.

창 닫기 버튼은 강제 종료가 아닌 Windows 표준 종료 요청을 사용합니다. 저장하지 않은 작업이 있으면 대상 앱의 저장 확인 창이 표시될 수 있습니다.

## 설정 파일

설정은 다음 위치에 자동 저장됩니다.

~~~
%APPDATA%\Switchboard\settings.json
~~~

기본값으로 초기화하려면 Switchboard를 종료하고 위 파일을 삭제한 뒤 다시 실행하세요.

## 알려진 제한 사항

- 간헐적 Alt+Tab 먹통과 바탕화면까지 클릭이 막히는 문제는 조사 중입니다. v0.4.2은 정렬 메뉴 정리 누락을 수정하고 입력 상태 로그를 추가합니다. 재발하면 강제 종료 전에 Esc로 풀리는지 확인해 주세요.

- 관리자 권한 창과 보안 데스크톱의 창은 Windows 포커스 제한 때문에 활성화에 실패할 수 있습니다.
- 현재 배포 파일에는 디지털 코드 서명이 없어 SmartScreen 경고가 표시될 수 있습니다.
- 현재는 Alt+Tab 훅을 끄는 별도 설정이 없습니다. 기본 Windows Alt+Tab을 사용하려면 Switchboard를 종료해야 합니다.
- V1에서는 가상 데스크톱 관리, 창 자동 배치, 타임라인 기능을 제공하지 않습니다.

## 개발 환경

- Windows 11
- [.NET 10 SDK](https://dotnet.microsoft.com/download/dotnet/10.0)
- WPF / Win32 / DWM

~~~powershell
git clone https://github.com/ai-blink/alt-tab.git
cd alt-tab
dotnet build Switchboard.slnx --nologo
dotnet test Switchboard.slnx --nologo
dotnet run --project src/Switchboard.App/Switchboard.App.csproj
~~~

## 배포 빌드

Windows x64 자체 포함 단일 실행 파일을 만들려면 다음 명령을 사용합니다.

~~~powershell
dotnet publish src/Switchboard.App/Switchboard.App.csproj `
  -c Release `
  -r win-x64 `
  --self-contained true `
  --nologo `
  -o artifacts/release/win-x64 `
  -p:PublishSingleFile=true `
  -p:IncludeNativeLibrariesForSelfExtract=true `
  -p:PublishTrimmed=false `
  -p:DebugType=None `
  -p:DebugSymbols=false
~~~

배포 빌드는 LICENSE.txt와, 함께 들어가는 외부 구성 요소의 고지를 담은 licenses 폴더도 만듭니다. 둘 다 배포 ZIP에 넣으세요.

배포 ZIP 이름은 Switchboard-v{버전}-win-x64-Portable.zip 형식을 사용합니다. 버전별 변경 사항은 [CHANGELOG.md](CHANGELOG.md)에서 확인할 수 있습니다.

## 프로젝트 문서

| 문서 | 역할 |
| --- | --- |
| [CLAUDE.md](CLAUDE.md) | 프로젝트 작업 규칙과 표준 명령의 유일한 정본 진입점 |
| [현재 컨텍스트](rules/dev-context.md) · [진행](rules/dev-progress.md) · [로드맵](rules/dev-roadmap.md) | 현재 슬라이스, 검증 상태, 다음 작업 |
| [아키텍처](rules/dev-arch.md) · [UX 원칙](rules/dev-ux.md) · [결정](rules/dev-decisions.md) | 지속적으로 적용할 구현 경계와 제품 결정 |
| [계획](notes/plans/) · [실행 기록](notes/runs/) · [Stitch 참고자료](references/stitch/) | 과거 계획과 검증 근거이며, 현재 상태의 정본은 아님 |

## 프로젝트 구조

- src/Switchboard.App: WPF 셸, 화면, ViewModel, 사용자 설정
- src/Switchboard.Core: 창 모델, 필터링, 정렬, 레이아웃 계산
- src/Switchboard.Native: Win32/DWM 창 열거, 단축키, 전경 활성화
- tests/Switchboard.Tests: Core 및 입력·갱신 동작 테스트

문제 제보는 [GitHub Issues](https://github.com/ai-blink/alt-tab/issues)에 재현 절차와 Windows 버전을 함께 남겨 주세요.

## 라이선스

**개인 사용 무료.** 개인이 비상업 목적으로 사용하는 것은 무료입니다.

회사·단체·의뢰 업무에서의 사용, 상업적 이용, 재배포·판매, 수정본 제작·배포는 제작자의 허가가 필요합니다. [ikseon@blinklabs.co.kr](mailto:ikseon@blinklabs.co.kr)로 이메일 주시면 협의합니다. 소스 코드는 참고용으로만 볼 수 있습니다.

Copyright © 2026 장익선(BlinkLabs). All rights reserved. 자세한 내용은 [LICENSE](LICENSE)(영문 원문이 우선)를 참고하세요.
