미니지니 더미 파츠 v2 (임시 그림)
====================================

형태: 넓적한 큰 머리 + 작은 몸통 + 아래로 뻗은 지느러미 팔 + 짧은 다리
나중에 직접 그린 그림을 같은 파일 이름 그대로 덮어쓰면 코드 수정 없이 바뀌어요.

구성 (21장)
- 몸 (몸통 색 하나로 함께 칠함)
  Head/head, Body/body, Arms/arm_L, Arms/arm_R, Legs/leg_L, Legs/leg_R
- 유전 부위 (부위마다 모양 3종, 색은 따로)
  Ears  : ear_rabbit / ear_cat / ear_dog
  Eyes  : eyes_round / eyes_sleepy / eyes_sparkle
  Mouth : mouth_w / mouth_fang / mouth_tongue
  Deco  : deco_blush / deco_freckles / deco_star
  Tail  : tail_pompom / tail_cat / tail_fox

모든 그림은 512x512 같은 캔버스예요. 같은 위치에 겹치기만 하면 맞물려요.
흰색 부분은 코드에서 색을 입히는 곳이고, 진한 외곽선은 색을 곱해도 그대로 남아요.

유니티 설정
1. 이 폴더를 Assets/_MiniGenie/Sprites/ 아래로 끌어다 넣기
2. 그림 전체 선택 → Inspector
   - Texture Type: Sprite (2D and UI)
   - Pixels Per Unit: 256  (그림 1장 = 2칸 크기)
   - Pivot: Center
   - Apply
3. 빈 GameObject "MiniGenie" 아래에 자식을 만들고 각각 SpriteRenderer를 붙이기
   팔다리가 아닌 것들은 위치를 전부 (0, 0, 0)으로

겹치는 순서 (SpriteRenderer의 Order in Layer, 뒤 → 앞)
  Tail 0 → Legs 1 → Body 2 → Arms 3 → Ears 4 → Head 5 → Deco 6 → Eyes 7 → Mouth 8

팔다리 관절 (걷기·손 흔들기 애니메이션용)
팔다리 4장은 관절을 중심으로 돌아야 해서 피벗을 따로 잡아요.
  1) 그림 선택 → Sprite Editor → Pivot: Custom → 아래 값 입력
  2) 그 자식 오브젝트의 Position을 아래 값으로

  파츠        Custom Pivot (X, Y)    Position (X, Y)
  arm_L       0.4062, 0.3047         -0.1875, -0.3906
  arm_R       0.5938, 0.3047          0.1875, -0.3906
  leg_L       0.4473, 0.125          -0.1055, -0.75
  leg_R       0.5527, 0.125           0.1055, -0.75

  이렇게 하면 위치는 그대로 맞고, Rotation Z만 바꿔도 어깨·엉덩이를 중심으로 돌아요.
  같은 값이 joints.json에도 들어 있어요.

색 입히기
  spriteRenderer.color = new Color32(246, 170, 110, 255);

미리보기
  _preview_samples.png   : 색을 입혀 조합한 예시 3마리
  _preview_all_parts.png : 부위별 3종 한눈에 보기
