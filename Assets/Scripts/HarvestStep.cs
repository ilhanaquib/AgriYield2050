using System.Collections;
using UnityEngine;

/// <summary>Storyboard 7: Harvest operations.</summary>
public class HarvestStep : StepBase
{
    public HoloButton harvestButton;
    public Harvester harvester;

    public override AgriStep Step => AgriStep.Harvest;
    public override string Title => "Harvest Operations";

    protected override void OnBegin() { StartCoroutine(Prepare()); }

    IEnumerator Prepare()
    {
        gm.Say("The crop is maturing...");
        yield return gm.field.Ripen(4f);
        gm.Say("Crop is mature.\nPress START HARVEST.");
        harvestButton.Clicked += OnClick;
        harvestButton.Show(true);
    }

    void OnClick()
    {
        harvestButton.Clicked -= OnClick;
        harvestButton.Show(false);
        StartCoroutine(Run());
    }

    IEnumerator Run()
    {
        gm.Say("Harvest in progress...");
        yield return harvester.HarvestAll(gm.field);
        gm.Say("The mature crop is\nharvested efficiently.");
        yield return new WaitForSeconds(2.5f);
        Complete();
    }
}
