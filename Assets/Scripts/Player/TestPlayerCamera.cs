using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class TestPlayerCamera : MonoBehaviour
{
    [SerializeField] private Transform target;     // Player
    [SerializeField] private Vector3 offset;
    [SerializeField] private float cameraSpeed = 10f;
    [SerializeField] private float mouseSensitivityY = 750f;

    private float pitch = 0f;  // 상하 회전값(카메라)

    void LateUpdate()
    {
        float mouseY = Input.GetAxis("Mouse Y") * mouseSensitivityY * Time.deltaTime;

        pitch -= mouseY;
        pitch = Mathf.Clamp(pitch, -45f, 60f);

        // 카메라 위치 업데이트
        Vector3 nextCamPos = target.position + Quaternion.Euler(pitch, target.eulerAngles.y, 0f) * offset;
        transform.position = Vector3.Lerp(transform.position, nextCamPos, Time.deltaTime * cameraSpeed);

        // 플레이어 바라보기
        transform.LookAt(target.position + Vector3.up * 1.5f);
    }
}
