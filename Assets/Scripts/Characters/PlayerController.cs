using UnityEngine;

[RequireComponent(typeof(Rigidbody))]
public class PlayerController : MonoBehaviour
{
    public float moveSpeed = 5f;

    private Rigidbody rb;
    private Vector3 input;

    void Awake()
    {
        rb = GetComponent<Rigidbody>();
    }

    void Update()
    {
        float h = Input.GetAxisRaw("Horizontal");  // A,D / Left,Right
        float v = Input.GetAxisRaw("Vertical");    // W,S / Up,Down

        input = new Vector3(h, 0f, v).normalized;
    }

    void FixedUpdate()
    {
        if (input.sqrMagnitude > 0.01f)
        {
            Vector3 move = input * moveSpeed * Time.fixedDeltaTime;
            rb.MovePosition(rb.position + move);

            // 바라보는 방향도 회전
            rb.rotation = Quaternion.LookRotation(input, Vector3.up);
        }
    }
}
