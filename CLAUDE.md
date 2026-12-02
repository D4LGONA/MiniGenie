# 미니지니: 화면 속 작은 친구 — 프로젝트 문서

> 이 문서는 Claude Code가 프로젝트를 이어받을 때 읽는 문서예요.
> 유니티 프로젝트 루트(`Assets` 폴더가 있는 곳)에 `CLAUDE.md`라는 이름으로 두면 Claude Code가 자동으로 읽어요.
> 마지막 정리: 2026-12-02

---

## 0. 먼저 알아 둘 것 (작업 방식)

- **개발자**: 김해님 (1인 개발, 기획·개발·그림 모두 직접)
- **본인이 직접 개발하고 싶어 해요.** Claude가 프로젝트 파일을 대신 고치거나 넣지 말고, **코드와 설명을 주면 본인이 직접 넣는 방식**으로 진행해요. 자동 설정 스크립트로 한 번에 처리하는 것도 거절했어요.
- 설명은 **왜 그렇게 하는지**까지 쉽게 풀어 주세요. 비유가 있으면 이해가 빨라요. (예: 피벗 = 압정 구멍, HDR 버퍼 = 투명도 칸이 없는 택배 상자)
- 코드는 **파일 첨부보다 답변 안에 코드 블록으로 바로 보여 주는 걸** 선호해요.
- 확실하지 않은 건 단정하지 말고, **검증하거나 "확인 안 됨"이라고 말해 주세요.** (HDR 원인을 성급하게 "결정적"이라고 했다가 다시 검증한 적 있음)
- 작업할 때마다 **네이버 블로그 개발일지**를 써요. 글과 이미지 정리도 같이 도와주세요. (8장 참고)

---

## 1. 게임 한눈에 보기

| 항목 | 내용 |
| --- | --- |
| 이름 | **미니지니** (캐릭터 이름 겸 게임 제목) · 부제: **화면 속 작은 친구** |
| 장르 | 데스크톱 방치형 육성 + 유전 수집 시뮬레이션 |
| 플랫폼 | PC, Windows 먼저 |
| 엔진 | **Unity 6.6 (6000.6.11f1)**, URP, Universal 2D 템플릿 |
| 목표 | **12월 한 달 안에 완성해서 공개** (먼저 itch.io 무료 공개, 이후 스팀 검토) |
| 용도 | 포트폴리오 (IT·게임회사 마케터 지원용: 게임 + 알린 과정 + 숫자) |

**한 줄 소개**: 바탕화면 위에 사는 작은 친구를 키우고, 짝을 지어 대를 이으며, 숨어 있던 유전자로 희귀한 아이를 모으는 게임.

---

## 2. 기획 (확정된 것)

### 2.1 핵심 재미와 디자인 기둥

핵심 재미는 **"이번엔 어떤 아이가 태어날까"** 하는 두근거림. 새 기능은 아래 기둥에 맞는지로 판단해요.

1. **두근두근 탄생**: 알이 깨기 전까지 모름. 부화할 때 귀 → 눈 → 꼬리 순서로 하나씩 공개.
2. **띄워 두는 힐링**: 바탕화면에서 알아서 지냄. 클릭을 강요하지 않고, 방치해도 죽지 않고 시무룩해질 뿐.
3. **나만의 혈통**: 도감, 가계도, 희귀 부위 모으기.

**하지 않을 것**: 죽음·벌칙, 과금, 연속 출석 보상처럼 매일 접속을 강요하는 장치.

### 2.2 화면

- **작업 표시줄을 뺀 화면 전체**를 덮는 투명 창. (처음엔 화면 아래 띠 모양이었다가 전체 화면으로 바꿈)
- 내 미니지니 한 마리가 화면 위에 있음. 캐릭터 밖은 클릭이 뒤의 창으로 통과.

### 2.3 생명체와 한 세대

- 생명체: 상상 속 동물 **미니지니**. 토끼귀·고양이귀·강아지귀처럼 부위마다 다른 동물이 섞이는 **잡탕**.
- 시간은 **실제 시간**으로 흐르고, 게임을 꺼 둔 동안에도 자람.
- **한 세대 = 약 3일** (사용자가 확정)

| 단계 | 기간 (실제 시간) | 할 수 있는 것 |
| --- | --- | --- |
| 알 | 2시간 | 쓰다듬기만, 가끔 흔들림 |
| 아기 | 1일 | 돌보기 시작, 부위가 작게 보임 |
| 어린이 | 2일 | 돌아다니기, 놀기 |
| 성체 | 짝을 고를 때까지 | 짝 후보와 교배하면 바로 여행을 떠남 |

