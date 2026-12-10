using UnityEngine;

public class BasicEnemy : Monsters, IDamageable
{
    [Header("Enemy Stats (3 Hits to Die)")]
    [SerializeField] private int maxHits = 3;
    [SerializeField] private int contactDamage = 1;

    [Header("Patrol & Cliff Check")]
    [SerializeField] private float patrolSpeed = 2f;
    [SerializeField] private float patrolDistance = 3f;
    [SerializeField] private bool stopAtCliffEdge = true;
    [SerializeField] private float edgeCheckOffset = 0.6f;
    [SerializeField] private float edgeCheckDistance = 1.2f;

    [Header("Stun & Hit Feedback")]
    [SerializeField] private float stunDuration = 0.55f; // ระยะเวลามอนสเตอร์ติดสตั้นหยุดเดิน
    [SerializeField] private float knockbackDistance = 0.35f; // ระยะกระเด็นถอยหลังเมื่อโดนฟัน
    [SerializeField] private Color hitFlashColor = new Color(1f, 0.35f, 0.35f, 1f);

    private int currentHits;
    private Vector3 startPosition;
    private int moveDirection = 1;

    private float stunTimer = 0f;
    private float flashTimer = 0f;
    private SpriteRenderer spriteRenderer;
    private Color originalColor = Color.white;
    private Collider2D enemyCollider;

    void Start()
    {
        currentHits = maxHits;
        startPosition = transform.position;
        enemyCollider = GetComponent<Collider2D>();

        spriteRenderer = GetComponent<SpriteRenderer>();
        if (spriteRenderer != null)
        {
            originalColor = spriteRenderer.color;
        }
    }

    void Update()
    {
        // คืนสีตัวมอนสเตอร์หลังกระพริบตอนโดนตี
        if (flashTimer > 0f)
        {
            flashTimer -= Time.deltaTime;
            if (flashTimer <= 0f && spriteRenderer != null)
            {
                spriteRenderer.color = originalColor;
            }
        }

        // ถ้าติดสตั้นอยู่ให้หยุดนิ่งชั่วคราว ไม่เดินเข้ามาชน Player
        if (stunTimer > 0f)
        {
            stunTimer -= Time.deltaTime;
            return;
        }

        Move();
    }

    protected override void Move()
    {
        Patrol();
    }

    private void Patrol()
    {
        // เช็กขอบหน้าผาด้านหน้า หากไม่มีพื้นรองรับให้หันกลับทันที (กันเดินตกหลุม)
        if (stopAtCliffEdge && !HasGroundAhead())
        {
            moveDirection *= -1;
            FlipSprite(moveDirection > 0);
        }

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

    private bool HasGroundAhead()
    {
        Vector2 origin = (Vector2)transform.position + Vector2.right * moveDirection * edgeCheckOffset;
        RaycastHit2D[] hits = Physics2D.RaycastAll(origin, Vector2.down, edgeCheckDistance);

        foreach (RaycastHit2D hit in hits)
        {
            if (hit.collider == null || hit.collider == enemyCollider || hit.collider.isTrigger)
                continue;
            if (hit.collider.CompareTag("Player"))
                continue;

            return true;
        }

        return false;
    }

    private void FlipSprite(bool facingRight)
    {
        Vector3 scale = transform.localScale;
        scale.x = facingRight ? Mathf.Abs(scale.x) : -Mathf.Abs(scale.x);
        transform.localScale = scale;
    }

    // รับดาเมจเมื่อโดน Player ฟัน -> ติดสตั้น + กระเด็นถอยหลัง
    public void TakeDamage(int amount)
    {
        currentHits -= amount;
        AudioManager.Instance?.PlayMonsterHurt();

        // ติดสตั้นและกระพริบสีแดง
        stunTimer = stunDuration;
        flashTimer = 0.15f;
        if (spriteRenderer != null)
        {
            spriteRenderer.color = hitFlashColor;
        }

        // ดันมอนสเตอร์ถอยหลังออกจากตัว Player เล็กน้อย
        GameObject player = GameObject.FindGameObjectWithTag("Player");
        if (player != null)
        {
            float pushDir = (transform.position.x >= player.transform.position.x) ? 1f : -1f;
            transform.position += new Vector3(pushDir * knockbackDistance, 0f, 0f);
        }

        if (currentHits <= 0)
        {
            Die();
        }
    }

    private void Die()
    {
        gameObject.SetActive(false);
    }

    // ทำดาเมจใส่ Player เมื่อเดินชนกัน (ยกเว้นตอนมอนสเตอร์ติดสตั้นอยู่)
    private void OnCollisionStay2D(Collision2D collision)
    {
        if (stunTimer > 0f) return;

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
        stunTimer = 0f;
        if (spriteRenderer != null)
        {
            spriteRenderer.color = originalColor;
        }
    }
}