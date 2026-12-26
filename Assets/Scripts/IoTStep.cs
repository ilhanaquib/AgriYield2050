using System.Collections;
using UnityEngine;

/// <summary>Storyboard 5: Integrated IoT feedback loop (VR action triggers physical hardware).</summary>
public class IoTStep : StepBase
{
    public HoloButton irrigationButton;
    public IoTBridge bridge;
    public WorldLabel statusLabel;

    public override AgriStep Step => AgriStep.IoT;
    public override string Title => "Integrated IoT Feedback Loop";

    protected override void OnBegin()
    {
        gm.Say("Switch on irrigation.\nThis VR action drives real hardware.");
        statusLabel.gameObject.SetActive(true);
        statusLabel.Set("IoT HARDWARE LINK\nIrrigation: OFF");
        bridge.StatusChanged += OnStatus;
        irrigationButton.Clicked += OnClick;
        irrigationButton.Show(true);
    }

    void OnClick()
    {
        irrigationButton.Clicked -= OnClick;
        irrigationButton.Show(false);
        gm.Say("VR action triggers\nphysical hardware.");
        gm.field.irrigationOn = true;
        statusLabel.SetColors(new Color(0.05f, 0.35f, 0.15f, 0.9f), Color.white);
        statusLabel.Set("IoT HARDWARE LINK\nIrrigation: ON");
        bridge.SetIrrigation(true);
        StartCoroutine(Finish());
    }

    void OnStatus(string s)
    {
        statusLabel.Set("IoT HARDWARE LINK\nIrrigation: ON\n" + s);
    }

    IEnumerator Finish()
    {
        yield return new WaitForSeconds(5f);
        bridge.StatusChanged -= OnStatus;
        Complete();
    }
}
