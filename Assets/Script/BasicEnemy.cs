using UnityEngine;
using UnityEngine.TextCore.Text;
using static UnityEngine.RuleTile.TilingRuleOutput;

public class BasicEnemy : Monsters , IDamageable
{
    [Header("Enemy Stats (3 Hits to Die)")]
    [SerializeField] private int maxHits = 3;
    [SerializeField] private int contactDamage = 1;

    [Header("Patrol Settings")]
    [SerializeField] private float patrolSpeed = 2f;
    [SerializeField] private float patrolDistance = 3f;

    private int currentHits;
    private Vector3 startPosition;
    private int moveDirection = 1;

    void Start()
    {
        currentHits = maxHits;
        startPosition = transform.position;
    }

    void Update()
    {
        Move();
    }

    protected override void Move()
    {
        Patrol();
    }
    private void Patrol()
    {
        // เดินลาดตระเวนไป-กลับซ้ายขวาตามระยะที่กำหนด
        transform.Translate(Vector2.right * moveDirection * patrolSpeed * Time.deltaTime);

        if (transform.position.x >= startPosition.x + patrolDistance)
        {
            moveDirection = -1;
            FlipSprite(false);
        }
        else if (transform.position.x <= startPosition.x - patrolDistance)
        {
            moveDirection = 1;
            FlipSprite(true);
        }
    }

    private void FlipSprite(bool facingRight)
    {
        Vector3 scale = transform.localScale;
        scale.x = facingRight ? Mathf.Abs(scale.x) : -Mathf.Abs(scale.x);
        transform.localScale = scale;
    }

    // รับดาเมจเมื่อโดน Player ฟัน (ไม่มี HP Bar บนหัว)
    public void TakeDamage(int amount)
    {
        currentHits -= amount;
        Debug.Log($"{gameObject.name} โดนฟัน! เหลืออีก {currentHits} ฮิตจะตาย");

        if (currentHits <= 0)
        {
            Die();
        }
    }

    private void Die()
    {
        Debug.Log($"{gameObject.name} ตายแล้ว!");
        gameObject.SetActive(false);
    }

    // ทำดาเมจใส่ Player เมื่อเดินชนกัน
    private void OnCollisionStay2D(Collision2D collision)
    {
        PlayerHealth playerHealth = collision.gameObject.GetComponent<PlayerHealth>();
        if (playerHealth != null)
        {
            playerHealth.TakeDamage(contactDamage);
        }
    }

    public struct EnemyState
    {
        public Vector3 position;
        public Vector3 scale;
        public int currentHits;
        public int moveDirection;
        public bool isActive;
    }

    public EnemyState GetState()
    {
        return new EnemyState
        {
            position = transform.position,
            scale = transform.localScale,
            currentHits = currentHits,
            moveDirection = moveDirection,
            isActive = gameObject.activeSelf
        };
    }

    public void RestoreState(EnemyState state)
    {
        gameObject.SetActive(state.isActive);
        transform.position = state.position;
        transform.localScale = state.scale;
        currentHits = state.currentHits;
        moveDirection = state.moveDirection;
    }
}