using System.Collections.Generic;
using UnityEngine;

/// <summary>One paddy plot: water level, rice seedlings, growth / ripeness, harvesting.</summary>
public class Paddy : MonoBehaviour
{
    public Vector2 size = new Vector2(8f, 8f);
    public int cols = 6, rows = 6;
    public float startWater = 0.02f, targetWater = 0.12f, maxWater = 0.2f;
    public Transform water;

    public float WaterLevel { get; private set; }
    public float Growth { get; private set; }
    public int TotalSpots => cols * rows;
    public int PlantedCount => seedlings.Count;

    const float WaterBaseY = 0.03f;
    static readonly Color Green = new Color(0.3f, 0.72f, 0.25f);
    static readonly Color Gold = new Color(0.93f, 0.76f, 0.2f);

    readonly List<Transform> seedlings = new List<Transform>();
    Material seedMat;

    void Awake()
    {
        seedMat = Mats.Lit(Green, 0.05f);
        SetWater(startWater);
    }

    public void SetWater(float level)
    {
        WaterLevel = Mathf.Clamp(level, 0f, maxWater);
        if (water) water.localPosition = new Vector3(0f, WaterBaseY + WaterLevel, 0f);
    }

    /// <summary>World position of planting spot i (serpentine order so a drone can sweep rows).</summary>
    public Vector3 SpotWorld(int i)
    {
        int r = i / cols, c = i % cols;
        if ((r & 1) == 1) c = cols - 1 - c;
        float x = Mathf.Lerp(-size.x * 0.5f + 0.6f, size.x * 0.5f - 0.6f, cols > 1 ? c / (float)(cols - 1) : 0.5f);
        float z = Mathf.Lerp(-size.y * 0.5f + 0.6f, size.y * 0.5f - 0.6f, rows > 1 ? r / (float)(rows - 1) : 0.5f);
        return transform.TransformPoint(new Vector3(x, 0.02f, z));
    }

    public void Plant(int i)
    {
        var go = GameObject.CreatePrimitive(PrimitiveType.Cylinder);
        go.name = "Rice";
        Destroy(go.GetComponent<Collider>());
        go.GetComponent<Renderer>().sharedMaterial = seedMat;
        var t = go.transform;
        t.SetParent(transform, true);
        t.position = SpotWorld(i);
        seedlings.Add(t);
        Apply(t);
    }

    void Apply(Transform t)
    {
        float h = Mathf.Lerp(0.02f, 0.25f, Growth);
        t.localScale = new Vector3(0.06f, h, 0.06f);
        var p = t.localPosition;
        p.y = 0.02f + h;
        t.localPosition = p;
    }

    public void SetGrowth(float g)
    {
        Growth = Mathf.Clamp01(g);
        foreach (var t in seedlings) if (t) Apply(t);
    }

    public void SetRipeness(float r) { seedMat.color = Color.Lerp(Green, Gold, Mathf.Clamp01(r)); }

    /// <summary>Removes seedlings whose X (in paddy space) is within halfWidth of worldX.</summary>
    public void HarvestBand(float worldX, float halfWidth)
    {
        float lx = transform.InverseTransformPoint(new Vector3(worldX, 0f, transform.position.z)).x;
        for (int i = seedlings.Count - 1; i >= 0; i--)
        {
            if (seedlings[i] == null) { seedlings.RemoveAt(i); continue; }
            if (Mathf.Abs(transform.InverseTransformPoint(seedlings[i].position).x - lx) <= halfWidth)
            {
                Destroy(seedlings[i].gameObject);
                seedlings.RemoveAt(i);
            }
        }
    }

    public void ClearAll()
    {
        foreach (var t in seedlings) if (t) Destroy(t.gameObject);
        seedlings.Clear();
    }
}
