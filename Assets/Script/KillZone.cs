using UnityEngine;
using UnityEngine.SceneManagement;

public class KillZone : MonoBehaviour
{
    private void OnTriggerEnter2D(Collider2D collision)
    {
        // ตรวจสอบว่าวัตถุที่ตกลงมาคือ Player หรือไม่
        if (collision.CompareTag("Player"))
        {
            // รีโหลดฉากปัจจุบันใหม่เมื่อตกหลุม
            SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);
        }
    }
}