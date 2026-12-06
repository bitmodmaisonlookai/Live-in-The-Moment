using System.Collections.Generic;
using UnityEngine;
using UnityEngine.InputSystem;

public struct TimePoint
{
    public Vector3 position;
    public Vector3 scale;

    public TimePoint(Vector3 pos, Vector3 scl)
    {
        position = pos;
        scale = scl;
    }
}

public class TimeRewind : MonoBehaviour
{
    [Header("Rewind Settings")]
    [SerializeField] private float maxRecordSeconds = 5f;

    private Stack<TimePoint> timeStack = new Stack<TimePoint>();
    private Rigidbody2D rb;
    private bool isRewinding = false;
    private int maxFrames;

    void Start()
    {
        rb = GetComponent<Rigidbody2D>();
        maxFrames = Mathf.RoundToInt(maxRecordSeconds / Time.fixedDeltaTime);
    }

    void Update()
    {
        var keyboard = Keyboard.current;
        if (keyboard == null) return;

        // กด R ครั้งเดียวเพื่อย้อนเวลาเองอัตโนมัติจนกว่า Stack จะหมด
        if (keyboard.rKey.wasPressedThisFrame && !isRewinding && timeStack.Count > 0)
        {
            StartRewind();
        }
    }

    void FixedUpdate()
    {
        if (isRewinding)
        {
            Rewind();
        }
        else
        {
            Record();
        }
    }

    private void Record()
    {
        if (timeStack.Count < maxFrames)
        {
            timeStack.Push(new TimePoint(transform.position, transform.localScale));
        }
    }

    private void Rewind()
    {
        if (timeStack.Count > 0)
        {
            TimePoint point = timeStack.Pop();
            transform.position = point.position;
            transform.localScale = point.scale;
        }
        else
        {
            StopRewind();
        }
    }

    private void StartRewind()
    {
        isRewinding = true;
        rb.bodyType = RigidbodyType2D.Kinematic;
        rb.linearVelocity = Vector2.zero;
    }

    private void StopRewind()
    {
        isRewinding = false;
        rb.bodyType = RigidbodyType2D.Dynamic;
    }

    public void ClearHistory()
    {
        timeStack.Clear();
    }
}