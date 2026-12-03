using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.Rendering;   // ← 추가 (Sorting Group이 여기 들어 있음)

/// 캐릭터에 중력을 주고, 마우스로 잡아서 옮기거나 던질 수 있게 한다.
/// - 바닥 = 화면 맨 아래 (작업 표시줄 바로 위)
/// - 잡고 끌면 따라오고, 놓으면 떨어진다
/// - 휙 던지면 그 속도로 날아가고, 바닥·벽에 닿으면 살짝 튕긴다
/// Character 오브젝트에 붙인다. (Box Collider 2D 필요)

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

    SortingGroup sortingGroup;
    static int topOrder;   // 지금까지 나눠 준 번호표 중 가장 큰 번호

    void Awake()
    {
        cam = Camera.main;
        col = GetComponent<Collider2D>();
        sortingGroup = GetComponent<SortingGroup>();   // ← 추가
        BringToFront();                                // ← 추가: 태어날 때 번호표 받기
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

        // 캐릭터 위에서 클릭하면 잡기 / 맨 위에 있는 캐릭터 잡기
        if (!dragging && mouse.leftButton.wasPressedThisFrame && IsFrontmostAt(mouseWorld))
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

    // ---------- 앞뒤 순서 ----------

    // 새 번호표를 받아서 맨 앞으로 나온다
    void BringToFront()
    {
        if (sortingGroup != null) sortingGroup.sortingOrder = ++topOrder;
    }

    // 내 번호표 (Sorting Group이 없으면 0)
    int Order
    {
        get { return sortingGroup != null ? sortingGroup.sortingOrder : 0; }
    }

    // 이 지점에서 내가 제일 앞에 있는지
    bool IsFrontmostAt(Vector2 point)
    {
        if (!col.OverlapPoint(point)) return false;   // 커서가 내 위에 없으면 탈락

        // 커서 아래 있는 다른 캐릭터들과 번호표 비교
        foreach (Collider2D other in Physics2D.OverlapPointAll(point))
        {
            if (other == col) continue;   // 나 자신은 건너뛰기
            CharacterDrag drag = other.GetComponent<CharacterDrag>();
            if (drag != null && drag.Order > Order) return false;   // 나보다 앞에 있는 애가 있으면 탈락
        }
        return true;
    }

    // ---------- 잡기 ----------

    void StartDrag(Vector3 mouseWorld)
    {
        dragging = true;
        IsAnyDragging = true;
        grabOffset = transform.position - mouseWorld;
        velocity = Vector2.zero;
        BringToFront();   // 추가: 잡히면 맨 앞으로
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