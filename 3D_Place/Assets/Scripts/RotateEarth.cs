using UnityEngine;

public class RotateEarth : MonoBehaviour
{
    // 초당 회전할 속도 (숫자를 조절해 빠르기 변경 가능)
    public float rotationSpeed = 5f;

    void Update()
    {
        // Y축(세로축)을 기준으로 천천히 회전
        transform.Rotate(0f, rotationSpeed * Time.deltaTime, 0f);
    }
}