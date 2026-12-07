using UnityEngine;

public class CameraFollow : MonoBehaviour
{
    [Header("Target Settings")]
    [SerializeField] private Transform target; // ลาก Player มาใส่ช่องนี้

    [Header("Camera Settings")]
    [SerializeField] private Vector3 offset = new Vector3(0f, 1f, -10f); // ระยะห่างกล้อง (ค่า Z ต้องเป็น -10 สำหรับ 2D)
    [SerializeField] private float smoothTime = 0.2f; // ความหน่วงเวลาตาม (ยิ่งน้อยยิ่งตามติดไว)

    private Vector3 velocity = Vector3.zero;

    private void LateUpdate()
    {
        if (target == null) return;

        // คำนวณตำแหน่งเป้าหมายของกล้อง
        Vector3 targetPosition = target.position + offset;

        // เลื่อนกล้องตามตัวละครอย่างนุ่มนวล
        transform.position = Vector3.SmoothDamp(transform.position, targetPosition, ref velocity, smoothTime);
    }
}