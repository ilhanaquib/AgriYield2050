using System;
using UnityEngine;

public class PointerRaycaster : MonoBehaviour
{
    [Header("Ray & Visuals")]
    public float maxDistance = 25f;
    public bool showLine = true;
    public float lineStartOffset = 0.15f; // Push slightly in front of eyes/controller
    public Material lineMaterial;

    [Header("Cardboard / Mobile Input")]
    public bool allowScreenTap = true;
    public bool allowGazeDwell = false;
    public float dwellSeconds = 1.2f;

    public Func<bool> IsPressed = () => false;

    LineRenderer line;
    Interactable hover, held;
    bool wasPressed;
    float dwellTimer;

    void Awake()
    {
        line = gameObject.AddComponent<LineRenderer>();
        line.positionCount = 2;
        line.startWidth = 0.004f;
        line.endWidth = 0.0015f;
        line.useWorldSpace = true;
        line.shadowCastingMode = UnityEngine.Rendering.ShadowCastingMode.Off;
        line.receiveShadows = false;

        if (lineMaterial != null)
        {
            line.material = lineMaterial;
        }
        else
        {
            line.material = Mats.Unlit(new Color(0.4f, 0.9f, 1f, 0.85f));
        }

        line.enabled = enabled && showLine;
    }

    void OnDisable()
    {
        ResetState();
    }

    void OnEnable()
    {
        if (line) line.enabled = showLine;
        ResetState();
    }

    void ResetState()
    {
        dwellTimer = 0f;
        if (line) line.enabled = false;
        if (hover) hover.IsHovered = false;
        if (held) held.RaiseReleased();
        hover = held = null;
        wasPressed = false;
    }

    bool ReadPressed()
    {
        if (IsPressed != null && IsPressed()) return true;

        if (allowScreenTap)
        {
            if (Input.GetMouseButton(0)) return true;
            if (Input.touchCount > 0) return true;
        }

        return false;
    }

    void Update()
    {
        Vector3 origin = transform.position;
        Vector3 dir = transform.forward;
        float length = maxDistance;
        Interactable hit = null;

        if (Physics.Raycast(origin, dir, out var h, maxDistance, ~0, QueryTriggerInteraction.Ignore))
        {
            length = h.distance;
            hit = h.collider.GetComponentInParent<Interactable>();
            if (hit != null && !hit.interactive) hit = null;
        }

        if (hit != hover)
        {
            if (hover) hover.IsHovered = false;
            hover = hit;
            if (hover) hover.IsHovered = true;
            dwellTimer = 0f;
        }

        bool pressed = ReadPressed();

        // Optional gaze-dwell fallback for buttonless Cardboard viewers
        if (!pressed && allowGazeDwell && hover != null)
        {
            dwellTimer += Time.deltaTime;
            if (dwellTimer >= dwellSeconds)
            {
                pressed = true;
            }
        }
        else if (hover == null)
        {
            dwellTimer = 0f;
        }

        if (pressed && !wasPressed && hover != null)
        {
            held = hover;
            held.RaisePressed();
        }
        if (!pressed && wasPressed && held != null)
        {
            held.RaiseReleased();
            held = null;
            dwellTimer = 0f;
        }
        wasPressed = pressed;

        if (line != null)
        {
            line.enabled = showLine;
            Vector3 startPos = origin + dir * Mathf.Min(lineStartOffset, length);
            Vector3 endPos = origin + dir * length;
            line.SetPosition(0, startPos);
            line.SetPosition(1, endPos);
        }
    }
}