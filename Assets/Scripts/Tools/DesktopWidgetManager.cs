using System;
using System.Collections;
using System.Runtime.InteropServices;
using UnityEngine;

public class DesktopWidgetManager : MonoBehaviour
{
    #region Win32 API

    [DllImport("user32.dll")]
    private static extern IntPtr GetActiveWindow();

    [DllImport("user32.dll")]
    private static extern int GetWindowLong(IntPtr hWnd, int nIndex);

    [DllImport("user32.dll")]
    private static extern int SetWindowLong(IntPtr hWnd, int nIndex, int dwNewLong);

    [DllImport("user32.dll")]
    private static extern bool SetWindowPos(IntPtr hWnd, IntPtr hWndInsertAfter, int X, int Y, int cx, int cy, uint uFlags);

    [DllImport("Dwmapi.dll")]
    private static extern uint DwmExtendFrameIntoClientArea(IntPtr hWnd, ref MARGINS pMarInset);

    private struct MARGINS
    {
        public int cxLeftWidth;
        public int cxRightWidth;
        public int cyTopHeight;
        public int cyBottomHeight;
    }

    private const int GWL_STYLE = -16;
    private const int GWL_EXSTYLE = -20;

    private const int WS_POPUP = unchecked((int)0x80000000);
    private const uint WS_VISIBLE = 0x10000000;

    private const int WS_EX_TOPMOST = 0x00000008;
    private const int WS_EX_LAYERED = 0x00080000;
    private const int WS_EX_TRANSPARENT = 0x00000020; // 마우스 클릭 투과 핵심 플래그

    private static readonly IntPtr HWND_TOPMOST = new IntPtr(-1);

    private const uint SWP_NOMOVE = 0x0002;
    private const uint SWP_NOSIZE = 0x0001;
    private const uint SWP_NOACTIVATE = 0x0010;
    private const uint SWP_FRAMECHANGED = 0x0020; // 창 스타일 변경 강제 반영

    #endregion

    private IntPtr _hWnd;

    private IEnumerator Start()
    {
        yield return null;
#if !UNITY_EDITOR && UNITY_STANDALONE_WIN
        yield return new WaitForEndOfFrame();
        yield return new WaitForEndOfFrame();

        _hWnd = GetActiveWindow();

        // 1. 창 테두리 제거 (POPUP)
        SetWindowLong(_hWnd, GWL_STYLE, WS_POPUP | (int)WS_VISIBLE);

        // 2. DWM 투명 프레임 확장
        MARGINS margins = new MARGINS { cxLeftWidth = -1, cxRightWidth = -1, cyTopHeight = -1, cyBottomHeight = -1 };
        DwmExtendFrameIntoClientArea(_hWnd, ref margins);

        // 3. 테스트를 위해 시작 시 무조건 '클릭 투과' 상태로 초기화
        SetClickThrough(true);
#else
        yield break;
#endif
    }

    /// <summary>
    /// 마우스 클릭 투과 여부 설정
    /// </summary>
    public void SetClickThrough(bool transparent)
    {
#if !UNITY_EDITOR && UNITY_STANDALONE_WIN
        if (_hWnd == IntPtr.Zero) return;

        int exStyle = GetWindowLong(_hWnd, GWL_EXSTYLE);

        if (transparent)
        {
            // LAYERED + TOPMOST + TRANSPARENT (클릭이 통과됨)
            SetWindowLong(_hWnd, GWL_EXSTYLE, exStyle | WS_EX_TOPMOST | WS_EX_LAYERED | WS_EX_TRANSPARENT);
        }
        else
        {
            // TRANSPARENT 제거 (클릭을 유니티가 받음)
            SetWindowLong(_hWnd, GWL_EXSTYLE, (exStyle | WS_EX_TOPMOST | WS_EX_LAYERED) & ~WS_EX_TRANSPARENT);
        }

        // SWP_FRAMECHANGED를 주어 OS에 창 레이어 스타일이 변했음을 즉시 알림
        SetWindowPos(_hWnd, HWND_TOPMOST, 0, 0, 0, 0, SWP_NOMOVE | SWP_NOSIZE | SWP_NOACTIVATE | SWP_FRAMECHANGED);
#endif
    }
}