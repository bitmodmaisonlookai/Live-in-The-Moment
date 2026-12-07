using UnityEngine;
using UnityEngine.InputSystem;

public class PlayerAttack : MonoBehaviour
{
    [Header("Attack Settings")]
    [SerializeField] private Transform attackPoint; // จุดศูนย์กลางระยะฟันหน้าตัวละคร
    [SerializeField] private float attackRange = 0.8f; // รัศมีวงกลม Hitbox
    [SerializeField] private LayerMask enemyLayers; // เลือก Layer ของมอนสเตอร์
    [SerializeField] private int attackDamage = 1; // ดาเมจ 1 ฮิตต่อครั้ง
    [SerializeField] private float attackCooldown = 0.3f;

    private float nextAttackTime = 0f;

    void Update()
    {
        if (Time.time < nextAttackTime) return;

        var keyboard = Keyboard.current;
        var mouse = Mouse.current;

        // รองรับทั้งกด J หรือคลิกซ้าย (ปรับให้ตรงกับปุ่มฟันเดิมของคุณได้)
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

        // ตรวจจับ Collider ทั้งหมดในระยะฟันที่อยู่ใน Layer ของศัตรู
        Collider2D[] hitEnemies = Physics2D.OverlapCircleAll(attackPoint.position, attackRange, enemyLayers);
        Debug.Log("กดฟันแล้ว! เจอศัตรูในระยะ: " + hitEnemies.Length + " ตัว");

        foreach (Collider2D enemy in hitEnemies)
        {
            IDamageable damageable = enemy.GetComponent<IDamageable>();
            if (damageable != null)
            {
                damageable.TakeDamage(attackDamage);
            }
        }
    }

    // วาดวงกลมสีแดงในหน้าต่าง Scene เพื่อช่วยกะระยะ Hitbox
    private void OnDrawGizmosSelected()
    {
        if (attackPoint == null) return;
        Gizmos.color = Color.red;
        Gizmos.DrawWireSphere(attackPoint.position, attackRange);
    }
}