using System.Collections;
using UnityEngine;
using UnityEngine.SceneManagement;

public class KillZone : MonoBehaviour
{
    [SerializeField] private float reloadDelay = 0.4f;
    private bool isTriggered = false;

    private void OnTriggerEnter2D(Collider2D collision)
    {
        // ตรวจสอบว่าวัตถุที่ตกลงมาคือ Player หรือไม่
        if (!isTriggered && collision.CompareTag("Player"))
        {
            isTriggered = true;
            AudioManager.Instance?.PlayCharacterHurt();
            StartCoroutine(ReloadSceneWithDelay());
        }
    }

    private IEnumerator ReloadSceneWithDelay()
    {
        yield return new WaitForSeconds(reloadDelay);
        // รีโหลดฉากปัจจุบันใหม่เมื่อตกหลุม
        SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);
    }
}