# Scripts Code Structure Flowchart

`Assets/Scripts` 기준으로 현재 프로젝트의 코드 구조와 실행 흐름을 한눈에 볼 수 있게 정리한 문서입니다.

## 1. Folder Structure

```text
Assets/Scripts
├─ BackGround
│  └─ RandomLight.cs
├─ Cradit
│  └─ ButtonImageControl.cs
├─ Interactive
│  ├─ PotionHeater.cs
│  └─ PotionPaper.cs
├─ News
│  ├─ NewspaperManager.cs
│  ├─ NewspaperController.cs
│  └─ NewspaperContent.cs
├─ Npc
│  ├─ NPCController.cs
│  ├─ NPCFader.cs
│  ├─ NPCInner.cs
│  └─ Text
│     ├─ TextPopup.cs
│     ├─ DialogueManager.cs
│     └─ DialogueDatabase.cs
├─ Potion
│  ├─ PotionManager.cs
│  ├─ PotionState.cs
│  ├─ PotionRule.cs
│  ├─ PotionClicker.cs
│  └─ PotionData
│     ├─ PotionData.cs
│     └─ RandomPotionData.cs
└─ Sound
   ├─ VolumeSystem.cs
   ├─ SoundSettingsUIManager.cs
   ├─ ButtonClickSound.cs
   ├─ ButtonSoundWithVolume.cs
   ├─ SceneChanger.cs
   └─ Setting.cs
```

## 2. Role Summary

- `Npc`
  NPC 입장/퇴장, 대사 출력, 포션 등장 타이밍을 관리하는 메인 흐름 축입니다.
- `Potion`
  포션 데이터, 상태 변화, 드래그 상호작용, 판정 로직을 담당합니다.
- `Interactive`
  검사지 UI 열기/닫기, 히터와 같은 월드 상호작용 보조 스크립트입니다.
- `News`
  신문 UI 표시, 기사 순환, 열기/닫기 흐름을 담당합니다.
- `Sound`
  전체 볼륨 시스템, 설정 UI, 버튼 클릭 사운드, 씬 전환을 담당합니다.
- `BackGround`, `Cradit`
  배경 연출 및 크레딧 화면 보조 UI 스크립트입니다.

## 3. High-Level Dependency Map

```mermaid
flowchart LR
    NPCController --> NPCFader
    NPCController --> NPCInner
    NPCController --> TextPopup
    NPCController --> PotionManager

    PotionClicker --> PotionState
    PotionState --> PotionManager
    PotionRule --> PotionManager
    PotionRule --> PotionState
    PotionManager --> PotionData
    PotionData --> RandomPotionData

    NewspaperManager --> NewspaperController
    NewspaperManager --> NewspaperContent

    SoundSettingsUIManager --> VolumeSystem
    ButtonClickSound --> VolumeSystem
    ButtonSoundWithVolume --> VolumeSystem
```

## 4. Main Gameplay Flow

가장 중요한 실제 플레이 루프는 `NPCController` 중심으로 흘러갑니다.

```mermaid
flowchart TD
    A[ShowNPC 호출] --> B[PotionManager.RefreshPotionData]
    B --> C[NPCFader.Show]
    C --> D[NPCInner.StartEnter]
    D --> E[NPC가 stayPoint 도착]
    E --> F[TextPopup.Show 기본 대사]
    F --> G[마우스 클릭]
    G --> H[NPCController.SpawnPotion]
    H --> I[포션이 시작 위치로 이동]
    I --> J[PotionClicker로 포션 드래그]
    J --> K[PotionState 상태 변경\nHeating / Mixing / Fireing]
    K --> L[PotionRule.CheckPotion]
    L --> M{승인 여부}
    M -->|승인| N[NPCController.ApprovePotion]
    M -->|거절| O[NPCController.RejectPotion]
    N --> P[결과 대사 출력]
    O --> P
    P --> Q[NPCInner.StartExit]
    Q --> R[대사 숨김]
    R --> S[잠시 대기]
    S --> A
```

## 5. NPC Sub Flow

```mermaid
flowchart TD
    A[NPCController.Update] --> B[UpdatePotionSpawnState]
    A --> C[UpdateDialogueState]
    A --> D[HandlePotionSpawnInput]
    A --> E[MoveSpawnedPotion]

    B --> F[NPCInner.IsInside / IsMoving 확인]
    C --> G[입장 완료 시 TextPopup.Show]
    D --> H[클릭 시 포션 활성화]
    E --> I[potionSpawnPoint -> potionStartPos 보간 이동]
```

## 6. Potion Sub Flow

```mermaid
flowchart TD
    A[PotionManager.Awake] --> B[RefreshPotionData]
    B --> C[PotionData.InputRndomData]
    C --> D[포션 이름/설명/색상 반영]

    E[PotionClicker.Update] --> F[포션 클릭 감지]
    F --> G[드래그 이동]
    G --> H[이동 속도 계산]
    H --> I[PotionState.PotionMixing]

    J[트리거 진입] --> K{태그 검사}
    K -->|Boil| L[PotionState.PotionHeating true]
    K -->|Heat| M[PotionState.PotionFireing true]
    J --> N[트리거 이탈 시 상태 false]

    O[PotionState.Update] --> P[PotionBoiler]
    O --> Q[PotionMixer]
    O --> R[PotionBurner]
    P --> S[끓기 연출]
    Q --> T[색상 변화]
    R --> U[촛불 색/조명 변화]
```

## 7. UI / Utility Flow

```mermaid
flowchart TD
    A[NewspaperManager.Start] --> B[열기 버튼 등록]
    B --> C[OpenNewspaper]
    C --> D[NewspaperContent.NextNews]
    D --> E[NewspaperController.Open]
    E --> F[패널 표시 / 페이드 인]
    F --> G[패널 클릭]
    G --> H[NewspaperController.Close]

    I[SoundSettingsUIManager.Start] --> J[VolumeSystem 동기화]
    J --> K[슬라이더 변경]
    K --> L[VolumeSystem.SetBGMVolume / SetSFXVolume]
    J --> M[음소거 버튼]
    M --> N[VolumeSystem.ToggleMute]

    O[PotionPaper 클릭] --> P[검사지 UI 열기]
    P --> Q[바깥 클릭 시 닫기]
```

## 8. Notes

- 현재 메인 플레이 루프의 중심은 `NPCController -> PotionManager/PotionClicker/PotionState -> PotionRule` 입니다.
- `DialogueManager`, `DialogueDatabase` 는 현재 코드 참조상 메인 루프에 직접 연결되어 있지 않아, 확장용 또는 이전 구조의 흔적으로 보입니다.
- `PotionRule.CheckPotion()` 은 중요한 판정 로직이지만, 현재 검색 기준으로 명시적인 호출 지점이 보이지 않아 연결 확인이 한 번 더 필요합니다.
- `Setting.cs`, `ButtonImageControl.cs`, `RandomLight.cs`, `SceneChanger.cs` 는 비교적 독립적인 보조 스크립트입니다.
