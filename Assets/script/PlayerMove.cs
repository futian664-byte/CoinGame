using UnityEngine;
using UnityEngine.InputSystem;

public class PlayerMove : MonoBehaviour
{
    public float speed = 10f;
    public float jumpPower = 6f;
    Rigidbody rb;
    bool jumpRequest = false;

    void Start()
    {
        rb = GetComponent<Rigidbody>();
    }

    void Update()
    {
        // 落ちたらスタート位置に戻す
        if (transform.position.y < -5f)
        {
            rb.linearVelocity = Vector3.zero;
            transform.position = new Vector3(0f, 0.5f, 0f);
        }

        // スペースキーでジャンプ(地面にいるときだけ)
        var k = Keyboard.current;
        if (k != null && k.spaceKey.wasPressedThisFrame && IsGrounded())
        {
            jumpRequest = true;
        }
    }

    void FixedUpdate()
    {
        var k = Keyboard.current;
        if (k == null) return;

        float x = 0f;
        float z = 0f;
        if (k.aKey.isPressed || k.leftArrowKey.isPressed) x -= 1f;
        if (k.dKey.isPressed || k.rightArrowKey.isPressed) x += 1f;
        if (k.sKey.isPressed || k.downArrowKey.isPressed) z -= 1f;
        if (k.wKey.isPressed || k.upArrowKey.isPressed) z += 1f;

        Transform cam = Camera.main.transform;
        Vector3 forward = cam.forward;
        forward.y = 0f;
        forward.Normalize();
        Vector3 right = cam.right;
        right.y = 0f;
        right.Normalize();
        rb.AddForce((forward * z + right * x) * speed);

        if (jumpRequest)
        {
            rb.AddForce(Vector3.up * jumpPower, ForceMode.Impulse);
            jumpRequest = false;
        }
    }

    bool IsGrounded()
    {
        return Physics.Raycast(transform.position, Vector3.down, 0.6f,
            ~0, QueryTriggerInteraction.Ignore);
    }
}