- **상태 수치**: 배고픔, 기분, 청결 (0~100). 시간이 지나면 줄고, 0이면 시무룩 + 성장 멈춤. 죽지 않음.
- **돌보기**: 밥 주기, 쓰다듬기, 놀아주기, 씻기기. 미니지니를 클릭하면 작은 메뉴가 뜨는 방식.
- **꺼 둔 동안**: 마지막 저장 시각과 현재 시각의 차이로 계산. 꺼 둔 동안엔 수치가 30 아래로 안 떨어짐 ("미안해"가 아니라 "반가워").
- **개발자용 시간 배속**: 테스트와 트레일러 촬영용으로 처음부터 넣기.

### 2.4 교배와 세대 교체

- 성체가 되면 **랜덤 유전자를 가진 NPC 미니지니 3마리**가 짝 후보로 나옴.
- 그중 한 마리를 **플레이어가 직접 고름**.
- **직접 다시 뽑기 없음.** 대신 **하루에 한 번 새 후보로 바뀜.**
- 가끔 희귀 부위를 가진 후보가 섞임. 짝 후보가 **새 유전자가 들어오는 유일한 통로**.
- 교배하면 **알이 하나** 생기고, **부모 둘 다 바로 여행**을 떠남. 그 알이 다음 세대의 주인공.
- 떠난 아이는 도감과 가계도에 남음. **여행지 엽서는 다음 업데이트**.

### 2.5 유전 시스템

**형질**: 귀, 눈, 입, 얼굴 장식, 꼬리 **5부위** × 부위마다 **모양 3종**. 부위마다 모양과 색을 따로 물려받음.
**몸통**: 모양은 고정, **색만 유전**. 색 유전자는 몸통 포함 **총 6개**. (몸통 색 하나로 머리·몸통·팔·다리를 함께 칠함)

**모양: 우성·열성 유전**
- 부위마다 유전자 2개, 부모에게서 하나씩 랜덤으로 받음.
- 모양마다 우선순위 숫자가 있고 높은 쪽이 겉모습. 예: 강아지귀(3) > 고양이귀(2) > 토끼귀(1).
- 낮은 쪽은 숨어 있다가 자식 대에서 나타남. ("부모 둘 다 고양이귀인데 토끼귀가 나왔다!")

**색: 섞임 유전**
- 저장·표시는 RGB, 섞을 때만 HSV로 계산. (RGB 평균은 대를 거듭할수록 회색·갈색으로 탁해짐)
- 자식 색상은 부모 사이 랜덤 지점 + ±10도 흔들림. 채도·밝기는 바닥값을 둠.

```csharp
Color ChildColor(Color a, Color b) {
    Color.RGBToHSV(a, out float h1, out float s1, out float v1);
    Color.RGBToHSV(b, out float h2, out float s2, out float v2);
    float t = Random.value;
    float dh = Mathf.DeltaAngle(h1 * 360f, h2 * 360f) / 360f;
    float h = Mathf.Repeat(h1 + dh * t + Random.Range(-0.03f, 0.03f), 1f);
    float s = Mathf.Max(Mathf.Lerp(s1, s2, t), 0.35f);
    float v = Mathf.Max(Mathf.Lerp(v1, v2, t), 0.6f);
    return Color.HSVToRGB(h, s, v);
}
```

**돌연변이**: 교배할 때 부위마다 2% 확률로 희귀 모양(뿔, 천사 링, 나비 더듬이 등)이 생기거나 색상이 크게 튐. 희귀 모양은 열성이라 두 개를 모아야 보임.

**교배 예시**

| | 귀 유전자 | 귀 겉모습 | 귀 색 |
| --- | --- | --- | --- |
| 부모 A | 고양이 / 토끼 | 고양이귀 | 빨강 (230, 80, 80) |
| 부모 B | 고양이 / 토끼 | 고양이귀 | 노랑 (240, 210, 90) |
| 자식 | 둘 중 하나씩 | 75% 고양이귀, 25% 토끼귀 | 주황 계열, 형제마다 조금씩 다름 |

5부위 × 3종 = 모양 조합 243가지, 색은 부위마다 따로라 사실상 같은 개체가 없음.

**지금 쓰는 더미 모양 3종** (최종 확정 전, 바뀔 수 있음)

| 부위 | 파일 |
| --- | --- |
| 귀 | ear_rabbit / ear_cat / ear_dog |
| 눈 | eyes_round / eyes_sleepy / eyes_sparkle |
| 입 | mouth_w / mouth_fang / mouth_tongue |
| 얼굴 장식 | deco_blush / deco_freckles / deco_star |
| 꼬리 | tail_pompom / tail_cat / tail_fox |

### 2.6 아트

- **말랑 2D** (굵은 외곽선 + 단색)로 확정. 인스타툰 그림체와 맞출 예정.
- 형태: **넓적하고 큰 머리 + 작고 좁은 몸통 + 아래로 뻗은 지느러미 같은 팔 + 짧은 다리 두 개** (사용자 손그림 스케치 기준)
- 파츠는 **흰색으로 그리고 색은 코드로 입힘** (`SpriteRenderer.color`). 외곽선은 진한 색이라 색을 곱해도 그대로 남음.
- 지금은 **더미 그림**. 나중에 사용자가 직접 그린 그림을 **같은 파일 이름, 같은 캔버스(512×512), 같은 피벗**으로 덮어쓰면 코드 수정 없이 바뀜.
- 기본 색은 파스텔, 희귀색만 반짝임이나 그라데이션.

