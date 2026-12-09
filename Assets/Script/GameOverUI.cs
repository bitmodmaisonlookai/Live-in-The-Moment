using UnityEngine;
using UnityEngine.SceneManagement;

public class GameOverUI : MonoBehaviour
{
    [Header("UI Panel")]
    [SerializeField] private GameObject gameOverPanel;

    [Header("Scene Settings")]
    [SerializeField] private string titleSceneName = "Title Scene";

    private void Start()
    {
        // รีเซ็ตเวลาให้เดินปกติเสมอเมื่อเริ่มด่าน
        Time.timeScale = 1f;

        // ซ่อนหน้าต่าง Game Over อัตโนมัติตอนเริ่มด่าน
        if (gameOverPanel != null)
        {
            gameOverPanel.SetActive(false);
        }
    }

    // เรียกใช้ฟังก์ชันนี้เมื่อหัวใจ Player เหลือ 0
    public void ShowGameOver()
    {
        if (gameOverPanel != null)
        {
            gameOverPanel.SetActive(true);
            Time.timeScale = 0f; // หยุดเวลาในฉากชั่วคราว
        }
    }

    // สำหรับปุ่ม RETRY (เริ่มด่านปัจจุบันใหม่)
    public void RestartStage()
    {
        Time.timeScale = 1f;
        SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);
    }

    // สำหรับปุ่ม EXIT TO TITLE (กลับไปหน้า Title Scene)
    public void BackToTitle()
    {
        Time.timeScale = 1f;
        SceneManager.LoadScene(titleSceneName);
    }
}