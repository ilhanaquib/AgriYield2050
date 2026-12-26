using System;
using System.Collections;
using UnityEngine;
using UnityEngine.Networking;

/// <summary>
/// Storyboard step 5: a VR action drives real hardware.
/// Sends GET http://{host}/irrigation?state=on|off to the ESP32 (see Hardware/ESP32_Irrigation).
/// With enableHardware = false the call is only simulated, so the experience runs without any device.
/// </summary>
public class IoTBridge : MonoBehaviour
{
    public bool enableHardware = false;
    public string host = "192.168.1.50";
    public int timeoutSeconds = 3;

    public event Action<string> StatusChanged;

    public void SetIrrigation(bool on) { StartCoroutine(Send(on)); }

    IEnumerator Send(bool on)
    {
        if (!enableHardware)
        {
            StatusChanged?.Invoke("Simulated (hardware link disabled)");
            yield break;
        }

        string url = "http://" + host + "/irrigation?state=" + (on ? "on" : "off");
        using (var req = UnityWebRequest.Get(url))
        {
            req.timeout = timeoutSeconds;
            yield return req.SendWebRequest();
            if (req.result == UnityWebRequest.Result.Success)
                StatusChanged?.Invoke("Hardware replied: " + req.downloadHandler.text.Trim());
            else
                StatusChanged?.Invoke("Hardware offline: " + req.error);
        }
    }
}