### 2.7 온라인 (나중에)

1. 데모: 오프라인만
2. 교배 코드: 유전자를 짧은 문자열로 내보내고, 친구가 입력하면 '방문 미니지니'로 와서 한 번 교배 (서버 없음)
3. 스팀 기능: 도감 업적 등

---

## 3. 지금까지 만든 것 (1일차, 2026-12-01)

✅ 기획 정리
✅ 더미 파츠 21장 제작 및 유니티 설정
✅ 캐릭터 조립 (계층 구조, 정렬 순서, 팔다리 관절 피벗)
✅ 바탕화면 위 투명 창 + 항상 맨 위 고정 + 클릭 통과 (빌드에서 동작 확인)
✅ 중력 + 마우스로 잡아서 옮기기 + 던지기 (빌드에서 동작 확인)
⬜ 걷기 (스크립트는 있지만 아직 안 붙임, 중력과 연동 필요)
⬜ 우클릭 메뉴 / 종료 방법 (지금은 작업 표시줄 아이콘 우클릭으로만 끌 수 있음)

### 3.1 스프라이트 설정

- 폴더: `Assets/_MiniGenie/Sprites/` 아래 Arms, Body, Deco, Ears, Eyes, Head, Legs, Mouth, Tail
- 모든 그림: **512×512 같은 캔버스**, Texture Type: Sprite (2D and UI), **Sprite Mode: Single**, **Pixels Per Unit: 256** (그림 1장 = 2유닛), Pivot: Center
- **팔다리 4장만 Custom Pivot** (관절 위치). 사용자가 Sprite Editor에서 직접 잡음. 예: leg_L = (0.445, 0.12)
- 피벗을 옮긴 오브젝트의 위치 공식 (캔버스가 2유닛이라서):
  - `Position X = Pivot X × 2 − 1`
  - `Position Y = Pivot Y × 2 − 1`
  - 오른쪽 팔다리는 Pivot X를 `1 − (왼쪽 X)`로 하면 좌우 대칭.

### 3.2 씬 구조 (SampleScene)

```
SampleScene
 ├ Main Camera
 ├ Global Light 2D
 ├ Character            ← Box Collider 2D, CharacterDrag
 │  └ Visual            ← 좌우 뒤집기·통통 튀기 연출용
 │     ├ body
 │     │  ├ arm_R, arm_L
 │     │  ├ leg_R, leg_L
 │     │  └ Tail
 │     └ head
 │        ├ ear_cat
 │        ├ deco_blush
 │        ├ eyes_sparkle
 │        └ mouth_fang
 └ WindowManager        ← TransparentWindow (Cam = Main Camera)
```

- 얼굴 파츠는 head 아래, 팔다리·꼬리는 body 아래 (사용자가 직접 설계: 머리만 기울여도 얼굴이 같이 움직임)
- 실제 위치 이동은 Character, 연출은 Visual 담당

### 3.3 Order in Layer (뒤 → 앞)

| 숫자 | 파츠 |
| --- | --- |
| 0 | 꼬리 |
| 1 | 다리 (leg_L, leg_R) |
| 2 | 몸통 (body) |
| 3 | 팔 (arm_L, arm_R) |
| 4 | 귀 |
| 5 | 머리 (head) |
| 6 | 얼굴 장식 |
| 7 | 눈 |
| 8 | 입 |

계층(같이 움직이는 묶음)과 Order in Layer(앞뒤 순서)는 별개.

### 3.4 스크립트 (`Assets/_MiniGenie/Scripts/`)

| 파일 | 붙은 곳 | 상태 | 하는 일 |
| --- | --- | --- | --- |
| `TransparentWindow.cs` | WindowManager | ✅ 사용 중 | 투명 창, 항상 맨 위, 작업 영역 전체 크기, 클릭 통과, 카메라 크기 맞춤 (1유닛 = 75px) |
| `CharacterDrag.cs` | Character | ✅ 사용 중 | 중력, 바닥 착지, 잡기, 던지기, 벽·바닥 튕기기 |
| `MiniGenieWalker.cs` | (안 붙임) | ⬜ 보류 | 쉬기/걷기, 팔다리 흔들기, 숨쉬기. **중력·드래그와 연동하도록 고쳐야 함** |

전체 코드는 맨 아래 **부록**에 있어요.

**두 스크립트 연결 포인트**: `CharacterDrag.IsAnyDragging`(static)이 true인 동안 TransparentWindow가 클릭 통과를 끔. (마우스를 빨리 움직이면 커서가 캐릭터 밖으로 나가서 놓치는 문제 해결)

### 3.5 꼭 유지해야 하는 설정

