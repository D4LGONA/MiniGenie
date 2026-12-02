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

    // 화면 크기가 달라도 캐릭터가 항상 같은 픽셀 크기로 보이게 카메라를 맞춘다.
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