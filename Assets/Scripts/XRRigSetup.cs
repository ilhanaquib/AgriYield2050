using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.XR;

/// <summary>
/// Phone-only VR setup: keeps Cardboard head tracking active on Android and only
/// allows desktop fallback inside the Unity Editor when explicitly forced.
/// </summary>
public class XRRigSetup : MonoBehaviour
{
    public Transform head;
    public GameObject leftController, rightController;
    public DesktopController desktop;
    public bool forceDesktop;
    public float desktopEyeHeight = 1.7f;

    IEnumerator Start()
    {
        // Wait a few frames for the Cardboard XR loader to initialize on Android.
        for (int i = 0; i < 10 && !XRSettings.isDeviceActive; i++)
            yield return null;

#if UNITY_ANDROID && !UNITY_EDITOR
        bool useDesktopFallback = false;
        forceDesktop = false;
#else
        bool useDesktopFallback = forceDesktop || !XRSettings.isDeviceActive;
#endif

        bool vr = !useDesktopFallback;

        if (vr)
        {
            var subsystems = new List<XRInputSubsystem>();
            SubsystemManager.GetSubsystems(subsystems);
            foreach (var s in subsystems)
                s.TrySetTrackingOriginMode(TrackingOriginModeFlags.Device);
        }
        else if (head != null)
        {
            head.localPosition = new Vector3(0f, desktopEyeHeight, 0f);
        }

        if (leftController != null) leftController.SetActive(false);
        if (rightController != null) rightController.SetActive(false);

        if (desktop != null)
            desktop.enabled = useDesktopFallback;

        Debug.Log(vr
            ? "[AgriYield] Mobile VR active (Cardboard)."
            : "[AgriYield] Editor desktop fallback active.");
    }
}