using UnityEngine;
using UnityEngine.InputSystem;

/// Kamera wie im Unreal-Viewport: RMB = umsehen + WASD, MMB = Pan, Rad = Zoom.
public class FlyCamera : MonoBehaviour
{
    public float moveSpeed = 8f;
    public float lookSpeed = 0.15f;
    public float panSpeed = 0.02f;
    public float zoomStep = 1f;

    float yaw, pitch;

    void Start()
    {
        Vector3 e = transform.eulerAngles;
        yaw = e.y;
        pitch = e.x > 180f ? e.x - 360f : e.x;
    }

    void Update()
    {
        Mouse mouse = Mouse.current;
        Keyboard kb = Keyboard.current;
        if (mouse == null || kb == null) return;

        Vector2 delta = mouse.delta.ReadValue();

        // Rotation (+ Fliegen) bei gehaltener rechter Maustaste
        if (mouse.rightButton.isPressed)
        {
            yaw += delta.x * lookSpeed;
            pitch = Mathf.Clamp(pitch - delta.y * lookSpeed, -89f, 89f);
            transform.rotation = Quaternion.Euler(pitch, yaw, 0f);

            Vector3 move = Vector3.zero;
            if (kb.wKey.isPressed) move += transform.forward;
            if (kb.sKey.isPressed) move -= transform.forward;
            if (kb.dKey.isPressed) move += transform.right;
            if (kb.aKey.isPressed) move -= transform.right;
            if (kb.eKey.isPressed) move += Vector3.up;
            if (kb.qKey.isPressed) move -= Vector3.up;
            float speed = moveSpeed * (kb.leftShiftKey.isPressed ? 3f : 1f);
            transform.position += move * speed * Time.deltaTime;
        }

        // Pan bei gehaltener mittlerer Maustaste
        if (mouse.middleButton.isPressed)
            transform.position -= (transform.right * delta.x + transform.up * delta.y) * panSpeed;

        // Zoom mit dem Mausrad (nur Richtung, damit es auf jedem Gerät gleich schnell ist)
        float scroll = mouse.scroll.ReadValue().y;
        if (scroll != 0f)
            transform.position += transform.forward * Mathf.Sign(scroll) * zoomStep;
    }
}
