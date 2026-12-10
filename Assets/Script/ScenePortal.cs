using System.Collections;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.InputSystem;

public class ScenePortal : MonoBehaviour
{
    [Header("Scene Settings")]
    [Tooltip("ใส่ชื่อ Scene ด่านถัดไป (ถ้าเว้นว่างไว้ ระบบจะโหลดด่านถัดไปตามลำดับใน Build Profiles อัตโนมัติ)")]
    [SerializeField] private string nextSceneName;
    [SerializeField] private float transitionDelay = 0.6f;

    private bool isPlayerInPortal = false;
    private bool isTransitioning = false;

    private void Update()
    {
        if (!isPlayerInPortal || isTransitioning) return;

        var keyboard = Keyboard.current;
        if (keyboard == null) return;

        // กด Enter (หลัก หรือ Numpad) เพื่อไปด่านถัดไป
        if (keyboard.enterKey.wasPressedThisFrame || keyboard.numpadEnterKey.wasPressedThisFrame)
        {
            isTransitioning = true;
            AudioManager.Instance?.PlayWarp();
            StartCoroutine(LoadNextSceneWithDelay());
        }
    }

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (other.CompareTag("Player"))
        {
            isPlayerInPortal = true;
            Debug.Log("อยู่ในระยะประตูแล้ว กด Enter เพื่อไปด่านถัดไป");
        }
    }

    private void OnTriggerExit2D(Collider2D other)
    {
        if (other.CompareTag("Player"))
        {
            isPlayerInPortal = false;
        }
    }

    private IEnumerator LoadNextSceneWithDelay()
    {
        yield return new WaitForSeconds(transitionDelay);

        if (!string.IsNullOrEmpty(nextSceneName))
        {
            SceneManager.LoadScene(nextSceneName);
        }
        else
        {
            // โหลด Scene ถัดไปตามลำดับ Index
            int nextSceneIndex = SceneManager.GetActiveScene().buildIndex + 1;
            if (nextSceneIndex < SceneManager.sceneCountInBuildSettings)
            {
                SceneManager.LoadScene(nextSceneIndex);
            }
            else
            {
                Debug.LogWarning("ไม่มีด่านถัดไปใน Scene List แล้ว!");
            }
        }
    }
}