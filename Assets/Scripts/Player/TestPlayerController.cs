using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class TestPlayerController : MonoBehaviour
{
    [SerializeField] private float playerSpeed = 3.0f;
    [SerializeField] private float mouseSensitivityX = 750f;
    [SerializeField] private bool lockCursor = true;

    private float yaw = 0f;
    private Vector3 movement = Vector3.zero;

    void Start()
    {
        if (lockCursor)
        {
            Cursor.lockState = CursorLockMode.Locked;
            Cursor.visible = false;
        }
    }

    void Update()
    {
        float mouseX = Input.GetAxis("Mouse X");
        yaw += mouseX * mouseSensitivityX * Time.deltaTime;
        transform.rotation = Quaternion.Euler(0f, yaw, 0f);

        float h = Input.GetAxisRaw("Horizontal"); // A,D
        float v = Input.GetAxisRaw("Vertical");   // W,S

        Vector3 moveDir = transform.right * h + transform.forward * v;
        moveDir = moveDir.normalized;

        float y = 0f;
        if (Input.GetKey(KeyCode.Q))
            y = -1f;
        else if (Input.GetKey(KeyCode.E))
            y = 1f;

        if (Input.GetKey(KeyCode.LeftShift))
            movement = new Vector3(moveDir.x, y, moveDir.z) * playerSpeed * 2f;
        else
            movement = new Vector3(moveDir.x, y, moveDir.z) * playerSpeed;

        transform.position += movement * Time.deltaTime;
    }
}