**Project Settings → Player (Windows 탭)**
- Resolution and Presentation
  - Fullscreen Mode: **Windowed**
  - Run In Background: **켬**
  - Use DXGI flip model swapchain for D3D11: **끔** (켜져 있으면 투명 안 됨)
- Other Settings → Rendering
  - Auto Graphics API for Windows: **끔**, 목록 맨 위 **Direct3D11** (창 제목에 `<DX11>` 표시됨)
- Active Input Handling: Input System Package (New) 또는 Both (`Mouse.current` 사용)

**URP 에셋 (`Assets/Settings/UniversalRP`)**
- Quality → **HDR: 끔** ← 켜면 배경이 까매짐 (아래 4.1)

**Main Camera**
- Projection: Orthographic (Size는 TransparentWindow가 자동 계산)
- Background Type: Solid Color, 알파 0
- Post Processing: 끔

**Box Collider 2D (Character)**: 캐릭터 발끝까지 덮어야 함. 콜라이더 아래쪽이 '발바닥'으로 쓰임.

---

## 4. 삽질 기록 (같은 실수 반복 방지)

### 4.1 투명 창 배경이 까맣게 나옴 → 원인: URP HDR (검증 완료)
- URP에서 HDR을 켜면 카메라가 **R11G11B10(B10G11R11_UFloatPack32) 형식** 버퍼에 먼저 그림. 이 형식에는 **알파 채널이 없어서** 배경 알파 0이 사라지고 불투명한 검정이 됨.
- **사용자가 HDR만 다시 켜고 빌드해서 다시 까매지는 것을 확인함.** URP 에셋에도 "Camera back-buffer format does not support alpha channel. Final output will be opaque." 경고가 뜸.
- 같이 바꾼 것: Direct3D11, Windowed, DXGI flip model 끔.
- HDR을 꼭 켜야 하면 HDR Precision 64 Bits(⋮ → Show All Advanced Properties)로 알파를 살릴 수 있지만 메모리를 두 배로 씀. 가벼운 게임이라 안 씀.

### 4.2 Sprite Mode가 Multiple이라 그림이 잘림
- 빈 공간이 자동으로 잘려서 크기가 제각각 → 같은 캔버스에 겹치는 방식이 깨짐. **Single**로 해결.

### 4.3 피벗을 옮기면 위치가 밀림
- 유니티는 피벗 지점을 Position에 둠. 피벗을 옮기면 위치도 옮겨야 함 (3.1 공식).

### 4.4 투명 창 기능은 에디터에서 확인 불가
- Windows API 코드는 `#if !UNITY_EDITOR && UNITY_STANDALONE_WIN`으로 감쌈. **빌드해야만 확인 가능.**
- 중력·드래그는 에디터 Game 창에서 테스트 가능.

### 4.5 Unity 6.6 Fast Enter Play Mode
- 새 프로젝트는 Play할 때 도메인을 다시 불러오지 않음 → `static` 변수가 초기화 안 됨. static을 쓸 때는 OnDisable 등에서 직접 초기화.

---

## 5. 다음 할 일

### 1주차 남은 것
1. **깃허브 커밋** (유니티 허브에서 연결한 GitHub 저장소 `MiniGenie`)
2. **걷기**: MiniGenieWalker를 중력과 연동. 바닥에 있을 때만 걷고, 잡혀 있거나 떨어지는 중엔 멈춤. 걷기 범위는 화면 전체 너비.
3. **우클릭 메뉴**: 캐릭터 우클릭 → 작은 메뉴 (일단 '종료'). 나중에 돌보기 메뉴로 확장.

### 2주차: 교배와 유전
- `PartShape` ScriptableObject (부위, 이름, 우선순위, 흑백 스프라이트, 희귀 여부)
- `Genome` (부위 5곳 × 모양 유전자 2개 + 색 6개)
- 겉모습 적용 (우선순위 높은 모양 + 색 입히기)
- 교배 (부모에게서 하나씩 랜덤 → `ChildColor` → 돌연변이)
- 짝 후보 3마리 UI (하루 1회 갱신, 다시 뽑기 없음)

### 3주차: 돌보기와 성장
- 성장 단계 (알 → 아기 → 어린이 → 성체), 상태 수치, 돌보기 메뉴
- 저장 (JSON, `Application.persistentDataPath`, 마지막 저장 시각)
- 꺼 둔 동안 경과 시간 계산, 시간 배속 디버그 기능
- 도감, 가계도

### 4주차: 다듬어서 공개
- 그림 교체(직접 그린 그림), 사운드, 버그 수정
- itch.io 공개, 트레일러 GIF, 숫자 정리 (다운로드 수, 개발일지 조회수)

### 아직 정할 것
- 부위별 모양 3종 최종 확정 (지금은 더미)
- 교배 횟수 제한·대기 시간 세부 (현재: 성체 1회 교배 → 세대 교체)

---

## 6. 기술 설계 메모 (계획)

