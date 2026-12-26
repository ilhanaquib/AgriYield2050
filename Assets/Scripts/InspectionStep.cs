using System.Collections;
using UnityEngine;

/// <summary>Storyboard 2: Field inspection and planning.</summary>
public class InspectionStep : StepBase
{
    public HoloButton scanButton;

    public override AgriStep Step => AgriStep.Inspection;
    public override string Title => "Field Inspection & Planning";

    protected override void OnBegin()
    {
        gm.Say("Assess the field conditions.\nPress SCAN FIELD.");
        scanButton.Clicked += OnScan;
        scanButton.Show(true);
    }

    void OnScan()
    {
        scanButton.Clicked -= OnScan;
        scanButton.Show(false);
        StartCoroutine(Run());
    }

    IEnumerator Run()
    {
        gm.Say("Scanning...");
        yield return new WaitForSeconds(1.5f);
        gm.Say("Soil Health: Good.\nWater Level: Low.");
        yield return new WaitForSeconds(3.5f);
        Complete();
    }
}
