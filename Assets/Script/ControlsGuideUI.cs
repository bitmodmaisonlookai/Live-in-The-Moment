using UnityEngine;
using UnityEngine.InputSystem;

public class ControlsGuideUI : MonoBehaviour
{
    [Header("UI Panel")]
    [SerializeField] private GameObject controlsGuidePanel;

    private void Update()
    {
        // กดปุ่ม F1 เพื่อสลับเปิด/ปิดหน้าต่าง Controls Guide
        if (Keyboard.current != null && Keyboard.current.f1Key.wasPressedThisFrame)
        {
            ToggleControlsGuide();
        }
    }

    // ใช้ผูกกับปุ่มเปิด/ปิด Controls Guide บนหน้าจอ
    public void ToggleControlsGuide()
    {
        if (controlsGuidePanel != null)
        {
            controlsGuidePanel.SetActive(!controlsGuidePanel.activeSelf);
        }
    }

    public void OpenControlsGuide()
    {
        if (controlsGuidePanel != null)
        {
            controlsGuidePanel.SetActive(true);
        }
    }

    public void CloseControlsGuide()
    {
        if (controlsGuidePanel != null)
        {
            controlsGuidePanel.SetActive(false);
        }
    }
}