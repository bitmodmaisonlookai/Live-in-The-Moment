using UnityEngine;
using UnityEngine.UI;

public class PlayerHeartUI : MonoBehaviour
{
    [Header("References")]
    [SerializeField] private PlayerHealth playerHealth;
    [SerializeField] private Image[] heartImages; // ลากรูปหัวใจ 3-4 ดวงมาใส่ตามลำดับ

    [Header("Optional Sprites (ถ้ามีรูปหัวใจเต็ม/ว่าง)")]
    [SerializeField] private Sprite fullHeartSprite;
    [SerializeField] private Sprite emptyHeartSprite;

    void Update()
    {
        if (playerHealth == null || heartImages == null) return;

        UpdateHearts();
    }

    private void UpdateHearts()
    {
        for (int i = 0; i < heartImages.Length; i++)
        {
            // แสดงเฉพาะจำนวนช่องไม่เกิน MaxHearts (3 หรือ 4 ดวง)
            bool withinMax = i < playerHealth.MaxHearts;
            heartImages[i].gameObject.SetActive(withinMax);

            if (!withinMax) continue;

            bool isFull = i < playerHealth.CurrentHearts;

            // ถ้าใส่รูปหัวใจเต็ม/ว่างไว้ จะสลับรูปให้ แต่ถ้าไม่ได้ใส่ จะซ่อน/แสดงรูปแทน
            if (fullHeartSprite != null && emptyHeartSprite != null)
            {
                heartImages[i].sprite = isFull ? fullHeartSprite : emptyHeartSprite;
                heartImages[i].enabled = true;
            }
            else
            {
                heartImages[i].enabled = isFull;
            }
        }
    }
}