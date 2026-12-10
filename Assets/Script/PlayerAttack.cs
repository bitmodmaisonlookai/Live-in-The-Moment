using UnityEngine;
using UnityEngine.InputSystem;

public class PlayerAttack : MonoBehaviour
{
    [Header("Attack Settings")]
    [SerializeField] private Transform attackPoint; // จุดศูนย์กลางระยะฟันหน้าตัวละคร
    [SerializeField] private float attackRange = 0.9f; // ขยายรัศมีฟันเล็กน้อยให้โดนง่ายขึ้น
    [SerializeField] private LayerMask enemyLayers; // เลือก Layer ของมอนสเตอร์
    [SerializeField] private int attackDamage = 1; // ดาเมจ 1 ฮิตต่อครั้ง
    [SerializeField] private float attackCooldown = 0.18f; // ฟันได้ถี่และไวขึ้น

    private float nextAttackTime = 0f;

    void Update()
    {
        if (Time.time < nextAttackTime) return;

        var keyboard = Keyboard.current;
        var mouse = Mouse.current;

        bool attackPressed = (keyboard != null && keyboard.jKey.wasPressedThisFrame) ||
                             (mouse != null && mouse.leftButton.wasPressedThisFrame);

        if (attackPressed)
        {
            PerformAttack();
            nextAttackTime = Time.time + attackCooldown;
        }
    }

    private void PerformAttack()
    {
        if (attackPoint == null) return;

        AudioManager.Instance?.PlaySword();

        Collider2D[] hitEnemies = Physics2D.OverlapCircleAll(attackPoint.position, attackRange, enemyLayers);

        foreach (Collider2D enemy in hitEnemies)
        {
            IDamageable damageable = enemy.GetComponent<IDamageable>();
            if (damageable != null)
            {
                damageable.TakeDamage(attackDamage);
            }
        }
    }

    private void OnDrawGizmosSelected()
    {
        if (attackPoint == null) return;
        Gizmos.color = Color.red;
        Gizmos.DrawWireSphere(attackPoint.position, attackRange);
    }
}