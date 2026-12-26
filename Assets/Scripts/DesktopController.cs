using UnityEngine;

/// <summary>
/// Editor / no-headset fallback: WASD to move, mouse to look, left click to press buttons.
/// Disabled on Android phone builds so it never locks or overwrites Cardboard head tracking.
/// </summary>
public class DesktopController : MonoBehaviour
{
    public Transform rig;
    public Transform head;
    public PointerRaycaster pointer;
    public float moveSpeed = 2.5f;
    public float lookSpeed = 1f;

    float pitch;

    void OnEnable()
    {
#if UNITY_ANDROID && !UNITY_EDITOR
        enabled = false;
        return;
#endif
        Cursor.lockState = CursorLockMode.Locked;
        if (pointer)
        {
            pointer.IsPressed = InputShim.ClickHeld;
            pointer.showLine = false;
            pointer.enabled = true;
        }
    }

    void OnDisable()
    {
        Cursor.lockState = CursorLockMode.None;
        if (pointer) pointer.enabled = false;
    }

    void Update()
    {
#if UNITY_ANDROID && !UNITY_EDITOR
        enabled = false;
        return;
#endif
        if (UnityEngine.XR.XRSettings.isDeviceActive)
            return;

        Vector2 look = InputShim.Look() * lookSpeed;
        rig.Rotate(0f, look.x, 0f, Space.World);
        pitch = Mathf.Clamp(pitch - look.y, -80f, 80f);
        head.localEulerAngles = new Vector3(pitch, 0f, 0f);

        Vector2 m = InputShim.Move();
        Vector3 fwd = rig.forward; fwd.y = 0f; fwd.Normalize();
        Vector3 right = rig.right; right.y = 0f; right.Normalize();
        rig.position += (fwd * m.y + right * m.x) * moveSpeed * Time.deltaTime;
    }
}