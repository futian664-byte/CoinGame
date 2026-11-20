using UnityEngine;
using UnityEngine.InputSystem;

public class CameraFollow : MonoBehaviour
{
    public Transform target;
    public float mouseSpeed = 0.1f;
    public float keySpeed = 90f;

    Vector3 offset;
    Quaternion startRot;
    float yaw = 0f;

    void Start()
    {
        offset = transform.position - target.position;
        startRot = transform.rotation;
        LockCursor();
    }

    void LateUpdate()
    {
        var m = Mouse.current;
        var k = Keyboard.current;

        // クリアやゲームオーバーで止まっている間は、マウス操作を受け付けない
        bool gameEnded = Time.timeScale == 0f;

        if (!gameEnded)
        {
            // Escでカーソルを解放、画面をクリックでまた固定
            if (k != null && k.escapeKey.wasPressedThisFrame) UnlockCursor();
            if (m != null && m.leftButton.wasPressedThisFrame
                && Cursor.lockState != CursorLockMode.Locked) LockCursor();

            // マウスを動かすだけで回る
            if (m != null && Cursor.lockState == CursorLockMode.Locked)
            {
                yaw += m.delta.x.ReadValue() * mouseSpeed;
            }

            // Q / E キーでも回せる(いらなければ消してOK)
            if (k != null)
            {
                if (k.qKey.isPressed) yaw -= keySpeed * Time.deltaTime;
                if (k.eKey.isPressed) yaw += keySpeed * Time.deltaTime;
            }
        }

        Quaternion rot = Quaternion.Euler(0f, yaw, 0f);
        transform.position = target.position + rot * offset;
        transform.rotation = rot * startRot;
    }

    void LockCursor()
    {
        Cursor.lockState = CursorLockMode.Locked;
        Cursor.visible = false;
    }

    void UnlockCursor()
    {
        Cursor.lockState = CursorLockMode.None;
        Cursor.visible = true;
    }
}