using System.Linq;
using UnityEngine;

/// <summary>Runs the 8 storyboard steps in order and owns the head-following HUD.</summary>
public class GameManager : MonoBehaviour
{
    public FieldState field;
    public WorldLabel hud;     // follows the player: step title + speech bubble text
    public WorldLabel panel;   // big hologram panel (briefing and final summary)

    StepBase[] steps;
    int index = -1;
    string stepTitle = "";
    string speech = "";

    void Start()
    {
        steps = GetComponentsInChildren<StepBase>(true).OrderBy(s => (int)s.Step).ToArray();
        Advance();
    }

    public void CompleteStep(StepBase s)
    {
        if (steps != null && index >= 0 && index < steps.Length && steps[index] == s) Advance();
    }

    void Advance()
    {
        index++;
        if (index >= steps.Length) return;
        var s = steps[index];
        stepTitle = (index + 1) + "/" + steps.Length + "  " + s.Title;
        speech = "";
        RefreshHud();
        s.Begin(this);
    }

    public void Say(string line)
    {
        speech = line;
        RefreshHud();
    }

    void RefreshHud()
    {
        if (hud) hud.Set(stepTitle + (string.IsNullOrEmpty(speech) ? "" : "\n\n" + speech));
    }

    void Update()
    {
        // debug: N skips to the next step
        if (InputShim.SkipDown() && steps != null && index >= 0 && index < steps.Length - 1) Advance();
    }
}
