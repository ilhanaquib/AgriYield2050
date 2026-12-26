using System.Collections;
using UnityEngine;

/// <summary>
/// Storyboard 4: Real-time water management. HOLD the valve to flood the paddies;
/// release when the level is optimal. Holding past the target wastes water (counted in the summary).
/// </summary>
public class WaterStep : StepBase
{
    public HoloButton valveButton;
    public Transform wheel;
    public float flowRate = 0.02f; // metres of water depth per second

    bool active, wasHeld;

    public override AgriStep Step => AgriStep.Water;
    public override string Title => "Real-Time Water Management";

    protected override void OnBegin()
    {
        gm.Say("HOLD the valve to flood the field.\nRelease at the optimal level.");
        valveButton.Show(true);
        active = true;
        wasHeld = false;
    }

    void Update()
    {
        if (!active) return;

        bool held = valveButton.IsHeld;
        if (held)
        {
            var f = gm.field;
            foreach (var p in f.paddies)
            {
                float before = p.WaterLevel;
                p.SetWater(before + flowRate * Time.deltaTime);
                float area = p.size.x * p.size.y;
                float delta = p.WaterLevel - before;
                float over = Mathf.Max(0f, p.WaterLevel - Mathf.Max(before, p.targetWater));
                f.waterApplied += delta * area;
                f.waterWasted += over * area;
            }
            if (wheel) wheel.Rotate(0f, 0f, -180f * Time.deltaTime, Space.Self);
        }

        if (wasHeld && !held) OnRelease();
        wasHeld = held;
    }

    void OnRelease()
    {
        if (gm.field.AllWaterAtTarget())
        {
            active = false;
            valveButton.Show(false);
            StartCoroutine(Finish());
        }
        else
        {
            gm.Say("Water still low.\nKeep holding the valve.");
        }
    }

    IEnumerator Finish()
    {
        gm.Say("Water level optimal.\nThe field is flooded.");
        yield return gm.field.Grow(0.7f, 4f);
        Complete();
    }
}
