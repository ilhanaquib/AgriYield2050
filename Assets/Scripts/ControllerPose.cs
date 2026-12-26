using UnityEngine;
using UnityEngine.XR;

/// <summary>
/// Drives a controller transform from the XR runtime and feeds trigger/grip presses to the pointer.
/// Uses UnityEngine.XR.InputDevices, so it works with OpenXR (Quest Link, Quest standalone, SteamVR...).
/// </summary>
[RequireComponent(typeof(PointerRaycaster))]
public class ControllerPose : MonoBehaviour
{
    public XRNode node = XRNode.RightHand;

    PointerRaycaster pointer;
    InputDevice device;

    void Awake() { pointer = GetComponent<PointerRaycaster>(); }

    void OnEnable() { pointer.IsPressed = Pressed; }

    void Update()
    {
        if (!device.isValid) device = InputDevices.GetDeviceAtXRNode(node);
        if (!device.isValid) return;

        if (device.TryGetFeatureValue(CommonUsages.devicePosition, out var p)) transform.localPosition = p;
        if (device.TryGetFeatureValue(CommonUsages.deviceRotation, out var r)) transform.localRotation = r;
    }

    bool Pressed()
    {
        if (!device.isValid) return false;
        if (device.TryGetFeatureValue(CommonUsages.triggerButton, out var t) && t) return true;
        if (device.TryGetFeatureValue(CommonUsages.gripButton, out var g) && g) return true;
        return false;
    }
}
