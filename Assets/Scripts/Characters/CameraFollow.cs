using UnityEngine;

public class CameraFollow : MonoBehaviour
{
    public Transform target;
    public Vector3 offset = new Vector3(0, 10, -10);

    void LateUpdate()
    {
        if (target == null) return;

        // 1. 위치를 그냥 바로 타겟 + offset 으로 고정
        transform.position = target.position + offset;

        // 2. 항상 타겟을 바라보게
        transform.LookAt(target);
    }
}
