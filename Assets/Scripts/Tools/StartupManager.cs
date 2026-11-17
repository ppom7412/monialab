using System;
using Microsoft.Win32;
using UnityEngine;
using NaughtyAttributes;

public class StartupManager : MonoBehaviour
{
    // 스팀 출시 시 스팀웍스에 등록된 본인 게임의 App ID 입력
    private const string STEAM_APP_ID = "YOUR_STEAM_APP_ID";

    // 레지스트리에 등록될 프로그램 식별 이름 (알파/스팀 공용)
    private const string REG_NAME = "MyGameTitle";

    private const string REG_PATH = @"SOFTWARE\Microsoft\Windows\CurrentVersion\Run";

    private void Start()
    {
        // 게임 시작 시 자동으로 시작 프로그램 등록 여부 확인
        if (!IsStartupEnabled())
        {
            Debug.Log("시작 프로그램에 등록되어 있지 않습니다. 자동 등록을 시도합니다.");
            SetStartup(true);
        }
    }

    // 인스펙터 창에서 이 버튼을 누르면 바로 레지스트리에 등록됩니다.
    [Button("시작 프로그램 등록 (ON)")]
    public void EnableStartup()
    {
        SetStartup(true);
    }

    [Button("시작 프로그램 해제 (OFF)")]
    public void DisableStartup()
    {
        SetStartup(false);
    }

    /// <summary>
    /// 시작 프로그램 등록 여부 설정
    /// </summary>
    public void SetStartup(bool enable)
    {
#if UNITY_STANDALONE_WIN
        try
        {
            using (RegistryKey key = Registry.CurrentUser.OpenSubKey(REG_PATH, true))
            {
                if (key == null) return;

                if (enable)
                {
                    // [스팀 미사용 / 알파 빌드용] 현재 실행 중인 .exe 파일의 절대 경로 직접 등록
                    string exePath = System.Diagnostics.Process.GetCurrentProcess().MainModule.FileName;
                    key.SetValue(REG_NAME, $"\"{exePath}\"");

                    // =========================================================================
                    // [추후 스팀 출시 및 연동 시 교체 방법]
                    // 위 exePath 연동 구문을 주석 처리하고 아래 스팀 URI 구문의 주석을 해제하세요.
                    // 스팀 기반으로 연동 시 스팀 클라이언트가 자동으로 실행되면서 도전과제/오버레이가 작동합니다.
                    // 
                    // string steamLaunchUri = $"steam://rungameid/{STEAM_APP_ID}";
                    // key.SetValue(REG_NAME, $"\"{steamLaunchUri}\"");
                    // =========================================================================

                    Debug.Log("시작 프로그램으로 등록되었습니다. (알파 빌드 / EXE 경로 직접 등록)");
                }
                else
                {
                    // 레지스트리 키 삭제
                    if (key.GetValue(REG_NAME) != null)
                    {
                        key.DeleteValue(REG_NAME);
                        Debug.Log("시작 프로그램에서 해제되었습니다.");
                    }
                }
            }
        }
        catch (Exception e)
        {
            Debug.LogError($"레지스트리 수정 실패: {e.Message}");
        }
#else
        Debug.LogWarning("시작 프로그램 기능은 Windows 빌드에서만 지원됩니다.");
#endif
    }

    /// <summary>
    /// 현재 시작 프로그램에 등록되어 있는지 확인
    /// </summary>
    public bool IsStartupEnabled()
    {
#if UNITY_STANDALONE_WIN
        try
        {
            using (RegistryKey key = Registry.CurrentUser.OpenSubKey(REG_PATH, false))
            {
                return key?.GetValue(REG_NAME) != null;
            }
        }
        catch (Exception e)
        {
            Debug.LogError($"레지스트리 조회 실패: {e.Message}");
            return false;
        }
#else
        return false;
#endif
    }
}