| 부분 | 설계 |
| --- | --- |
| 모양 데이터 | ScriptableObject `PartShape` |
| 유전자 | `Genome`: 부위 5곳 × 모양 유전자 2개 + 색 6개 |
| 개체 | `MiniGenie`: 이름, Genome, 성장 단계, 상태 수치, 태어난 시각, 부모 ID |
| 겉모습 | 부위마다 우선순위 높은 모양 선택 + `SpriteRenderer.color` |
| 교배 | 부모에게서 하나씩 랜덤 → `ChildColor` → 돌연변이 체크 |
| 저장 | JSON (`Application.persistentDataPath`), 마지막 저장 시각 포함 |
| 최적화 | 30fps 제한(적용됨), 상태 계산은 1초에 한 번 |

---

## 7. 포트폴리오·마케팅

- 목표 직무: IT·게임회사 **마케터**. 포트폴리오 = **게임 + 알린 과정 + 숫자**.
- 기록할 숫자: 다운로드 수, 개발일지 조회수, (스팀 진출 시) 위시리스트 수, 평균 플레이 시간.
- 홍보 소재: "부모 둘 다 고양이귀인데 토끼귀가 나왔다" 같은 반전 순간 GIF, 교배 코드 공유.
- 포트폴리오 문서 순서: 문제 정의 → 기획 → 구현 → 홍보 → 결과(숫자·배운 점)

---

## 8. 블로그 개발일지 규칙

- **네이버 블로그**에 작업한 날마다 씀.
- **제목 형식**: `[퇴사 후 게임 개발 #N] 부제` (1편: "내 바탕화면에 작은 친구가 살아요")
- 본문에서 **게임 이름(미니지니)은 아직 밝히지 않음.** "작은 친구", "캐릭터"로 씀.
- 사용자는 **퇴사 후** 개발 중 (회사 다니는 것처럼 쓰지 말 것). 주말엔 알바.
- 구성: 들어가며 → 어떤 게임인가요? → N일차에 한 일(①②③…) → 각 작업마다 `[기술 메모]`, `[삽질 기록]` → 정리 → 한 달 계획 → 다음 예고 → 해시태그
- 말투: 친근한 존댓말 ("~했어요", 가끔 "ㅠㅠ")
- 붙여 넣기용으로는 **마크다운 기호 없는 텍스트(코드 블록)**로 줌. 소제목은 사용자가 블로그에서 굵게 처리.
- 이미지: 스크린샷에 분홍 테두리·말풍선으로 설명을 넣고, 파일 이름 앞에 글 순서 번호를 붙여서 **한 장씩 따로** 전달.
- 해시태그 예: `#퇴사 #게임개발 #개발일지 #인디게임 #유니티 #1인개발 #데스크톱펫 #WindowsAPI`
- 1편에 첫 댓글(기술 질문)이 달림 → 독자 중 개발자가 있음. 기술 내용은 정확하게.

---

## 부록: 현재 스크립트 전체

### TransparentWindow.cs

> WindowManager에 붙음. 사용 중.

