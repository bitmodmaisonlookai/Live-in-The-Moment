using UnityEngine;
using UnityEngine.SceneManagement;

public class MainMenu : MonoBehaviour
{
    [Header("Scene Settings")]
    [SerializeField] private string firstStageName = "Stage1";

    [Header("UI Panels")]
    [SerializeField] private GameObject settingsPanel;
    [SerializeField] private GameObject creditsPanel; // เพิ่มช่องสำหรับหน้าต่างเครดิต

    // 1. ปุ่ม Start: เข้าสู่ด่าน Stage1
    public void StartGame()
    {
        SceneManager.LoadScene(firstStageName);
    }

    // 2. ปุ่ม Settings: เปิดหน้าต่างตั้งค่า
    public void OpenSettings()
    {
        if (settingsPanel != null)
        {
            settingsPanel.SetActive(true);
        }
    }

    // (สำหรับปุ่มปิดในหน้าต่าง Settings)
    public void CloseSettings()
    {
        if (settingsPanel != null)
        {
            settingsPanel.SetActive(false);
        }
    }

    // 3. ปุ่ม Credits: เปิดหน้าต่างเครดิต
    public void OpenCredits()
    {
        if (creditsPanel != null)
        {
            creditsPanel.SetActive(true);
        }
    }

    // (สำหรับปุ่มปิดในหน้าต่าง Credits)
    public void CloseCredits()
    {
        if (creditsPanel != null)
        {
            creditsPanel.SetActive(false);
        }
    }

    // 4. ปุ่ม Quit: ออกจากเกม
    public void QuitGame()
    {
        Debug.Log("กดออกจากเกมแล้ว!");
        Application.Quit();

        // ช่วยให้กดปุ่ม Quit แล้วหยุด Play Mode ได้ทันทีตอนทดสอบใน Unity Editor
#if UNITY_EDITOR
        UnityEditor.EditorApplication.isPlaying = false;
#endif
    }
}