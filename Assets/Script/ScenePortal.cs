using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.InputSystem;

public class ScenePortal : MonoBehaviour
{
    [Header("Scene Settings")]
    [Tooltip("ใส่ชื่อ Scene ด่านถัดไป (ถ้าเว้นว่างไว้ ระบบจะโหลดด่านถัดไปตามลำดับใน Build Profiles อัตโนมัติ)")]
    [SerializeField] private string nextSceneName;

    private bool isPlayerInPortal = false;

    private void Update()
    {
        if (!isPlayerInPortal) return;

        var keyboard = Keyboard.current;
        if (keyboard == null) return;

        // กด Enter (หลัก หรือ Numpad) เพื่อไปด่านถัดไป
        if (keyboard.enterKey.wasPressedThisFrame || keyboard.numpadEnterKey.wasPressedThisFrame)
        {
            LoadNextScene();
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

    private void LoadNextScene()
    {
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