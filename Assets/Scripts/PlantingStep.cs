using System.Collections;
using UnityEngine;

/// <summary>Storyboard 3: Precision planting with a seed drone.</summary>
public class PlantingStep : StepBase
{
    public HoloButton deployButton;
    public SeedDrone drone;

    public override AgriStep Step => AgriStep.Planting;
    public override string Title => "Precision Planting";

    protected override void OnBegin()
    {
        gm.Say("Start planting via automation.\nPress DEPLOY DRONE.");
        deployButton.Clicked += OnDeploy;
        deployButton.Show(true);
    }

    void OnDeploy()
    {
        deployButton.Clicked -= OnDeploy;
        deployButton.Show(false);
        StartCoroutine(Run());
    }

    IEnumerator Run()
    {
        gm.Say("Seed Drone deployed.\nSpacing: Optimal.");
        yield return drone.PlantAll(gm.field);
        yield return gm.field.Grow(0.35f, 2f);
        gm.Say("Planting complete.");
        StartCoroutine(drone.ReturnHome());
        yield return new WaitForSeconds(2f);
        Complete();
    }
}
