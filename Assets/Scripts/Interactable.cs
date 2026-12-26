using System;
using UnityEngine;

/// <summary>
/// Anything the pointer (VR controller ray or desktop mouse ray) can hover / press / hold.
/// Put it on a parent of the collider.
/// </summary>
public class Interactable : MonoBehaviour
{
    public bool interactive = true;
    public bool IsHovered { get; internal set; }
    public bool IsHeld { get; internal set; }

    public event Action Pressed;
    public event Action Released;

    internal void RaisePressed()
    {
        IsHeld = true;
        Pressed?.Invoke();
    }

    internal void RaiseReleased()
    {
        if (!IsHeld) return;
        IsHeld = false;
        Released?.Invoke();
    }
}
