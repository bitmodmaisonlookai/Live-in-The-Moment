using UnityEngine;

public abstract class Monsters : MonoBehaviour
{
    [Header("Base Movement Settings")]
    [SerializeField] protected float moveSpeed = 5f;

    protected Rigidbody2D rb;
    protected Animator anim;
    protected bool facingRight = true;

    // ใช้ virtual เพื่อให้คลาสลูกสามารถเขียนทับ (override) เพิ่มเติมได้
    protected virtual void Awake()
    {
        rb = GetComponent<Rigidbody2D>();
        anim = GetComponent<Animator>();
    }

    // บังคับให้คลาสลูกทุกตัวต้องเขียนวิธีเคลื่อนที่ของตัวเอง
    protected abstract void Move();

    // เมธอดกลับด้านตัวละครที่ใช้ร่วมกันได้ทุกตัว
    protected void Flip()
    {
        facingRight = !facingRight;
        Vector3 scale = transform.localScale;
        scale.x *= -1;
        transform.localScale = scale;
    }
}