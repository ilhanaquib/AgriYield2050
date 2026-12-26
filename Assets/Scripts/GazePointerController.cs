using UnityEngine;
using UnityEngine.InputSystem;

public class GazePointerController : MonoBehaviour
{
    [Header("References")]
    public Camera vrCamera;

    [Header("Raycast")]
    public float maxDistance = 20f;
    public LayerMask interactableMask = ~0;

    [Header("Input")]
    public bool allowMouseLeftClick = true;
    public bool allowGamepadSouth = true;

    private Interactable _hovered;
    private Interactable _held;

    private void Awake()
    {
        if (vrCamera == null)
            vrCamera = Camera.main;
    }

    private void Update()
    {
        if (vrCamera == null)
            return;

        UpdateHover();
        UpdatePressAndRelease();
    }

    private void UpdateHover()
    {
        Interactable nextHover = null;

        Ray ray = vrCamera.ViewportPointToRay(new Vector3(0.5f, 0.5f, 0f));
        if (Physics.Raycast(ray, out RaycastHit hit, maxDistance, interactableMask))
        {
            var candidate = hit.collider.GetComponentInParent<Interactable>();
            if (candidate != null && candidate.interactive)
                nextHover = candidate;
        }

        if (nextHover != _hovered)
        {
            if (_hovered != null)
                _hovered.IsHovered = false;

            _hovered = nextHover;

            if (_hovered != null)
                _hovered.IsHovered = true;
        }
    }

    private void UpdatePressAndRelease()
    {
        bool pressedThisFrame = false;
        bool heldNow = false;

        if (allowMouseLeftClick && Mouse.current != null)
        {
            pressedThisFrame |= Mouse.current.leftButton.wasPressedThisFrame;
            heldNow |= Mouse.current.leftButton.isPressed;
        }

        if (allowGamepadSouth && Gamepad.current != null)
        {
            pressedThisFrame |= Gamepad.current.buttonSouth.wasPressedThisFrame;
            heldNow |= Gamepad.current.buttonSouth.isPressed;
        }

        if (pressedThisFrame && _hovered != null)
        {
            _held = _hovered;
            _held.RaisePressed();
        }

        if (!heldNow && _held != null)
        {
            _held.RaiseReleased();
            _held = null;
        }
    }
}