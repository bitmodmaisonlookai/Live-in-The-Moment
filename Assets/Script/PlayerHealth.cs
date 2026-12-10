using UnityEngine;

public class PlayerHealth : MonoBehaviour, IDamageable
{
    [Header("Health Settings")]
    [SerializeField] private int maxHearts = 3; // ปรับเป็น 3 หรือ 4 ใน Inspector ได้
    [SerializeField] private float invincibleDuration = 1f; // ช่วงอมตะชั่วคราวหลังโดนตี กันเลือดลดรัว

    [Header("UI Reference")]
    [SerializeField] private GameOverUI gameOverUI;

    public int CurrentHearts { get; private set; }
    public int MaxHearts => maxHearts;

    private float invincibleTimer = 0f;

    void Start()
    {
        CurrentHearts = maxHearts;

        // ค้นหา GameOverUI ในฉากให้อัตโนมัติ หากยังไม่ได้ลากใส่ใน Inspector
        if (gameOverUI == null)
        {
            gameOverUI = FindFirstObjectByType<GameOverUI>(FindObjectsInactive.Include);
        }
    }

    void Update()
    {
        if (invincibleTimer > 0f)
        {
            invincibleTimer -= Time.deltaTime;
        }
    }

    public void TakeDamage(int amount)
    {
        // ถ้ายังอยู่ในช่วงอมตะหรือตายแล้ว ไม่รับดาเมจซ้ำ
        if (invincibleTimer > 0f || CurrentHearts <= 0) return;

        CurrentHearts = Mathf.Max(0, CurrentHearts - amount);
        invincibleTimer = invincibleDuration;

        AudioManager.Instance?.PlayCharacterHurt();

        Debug.Log($"Player โดนโจมตี! เหลือหัวใจ: {CurrentHearts}/{maxHearts}");

        if (CurrentHearts <= 0)
        {
            Die();
        }
    }

    private void Die()
    {
        Debug.Log("Player ตายแล้ว!");

        if (gameOverUI != null)
        {
            gameOverUI.ShowGameOver();
        }
        else
        {
            Debug.LogWarning("ไม่พบ GameOverUI ในฉากนี้ กรุณาตรวจสอบว่ามีหน้าต่าง Game Over อยู่ใน Canvas");
        }
    }

    public void SetHearts(int amount)
    {
        CurrentHearts = Mathf.Clamp(amount, 0, maxHearts);
        Debug.Log($"คืนค่าหัวใจกลับเป็น: {CurrentHearts}/{maxHearts}");
    }
}