```csharp
using System;
using System.Collections;
using System.Runtime.InteropServices;
using UnityEngine;

/// <summary>
/// 게임 창을 바탕화면 위의 투명한 막처럼 만든다.
/// - 창 테두리 없음, 배경 투명
/// - 항상 다른 창보다 위에 고정
/// - 작업 표시줄을 뺀 화면 전체 크기
/// - 캐릭터 위에서만 클릭을 받고, 나머지 영역은 클릭이 뒤로 통과
/// ※ Windows 기능을 쓰기 때문에 에디터에서는 동작하지 않고, 빌드한 실행 파일에서만 확인할 수 있다.
/// </summary>
public class TransparentWindow : MonoBehaviour
{
    [Tooltip("배경을 투명하게 그릴 카메라")]
    [SerializeField] Camera cam;

    [Tooltip("화면에서 1유닛이 몇 픽셀로 보일지 (캐릭터는 2유닛 크기)")]
    [SerializeField] float pixelsPerUnitOnScreen = 75f;

#if !UNITY_EDITOR && UNITY_STANDALONE_WIN
    // ---------- Windows 기능 빌려 오기 ----------
    [DllImport("user32.dll")] static extern IntPtr GetActiveWindow();
    [DllImport("user32.dll")] static extern int SetWindowLong(IntPtr hWnd, int nIndex, uint dwNewLong);
    [DllImport("user32.dll")] static extern bool SetWindowPos(IntPtr hWnd, IntPtr hWndInsertAfter, int x, int y, int cx, int cy, uint flags);
    [DllImport("user32.dll")] static extern bool SystemParametersInfo(uint action, uint param, ref RECT rect, uint winIni);
    [DllImport("user32.dll")] static extern bool GetCursorPos(out POINT point);
    [DllImport("user32.dll")] static extern bool ScreenToClient(IntPtr hWnd, ref POINT point);
    [DllImport("dwmapi.dll")] static extern int DwmExtendFrameIntoClientArea(IntPtr hWnd, ref MARGINS margins);

    struct MARGINS { public int left, right, top, bottom; }
    struct RECT { public int left, top, right, bottom; }
    struct POINT { public int x, y; }

    // Windows가 정해 둔 설정 번호
    const int GWL_STYLE = -16;
    const int GWL_EXSTYLE = -20;
    const uint WS_POPUP = 0x80000000;          // 테두리·제목 표시줄 없는 창
    const uint WS_VISIBLE = 0x10000000;        // 화면에 보이는 창
    const uint WS_EX_LAYERED = 0x00080000;     // 투명 처리가 가능한 창
    const uint WS_EX_TRANSPARENT = 0x00000020; // 클릭이 뒤로 통과하는 창
    const uint SPI_GETWORKAREA = 0x0030;       // 작업 표시줄을 뺀 화면 영역
    const uint SWP_SHOWWINDOW = 0x0040;
    static readonly IntPtr HWND_TOPMOST = new IntPtr(-1); // 항상 맨 위

    IntPtr hWnd;        // 우리 게임 창
    bool clickThrough;  // 지금 클릭이 통과되는 중인지
#endif

    void Awake()
    {
        Application.runInBackground = true;  // 다른 창을 쓰는 동안에도 계속 움직이게
        Application.targetFrameRate = 30;    // 띄워 두는 게임이라 30fps면 충분

        if (cam == null) cam = Camera.main;
        cam.backgroundColor = new Color(0f, 0f, 0f, 0f); // 알파 0 = 투명
        FitCamera();
    }

    /// <summary>화면 크기가 달라도 캐릭터가 항상 같은 픽셀 크기로 보이게 카메라를 맞춘다.</summary>
    void FitCamera()
    {
        cam.orthographicSize = Screen.height / (2f * pixelsPerUnitOnScreen);
    }

#if !UNITY_EDITOR && UNITY_STANDALONE_WIN
    IEnumerator Start()
    {
        // 1. 우리 게임 창을 찾는다
        hWnd = GetActiveWindow();

        // 2. 작업 표시줄을 뺀 화면 영역을 구한다
        var work = new RECT();
        SystemParametersInfo(SPI_GETWORKAREA, 0, ref work, 0);
        int width = work.right - work.left;
        int height = work.bottom - work.top;

        // 3. 게임 해상도를 그 크기로 바꾸고, 적용될 때까지 한 프레임 기다린다
        Screen.SetResolution(width, height, FullScreenMode.Windowed);
        yield return null;
        FitCamera();

        // 4. 테두리를 없애고, 창 전체를 투명하게 그릴 수 있게 한다
        SetWindowLong(hWnd, GWL_STYLE, WS_POPUP | WS_VISIBLE);
        var margins = new MARGINS { left = -1 };
        DwmExtendFrameIntoClientArea(hWnd, ref margins);

        // 5. 처음엔 클릭이 뒤로 통과하게
        SetClickThrough(true);

        // 6. 항상 맨 위에 고정하고, 작업 영역 전체에 맞춘다
        SetWindowPos(hWnd, HWND_TOPMOST, work.left, work.top, width, height, SWP_SHOWWINDOW);
    }

    void Update()
    {
        // 클릭이 통과하는 동안엔 유니티가 마우스 위치를 못 받기 때문에 Windows에서 직접 읽는다
        GetCursorPos(out POINT p);
        ScreenToClient(hWnd, ref p);

        // Windows는 y를 위에서 아래로, 유니티는 아래에서 위로 센다
        Vector3 screenPos = new Vector3(p.x, Screen.height - p.y, 0f);
        Vector2 worldPos = cam.ScreenToWorldPoint(screenPos);

        // 그 위치에 캐릭터(Collider2D)가 있을 때만 클릭을 받는다
        // 캐릭터를 잡고 끄는 중이면 마우스가 캐릭터 밖으로 나가도 클릭을 계속 받는다
        bool overCharacter = Physics2D.OverlapPoint(worldPos) != null || CharacterDrag.IsAnyDragging;
        if (overCharacter == clickThrough) SetClickThrough(!overCharacter);
    }

    void SetClickThrough(bool on)
    {
        clickThrough = on;
        SetWindowLong(hWnd, GWL_EXSTYLE, on ? (WS_EX_LAYERED | WS_EX_TRANSPARENT) : WS_EX_LAYERED);
    }
#endif
}
```

### CharacterDrag.cs

> Character에 붙음. 사용 중.

