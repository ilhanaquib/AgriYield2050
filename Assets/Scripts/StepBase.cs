using UnityEngine;

public enum AgriStep { Briefing, Inspection, Planting, Water, IoT, Pest, Harvest, Summary }

/// <summary>One storyboard panel. GameManager runs steps in enum order; a step calls Complete() when done.</summary>
public abstract class StepBase : MonoBehaviour
{
    public abstract AgriStep Step { get; }
    public abstract string Title { get; }

    protected GameManager gm;

    public void Begin(GameManager manager)
    {
        gm = manager;
        OnBegin();
    }

    protected abstract void OnBegin();

    protected void Complete() { gm.CompleteStep(this); }
}
