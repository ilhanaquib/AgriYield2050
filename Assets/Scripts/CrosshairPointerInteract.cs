using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.InputSystem;
using UnityEngine.UI;

public interface IInteractable
{
    void Interact();
}

public class CrosshairPointerInteract : MonoBehaviour
{
    [Header("References")]
    public Camera vrCamera;
    [Tooltip("Optional UI graphic (e.g., center dot/ring) that changes color on hover.")]
    public Graphic crosshairGraphic;

    [Header("Raycast Settings")]
    public float maxDistance = 15f;
    public LayerMask interactableMask = ~0;

    [Header("Controller / Fallback Input")]
    [Tooltip("Use Unity Input System Gamepad south button (A / Cross) to select.")]
    public bool useGamepadSouthButton = true;
    [Tooltip("Fallback keycodes for generic Bluetooth remotes mapped as keys (e.g. JoystickButton0, Return, Space).")]
    public KeyCode[] fallbackSelectKeys = new KeyCode[]
    {
        KeyCode.JoystickButton0,
        KeyCode.Return,
        KeyCode.Space
    };
    [Tooltip("Prevents accidental double-clicks from noisy Bluetooth remotes.")]
    public float selectCooldown = 0.2f;

    [Header("Crosshair Feedback")]
    public Color normalColor = Color.white;
    public Color hoverColor = Color.green;

    public event Action<string> OnObjectSelected;

    private IInteractable _hovered3D;
    private GameObject _hoveredUI;
    private float _nextSelectTime;
    private readonly List<RaycastResult> _uiResults = new List<RaycastResult>();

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

        if (Time.time >= _nextSelectTime && IsSelectPressed())
        {
            _nextSelectTime = Time.time + selectCooldown;
            TriggerSelection();
        }
    }

    private bool IsSelectPressed()
    {
        // 1. Editor / desktop mouse click
        if (Mouse.current != null && Mouse.current.leftButton.wasPressedThisFrame)
            return true;

        // 2. Standard Input System Gamepad (A / Cross / South)
        if (useGamepadSouthButton && Gamepad.current != null && Gamepad.current.buttonSouth.wasPressedThisFrame)
            return true;

        return false;
    }

    private void UpdateHover()
    {
        _hovered3D = null;
        _hoveredUI = null;

        Vector3 screenCenter = new Vector3(Screen.width * 0.5f, Screen.height * 0.5f, 0f);

        if (EventSystem.current != null)
        {
            PointerEventData pointerData = new PointerEventData(EventSystem.current)
            {
                position = screenCenter
            };

            _uiResults.Clear();
            EventSystem.current.RaycastAll(pointerData, _uiResults);

            for (int i = 0; i < _uiResults.Count; i++)
            {
                GameObject hitObj = _uiResults[i].gameObject;
                if (hitObj.GetComponentInParent<Button>() != null ||
                    hitObj.GetComponent<IPointerClickHandler>() != null)
                {
                    _hoveredUI = hitObj;
                    break;
                }
            }
        }

        if (_hoveredUI == null)
        {
            Ray ray = vrCamera.ViewportPointToRay(new Vector3(0.5f, 0.5f, 0f));
            if (Physics.Raycast(ray, out RaycastHit hit, maxDistance, interactableMask))
            {
                _hovered3D = hit.collider.GetComponentInParent<IInteractable>();
            }
        }

        if (crosshairGraphic != null)
        {
            bool hasTarget = _hoveredUI != null || _hovered3D != null;
            crosshairGraphic.color = hasTarget ? hoverColor : normalColor;
        }
    }

    private void TriggerSelection()
    {
        if (_hoveredUI != null)
        {
            Button button = _hoveredUI.GetComponentInParent<Button>();
            if (button != null && button.interactable)
            {
                button.onClick.Invoke();
                OnObjectSelected?.Invoke(button.name);
                return;
            }

            PointerEventData pointerData = new PointerEventData(EventSystem.current)
            {
                position = new Vector3(Screen.width * 0.5f, Screen.height * 0.5f, 0f)
            };
            ExecuteEvents.ExecuteHierarchy(_hoveredUI, pointerData, ExecuteEvents.pointerClickHandler);
            OnObjectSelected?.Invoke(_hoveredUI.name);
            return;
        }

        if (_hovered3D != null)
        {
            _hovered3D.Interact();
            OnObjectSelected?.Invoke((_hovered3D as Component)?.name ?? "Interactable");
        }
    }
}