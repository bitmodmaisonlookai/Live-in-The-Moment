using System.Collections.Generic;
using UnityEngine;
using UnityEngine.InputSystem;

public class GhostRecall : MonoBehaviour
{
    // เปลี่ยนจากเก็บแค่ Vector3 เป็นเก็บทั้ง position และ scale
    private static Stack<(Vector3 position, Vector3 scale)> saveStack = new Stack<(Vector3, Vector3)>();

    [Header("Player Reference")]
    [SerializeField] private Transform playerTransform;
    private int savedHearts;

    [Header("Ghost Settings")]
    [SerializeField] private Color ghostColor = new Color(1f, 1f, 1f, 0.4f);

    private GameObject currentGhost;
    private Dictionary<BasicEnemy, BasicEnemy.EnemyState> savedEnemies = new Dictionary<BasicEnemy, BasicEnemy.EnemyState>();

    private void Update()
    {
        var keyboard = Keyboard.current;
        if (keyboard == null || playerTransform == null) return;

        // 1. กด E เพื่อบันทึกจุดเซฟและสร้างภาพตัวละครจางๆ ทิ้งไว้
        if (keyboard.eKey.wasPressedThisFrame)
        {
            if (saveStack.Count == 0)
            {
                // เก็บทั้งตำแหน่งและทิศทางการหันหน้า (localScale)
                saveStack.Push((playerTransform.position, playerTransform.localScale));
                CreateGhost();
                SaveAllEnemies();

                PlayerHealth playerHealth = playerTransform.GetComponent<PlayerHealth>();
                if (playerHealth != null)
                {
                    savedHearts = playerHealth.CurrentHearts;
                }

                Debug.Log("บันทึกจุดเซฟเรียบร้อย: " + playerTransform.position);
            }
            else
            {
                Debug.Log("มีจุดเซฟอยู่แล้ว หากต้องการเปลี่ยนให้กด Q เพื่อลบจุดเซฟเก่าก่อน");
            }
        }

        // 2. กด T เพื่อย้อนกลับไปที่จุดเซฟ
        if (keyboard.tKey.wasPressedThisFrame)
        {
            if (saveStack.Count > 0)
            {
                ReturnToSavePoint();
                PlayerHealth playerHealth = playerTransform.GetComponent<PlayerHealth>();
                if (playerHealth != null)
                {
                    playerHealth.SetHearts(savedHearts);
                }
            }
            else
            {
                Debug.Log("ยังไม่มีจุดเซฟ (กด E เพื่อสร้างจุดเซฟก่อน)");
            }
        }

        // 3. กด Q เพื่อลบจุดเซฟเก่าและลบภาพเงาทิ้ง
        if (keyboard.qKey.wasPressedThisFrame)
        {
            if (saveStack.Count > 0)
            {
                saveStack.Clear();
                RemoveGhost();
                savedEnemies.Clear();
                Debug.Log("ลบจุดเซฟเก่าเรียบร้อย");
            }
        }
    }

    private void CreateGhost()
    {
        RemoveGhost();

        SpriteRenderer playerSR = playerTransform.GetComponent<SpriteRenderer>();
        if (playerSR == null) return;

        currentGhost = new GameObject("SavePointGhost");
        currentGhost.transform.position = playerTransform.position;
        currentGhost.transform.localScale = playerTransform.localScale;

        SpriteRenderer ghostSR = currentGhost.AddComponent<SpriteRenderer>();
        ghostSR.sprite = playerSR.sprite;
        ghostSR.flipX = playerSR.flipX;
        ghostSR.sortingLayerID = playerSR.sortingLayerID;
        ghostSR.sortingOrder = playerSR.sortingOrder + 1;
        ghostSR.color = ghostColor;
    }

    private void RemoveGhost()
    {
        if (currentGhost != null)
        {
            Destroy(currentGhost);
            currentGhost = null;
        }
    }

    public void ReturnToSavePoint()
    {
        var saved = saveStack.Peek();
        playerTransform.position = saved.position;
        playerTransform.localScale = saved.scale; // คืนค่าทิศทางการหันหน้าให้ตรงกับตอนเซฟ

        AudioManager.Instance?.PlayReturn();

        PlayerMovement pm = playerTransform.GetComponent<PlayerMovement>();
        if (pm != null)
        {
            pm.SyncFacingDirection(); // ซิงก์ตัวแปร facingRight ให้ตรงกับภาพ
        }

        Rigidbody2D rb = playerTransform.GetComponent<Rigidbody2D>();
        if (rb != null)
        {
            rb.linearVelocity = Vector2.zero;
        }

        RestoreAllEnemies();
    }

    private void SaveAllEnemies()
    {
        savedEnemies.Clear();
        // ค้นหามอนสเตอร์ทุกตัวในฉาก (รวมตัวที่ตาย/ถูกซ่อนอยู่ด้วย)
        BasicEnemy[] enemies = FindObjectsByType<BasicEnemy>(FindObjectsInactive.Include, FindObjectsSortMode.None);
        foreach (BasicEnemy enemy in enemies)
        {
            savedEnemies[enemy] = enemy.GetState();
        }
    }

    private void RestoreAllEnemies()
    {
        foreach (var pair in savedEnemies)
        {
            if (pair.Key != null)
            {
                pair.Key.RestoreState(pair.Value);
            }
        }
    }
}