```csharp
using UnityEngine;
using UnityEngine.InputSystem;

/// <summary>
/// 캐릭터에 중력을 주고, 마우스로 잡아서 옮기거나 던질 수 있게 한다.
/// - 바닥 = 화면 맨 아래 (작업 표시줄 바로 위)
/// - 잡고 끌면 따라오고, 놓으면 떨어진다
/// - 휙 던지면 그 속도로 날아가고, 바닥·벽에 닿으면 살짝 튕긴다
/// Character 오브젝트에 붙인다. (Box Collider 2D 필요)
/// </summary>
[RequireComponent(typeof(Collider2D))]
public class CharacterDrag : MonoBehaviour
{
    /// <summary>지금 누군가 잡혀 있는지. 잡고 있는 동안엔 TransparentWindow가 클릭 통과를 끈다.</summary>
    public static bool IsAnyDragging { get; private set; }

    [Header("중력")]
    [SerializeField] float gravity = 30f;          // 초당 속도 변화 (유닛/초²)
    [SerializeField] float maxFallSpeed = 40f;     // 최대 낙하 속도

    [Header("던지기")]
    [SerializeField] float throwPower = 1f;        // 놓을 때 마우스 속도를 얼마나 이어받을지
    [SerializeField] float maxThrowSpeed = 25f;    // 너무 세게 날아가지 않게
    [SerializeField] float bounce = 0.3f;          // 바닥·벽에 부딪혔을 때 튕기는 정도 (0~1)
    [SerializeField] float groundFriction = 20f;   // 바닥에서 미끄러지다 멈추는 힘

    Camera cam;
    Collider2D col;
    Vector2 velocity;
    Vector3 grabOffset;   // 잡은 지점과 캐릭터 중심의 차이 (잡을 때 툭 튀지 않게)
    bool dragging;

    void Awake()
    {
        cam = Camera.main;
        col = GetComponent<Collider2D>();
    }

    void OnDisable()
    {
        if (dragging) IsAnyDragging = false;
        dragging = false;
    }

    void Update()
    {
        Mouse mouse = Mouse.current;
        if (mouse == null) return;

        Vector3 mouseWorld = cam.ScreenToWorldPoint(mouse.position.ReadValue());
        mouseWorld.z = 0f;

        // 캐릭터 위에서 클릭하면 잡기
        if (!dragging && mouse.leftButton.wasPressedThisFrame && col.OverlapPoint(mouseWorld))
            StartDrag(mouseWorld);

        if (dragging)
        {
            Drag(mouseWorld);
            if (mouse.leftButton.wasReleasedThisFrame) EndDrag();
        }
        else
        {
            Fall();
        }
    }

    // ---------- 잡기 ----------

    void StartDrag(Vector3 mouseWorld)
    {
        dragging = true;
        IsAnyDragging = true;
        grabOffset = transform.position - mouseWorld;
        velocity = Vector2.zero;
    }

    void Drag(Vector3 mouseWorld)
    {
        Vector3 target = mouseWorld + grabOffset;

        // 이번 프레임에 움직인 거리 ÷ 시간 = 속도 (놓을 때 던지는 힘으로 씀)
        if (Time.deltaTime > 0f)
            velocity = (target - transform.position) / Time.deltaTime;

        transform.position = KeepInsideScreen(target);
    }

    void EndDrag()
    {
        dragging = false;
        IsAnyDragging = false;
        velocity = Vector2.ClampMagnitude(velocity * throwPower, maxThrowSpeed);
    }

    // ---------- 떨어지기 ----------

    void Fall()
    {
        // 중력: 아래쪽 속도가 점점 빨라진다
        velocity.y = Mathf.Max(velocity.y - gravity * Time.deltaTime, -maxFallSpeed);

        Vector3 pos = transform.position + (Vector3)(velocity * Time.deltaTime);

        // 바닥에 닿으면 멈추거나 살짝 튕긴다
        float ground = GroundY();
        if (pos.y <= ground)
        {
            pos.y = ground;
            velocity.y = velocity.y < -2f ? -velocity.y * bounce : 0f;
            velocity.x = Mathf.MoveTowards(velocity.x, 0f, groundFriction * Time.deltaTime);
        }

        transform.position = KeepInsideScreen(pos);
    }

    /// <summary>캐릭터 발(콜라이더 아래쪽)이 화면 바닥에 닿을 때의 y 위치</summary>
    float GroundY()
    {
        float screenBottom = cam.transform.position.y - cam.orthographicSize;
        float feetOffset = transform.position.y - col.bounds.min.y;
        return screenBottom + feetOffset;
    }

    /// <summary>캐릭터가 화면 밖으로 나가지 않게 막는다. 벽에 부딪히면 반대로 튕긴다.</summary>
    Vector3 KeepInsideScreen(Vector3 pos)
    {
        float halfWidth = cam.orthographicSize * cam.aspect;
        float camX = cam.transform.position.x;
        float camTop = cam.transform.position.y + cam.orthographicSize;

        // 캐릭터 중심과 콜라이더 사이의 거리
        float left = transform.position.x - col.bounds.min.x;
        float right = col.bounds.max.x - transform.position.x;
        float top = col.bounds.max.y - transform.position.y;

        float minX = camX - halfWidth + left;
        float maxX = camX + halfWidth - right;

        if (pos.x < minX) { pos.x = minX; velocity.x = Mathf.Abs(velocity.x) * bounce; }
        if (pos.x > maxX) { pos.x = maxX; velocity.x = -Mathf.Abs(velocity.x) * bounce; }
        if (pos.y > camTop - top) { pos.y = camTop - top; if (velocity.y > 0f) velocity.y = 0f; }

        return pos;
    }
}
```

