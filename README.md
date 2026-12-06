# thirdpartylib

## 백업 정보

- **한 줄 설명**: 다른 회사 장비·시스템과 연동하는 라이브러리 모음이에요 — 쿠도 IntelliVIX 영상분석, 이노뎁 VURIX VMS, Netro MAM, 다빛 전광판, 오로라(Aurora) 비상벨.
- **소속과 시기**: ㈜서경산업 R&D 부서 재직 중(2020–2024) 개발. 커밋 기간 2021-06-08 ~ 2024-02-20.
- **내 기여**: 전체 커밋 37개 중 24개(작성자 이름 `최성훈`, `shark`, `shark667`, `sunghun`). 나머지는 같은 부서 동료들의 커밋이에요.
- **브랜치**: `main`(기본), `EP`(2022-09~11 스마트 쉼터 버전 — LG 비콘 연계, 카메라 스냅샷·웹 이벤트 업로드, 비상벨 스케줄 규칙, 은평 1차 배포판; EP는 은평으로 보여요(추정)), `제천`(`EP` 내용에 2023-06~2024-02 제천 우회전 차로 보행자 통행·세로 전광판 작업을 더한 것).
- 공개 전환(2026-12-06): 비밀번호·토큰 값은 ********로 가렸어요.

### 주요 구성 (`main` 기준)

| 위치 | 하는 일 |
|---|---|
| `Cudo/` | 쿠도 IntelliVIX 영상분석 연동 라이브러리, 시험 프로그램, 연계 서버(`CudoIntellivixServer`) — 제주 클린하우스 사업 연계로 시작(커밋 기록 기준) |
| `InnodepVMS/` | 이노뎁 VURIX VMS REST API 연동 라이브러리와 시험 프로그램(`VMSTest`) |
| `Netro/` | Netro MAM 웹소켓 연동 라이브러리(`NetroMAMLib`) |
| `Dabit/` | 다빛 전광판 연동 라이브러리 |
| `EmergencyBellLib/` | 오로라 비상벨 연동 라이브러리(2023-09) |
| `1.Doc/` | IntelliVIX Web API 매뉴얼, VURIX REST API 매뉴얼, Netro 시험 데이터 |

`EP`·`제천` 브랜치에는 `LGElectronics/`(LG 비콘 연계) 폴더가 더 있어요.

### 기술

- C#, .NET Framework 4.6.1·4.7.1, Visual Studio 2017 솔루션(모듈별 `.sln`)
- RestSharp, WebSocket4Net, SuperSocket.ClientEngine, WatsonWebsocket, log4net, Newtonsoft.Json, MySql.Data, Telerik UI for WPF(서버·시험 프로그램)

### 빌드 메모

- 일부 솔루션(`Cudo/CudoIntellivixServer.sln`, `InnodepVMS/InnodepVMSLib.sln`, `Netro/Netro.sln`)이 옆 저장소 `ictskcommon`(IctSkCommon, SimpleHttpServer)을 상대 경로로 참조해요. 같은 상위 폴더에 나란히 두면 돼요.
- Telerik을 쓰는 프로젝트는 Telerik UI for WPF(상용)가 설치돼 있어야 해요.

### 백업 메모

- 원본 위치: Google Drive `내 드라이브/main_archive/2026-11-05/원본파일/ictsk/Main/Git/thirdpartylib` (회사 Git 서버에서 받아 둔 작업 사본)
- 백업일: 2026-12-06 — 전체 커밋 37개를 그대로 옮겼어요. 원본 사본의 로컬 브랜치와 서버 추적 브랜치(`origin/*`)를 합쳐, 이름마다 더 앞선 쪽 커밋을 브랜치로 올렸어요(`EP`는 원본 PC 쪽이 1커밋 앞서 있음, `제천`은 서버 추적 브랜치에서 가져옴).
- 이력에서 뺀 파일: 없음.
- 공개 저장소예요(2026-12-06 공개). 원본 이력은 비공개 보관본에 따로 있어요.
