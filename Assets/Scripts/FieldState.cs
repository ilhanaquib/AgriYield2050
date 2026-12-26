using System.Collections;
using System.Collections.Generic;
using UnityEngine;

/// <summary>Shared state of the whole field + metrics shown in the final summary.</summary>
public class FieldState : MonoBehaviour
{
    public List<Paddy> paddies = new List<Paddy>();

    [Header("Metrics (filled during play)")]
    public float waterApplied;        // m3
    public float waterWasted;         // m3 above the optimal level
    public float pestResponseSeconds;
    public float pestDamage;          // 0..0.3
    public bool irrigationOn;

    public bool AllWaterAtTarget(float tolerance = 0.005f)
    {
        foreach (var p in paddies) if (p.WaterLevel < p.targetWater - tolerance) return false;
        return true;
    }

    public IEnumerator Grow(float to, float seconds)
    {
        var from = new float[paddies.Count];
        for (int i = 0; i < from.Length; i++) from[i] = paddies[i].Growth;
        for (float e = 0f; e < seconds; e += Time.deltaTime)
        {
            float k = Mathf.Clamp01(e / seconds);
            for (int i = 0; i < from.Length; i++) paddies[i].SetGrowth(Mathf.Lerp(from[i], to, k));
            yield return null;
        }
        foreach (var p in paddies) p.SetGrowth(to);
    }

    public IEnumerator Ripen(float seconds)
    {
        var from = new float[paddies.Count];
        for (int i = 0; i < from.Length; i++) from[i] = paddies[i].Growth;
        for (float e = 0f; e < seconds; e += Time.deltaTime)
        {
            float k = Mathf.Clamp01(e / seconds);
            for (int i = 0; i < from.Length; i++)
            {
                paddies[i].SetGrowth(Mathf.Lerp(from[i], 1f, k));
                paddies[i].SetRipeness(k);
            }
            yield return null;
        }
        foreach (var p in paddies) { p.SetGrowth(1f); p.SetRipeness(1f); }
    }
}
