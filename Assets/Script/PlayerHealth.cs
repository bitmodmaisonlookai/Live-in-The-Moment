using UnityEngine;

public class PlayerHealth : MonoBehaviour, IDamageable
{
    [Header("Health Settings")]
    [SerializeField] private int maxHearts = 3; // »ÃÑºà»ç¹ 3 ËÃ×Í 4 ã¹ Inspector ä´é
    [SerializeField] private float invincibleDuration = 1f; // ªèÇ§ÍÁµĞªÑèÇ¤ÃÒÇËÅÑ§â´¹µÕ ¡Ñ¹àÅ×Í´Å´ÃÑÇ

    public int CurrentHearts { get; private set; }
    public int MaxHearts => maxHearts;

    private float invincibleTimer = 0f;

    void Start()
    {
        CurrentHearts = maxHearts;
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
        // ¶éÒÂÑ§ÍÂÙèã¹ªèÇ§ÍÁµĞËÃ×ÍµÒÂáÅéÇ äÁèÃÑº´ÒàÁ¨«éÓ
        if (invincibleTimer > 0f || CurrentHearts <= 0) return;

        CurrentHearts = Mathf.Max(0, CurrentHearts - amount);
        invincibleTimer = invincibleDuration;

        Debug.Log($"Player â´¹â¨ÁµÕ! àËÅ×ÍËÑÇã¨: {CurrentHearts}/{maxHearts}");

        if (CurrentHearts <= 0)
        {
            Die();
        }
    }

    private void Die()
    {
        Debug.Log("Player µÒÂáÅéÇ! (àµÃÕÂÁàª×èÍÁ¡ÑºË¹éÒ Game Over ã¹ Phase 5)");
        // ËÁÒÂàËµØ: ÊÒÁÒÃ¶àª×èÍÁÃĞºº Game Over ËÃ×ÍÇÒÃì»¡ÅÑº¨Ø´à«¿à¾ÔèÁ·ÕËÅÑ§ä´é
    }

    public void SetHearts(int amount)
    {
        CurrentHearts = Mathf.Clamp(amount, 0, maxHearts);
        Debug.Log($"¤×¹¤èÒËÑÇã¨¡ÅÑºà»ç¹: {CurrentHearts}/{maxHearts}");
    }
}