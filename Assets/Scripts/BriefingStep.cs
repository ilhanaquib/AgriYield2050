using UnityEngine;

/// <summary>Storyboard 1: Agritech Hub briefing.</summary>
public class BriefingStep : StepBase
{
    public HoloButton startButton;

    public override AgriStep Step => AgriStep.Briefing;
    public override string Title => "Agritech Hub Briefing";

    protected override void OnBegin()
    {
        gm.panel.gameObject.SetActive(true);
        gm.panel.Set("WELCOME TO AGRIYIELD 2050\n\nObjective: sustainably manage\nthis paddy field from planting to harvest.\n\nPoint at START and pull the trigger\n(desktop: aim with mouse, click)");
        gm.Say("Your mission briefing.");
        startButton.Clicked += OnStart;
        startButton.Show(true);
    }

    void OnStart()
    {
        startButton.Clicked -= OnStart;
        startButton.Show(false);
        gm.panel.gameObject.SetActive(false);
        Complete();
    }
}
