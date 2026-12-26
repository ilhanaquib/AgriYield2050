using UnityEngine;
using UnityEngine.SceneManagement;

/// <summary>Storyboard 8: Yield and resource feedback summary.</summary>
public class SummaryStep : StepBase
{
    public HoloButton restartButton;

    public override AgriStep Step => AgriStep.Summary;
    public override string Title => "Yield & Resource Feedback Summary";

    protected override void OnBegin()
    {
        var f = gm.field;

        float wasteFraction = f.waterApplied > 0.0001f ? f.waterWasted / f.waterApplied : 0f;
        float waterEfficiency = 1f - wasteFraction;
        float finalYield = 100f * (1f - f.pestDamage) * (0.85f + 0.15f * waterEfficiency);
        string soil = waterEfficiency >= 0.9f ? "Improved" : "Stable";
        bool success = finalYield >= 85f;

        gm.panel.gameObject.SetActive(true);
        gm.panel.Set(
            "YIELD & RESOURCE SUMMARY\n\n" +
            "Final Yield: " + Mathf.RoundToInt(finalYield) + "%\n" +
            "Water Used: " + f.waterApplied.ToString("0.0") + " m3  (waste " + Mathf.RoundToInt(wasteFraction * 100f) + "%)\n" +
            "Pest Response: " + Mathf.RoundToInt(f.pestResponseSeconds) + " s\n" +
            "Soil Health: " + soil + "\n" +
            "IoT Irrigation: " + (f.irrigationOn ? "Linked" : "Not used") + "\n\n" +
            (success ? "MISSION: SUCCESS" : "MISSION: NEEDS IMPROVEMENT"));
        gm.panel.SetColors(success ? new Color(0.04f, 0.25f, 0.12f, 0.92f) : new Color(0.3f, 0.15f, 0.04f, 0.92f), Color.white);

        gm.Say("Review your performance and impact.");
        restartButton.Clicked += OnRestart;
        restartButton.Show(true);
    }

    void OnRestart()
    {
        restartButton.Clicked -= OnRestart;
        SceneManager.LoadScene(SceneManager.GetActiveScene().name);
    }
}