### MiniGenieWalker.cs

> 아직 안 붙임. 중력·드래그와 연동하도록 고쳐야 함. (예전에 Visual/armL/armR/legL/legR를 연결하는 구조로 작성됨)

```csharp
using UnityEngine;

/// <summary>
/// 미니지니가 띠 화면 안에서 쉬다가 걷다가를 반복한다.
/// 걸을 때는 팔다리를 흔들고 몸이 통통 튀고, 쉴 때는 숨 쉬듯 살짝 부풀었다 줄어든다.
/// </summary>
public class MiniGenieWalker : MonoBehaviour
{
    [Header("파츠 연결")]
    [Tooltip("모든 파츠의 부모 (좌우 뒤집기·통통 튀기용)")]
    [SerializeField] Transform visual;
    [SerializeField] Transform armL, armR, legL, legR;

    [Header("걷기")]
    [SerializeField] float walkSpeed = 0.8f;       // 초당 이동 거리 (유닛)
    [SerializeField] float edgeMargin = 1f;        // 화면 끝에서 이만큼 안쪽까지만 걸어감
    [SerializeField] Vector2 idleSeconds = new Vector2(2f, 6f); // 쉬는 시간 (최소, 최대)

    [Header("애니메이션")]
    [SerializeField] float swingSpeed = 10f;       // 팔다리 흔드는 속도
    [SerializeField] float legAngle = 20f;         // 다리 흔드는 각도
    [SerializeField] float armAngle = 25f;         // 팔 흔드는 각도
    [SerializeField] float bobHeight = 0.04f;      // 걸을 때 통통 튀는 높이
    [SerializeField] float breathAmount = 0.015f;  // 쉴 때 숨 쉬는 크기

    Camera cam;
    Vector3 visualBasePos;
    float targetX;
    float idleTimer;
    float phase;        // 걸음 박자
    float walkAmount;   // 0 = 쉬는 중, 1 = 걷는 중 (부드럽게 전환)
    float facing = 1f;  // 1 = 오른쪽, -1 = 왼쪽
    bool walking;

    void Start()
    {
        cam = Camera.main;
        visualBasePos = visual.localPosition;
        StartIdle();
    }

    void Update()
    {
        if (walking) Walk();
        else Idle();
        Animate();
    }

    // ---------- 행동 ----------

    void Idle()
    {
        idleTimer -= Time.deltaTime;
        if (idleTimer <= 0f) StartWalk();
    }

    void Walk()
    {
        Vector3 pos = transform.position;
        pos.x = Mathf.MoveTowards(pos.x, targetX, walkSpeed * Time.deltaTime);
        transform.position = pos;
        if (Mathf.Abs(pos.x - targetX) < 0.01f) StartIdle();
    }

    void StartIdle()
    {
        walking = false;
        idleTimer = Random.Range(idleSeconds.x, idleSeconds.y);
    }

    void StartWalk()
    {
        // 카메라에 보이는 가로 범위 안에서 목적지를 고른다
        float halfWidth = cam.orthographicSize * cam.aspect;
        float minX = cam.transform.position.x - halfWidth + edgeMargin;
        float maxX = cam.transform.position.x + halfWidth - edgeMargin;
        targetX = Random.Range(minX, maxX);

        facing = targetX < transform.position.x ? -1f : 1f; // 가는 방향을 바라보게
        walking = true;
    }

    // ---------- 움직임 표현 ----------

    void Animate()
    {
        // 걷기 ↔ 쉬기를 0.25초에 걸쳐 부드럽게 바꾼다
        walkAmount = Mathf.MoveTowards(walkAmount, walking ? 1f : 0f, Time.deltaTime * 4f);
        phase += Time.deltaTime * swingSpeed;

        float swing = Mathf.Sin(phase) * walkAmount;

        // 팔다리: 왼쪽·오른쪽이 반대로 흔들린다
        legL.localRotation = Quaternion.Euler(0f, 0f, swing * legAngle);
        legR.localRotation = Quaternion.Euler(0f, 0f, -swing * legAngle);
        armL.localRotation = Quaternion.Euler(0f, 0f, -swing * armAngle);
        armR.localRotation = Quaternion.Euler(0f, 0f, swing * armAngle);

        // 걸을 때 통통 튀기
        float bob = Mathf.Abs(Mathf.Sin(phase)) * bobHeight * walkAmount;
        visual.localPosition = visualBasePos + Vector3.up * bob;

        // 쉴 때 숨쉬기 + 바라보는 방향
        float breath = Mathf.Sin(Time.time * 2f) * breathAmount * (1f - walkAmount);
        visual.localScale = new Vector3(facing, 1f + breath, 1f);
    }
}
```

