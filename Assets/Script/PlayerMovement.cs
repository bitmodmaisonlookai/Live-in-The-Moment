using UnityEngine;
using UnityEngine.InputSystem;

public class PlayerMovement : MonoBehaviour
{
    [Header("Movement Settings")]
    public float moveSpeed = 5f;
    public float jumpForce = 10f;

    [Header("Attack Settings")]
    public float attackDuration = 0.4f; // ปรับเวลาให้ตรงกับความยาวของ 1 ท่าฟันใน Inspector

    [Header("Ground Check")]
    public Transform groundCheck;
    public float groundCheckRadius = 0.2f;
    public LayerMask groundLayer;

    private Rigidbody2D rb;
    private Animator anim;
    private bool isGrounded;
    private float moveInput;
    private bool facingRight = true;
    private float attackTimer = 0f;
    private int comboStep = 0; // 0 = ไม่ได้ฟัน, 1 = Attack 1, 2 = Attack 2

    void Start()
    {
        rb = GetComponent<Rigidbody2D>();
        anim = GetComponent<Animator>();
    }

    void Update()
    {
        var keyboard = Keyboard.current;
        var mouse = Mouse.current;

        // ลดเวลานับถอยหลังตอนฟัน และรีเซ็ตคอมโบเมื่อฟันจบ
        if (attackTimer > 0f)
        {
            attackTimer -= Time.deltaTime;
            if (attackTimer <= 0f)
            {
                comboStep = 0;
            }
        }

        // 1. รับค่าการเดินซ้าย-ขวา (เดินได้เฉพาะตอนไม่ได้ฟันอยู่)
        moveInput = 0f;
        if (attackTimer <= 0f && keyboard != null)
        {
            if (keyboard.aKey.isPressed || keyboard.leftArrowKey.isPressed)
                moveInput -= 1f;
            if (keyboard.dKey.isPressed || keyboard.rightArrowKey.isPressed)
                moveInput += 1f;
        }

        // 2. เช็กว่าเท้าแตะพื้นหรือไม่
        isGrounded = Physics2D.OverlapCircle(groundCheck.position, groundCheckRadius, groundLayer);

        // 3. กดกระโดด (Spacebar)
        if (keyboard != null && keyboard.spaceKey.wasPressedThisFrame && isGrounded)
        {
            rb.linearVelocity = new Vector2(rb.linearVelocity.x, jumpForce);
        }

        // 4. กดโจมตีคอมโบ 2 จังหวะ (คลิกซ้าย หรือ ปุ่ม J)
        bool attackPressed = (mouse != null && mouse.leftButton.wasPressedThisFrame) ||
                             (keyboard != null && keyboard.jKey.wasPressedThisFrame);
        if (attackPressed)
        {
            if (comboStep == 0)
            {
                // ฟันครั้งที่ 1
                comboStep = 1;
                attackTimer = attackDuration;
                moveInput = 0f;
                anim.SetTrigger("Attack");
            }
            else if (comboStep == 1)
            {
                // ฟันครั้งที่ 2 (ต่อคอมโบ)
                comboStep = 2;
                attackTimer += attackDuration; // บวกเวลาล็อกการเดินเพิ่มสำหรับท่าที่ 2
                moveInput = 0f;
                anim.SetTrigger("Attack");
            }
        }

        // 5. กลับด้านตัวละครตามทิศที่เดิน
        if (moveInput > 0 && !facingRight)
        {
            Flip();
        }
        else if (moveInput < 0 && facingRight)
        {
            Flip();
        }

        // 6. ส่งค่าเข้า Animator
        anim.SetFloat("Speed", Mathf.Abs(moveInput));
        anim.SetFloat("yVelocity", rb.linearVelocity.y);
        anim.SetBool("isGrounded", isGrounded);
    }

    void FixedUpdate()
    {
        // สั่งเคลื่อนที่แนวนอนด้วยฟิสิกส์
        rb.linearVelocity = new Vector2(moveInput * moveSpeed, rb.linearVelocity.y);
    }

    void Flip()
    {
        facingRight = !facingRight;
        Vector3 scale = transform.localScale;
        scale.x *= -1;
        transform.localScale = scale;
    }

    // วาดวงกลมสีแดงให้เห็นระยะเช็กพื้นในหน้า Scene
    void OnDrawGizmosSelected()
    {
        if (groundCheck != null)
        {
            Gizmos.color = Color.red;
            Gizmos.DrawWireSphere(groundCheck.position, groundCheckRadius);
        }
    }
    public void SyncFacingDirection()
    {
        facingRight = transform.localScale.x > 0;
    }
}