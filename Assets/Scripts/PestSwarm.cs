using System.Collections;
using System.Collections.Generic;
using UnityEngine;

/// <summary>Cloud of small dark "pests" hovering over the field.</summary>
public class PestSwarm : MonoBehaviour
{
    public int count = 90;
    public float radius = 7f;

    readonly List<Transform> bugs = new List<Transform>();
    readonly List<Vector3> offsets = new List<Vector3>();
    Material mat;

    public Vector3 Center => transform.position;

    public void Spawn()
    {
        if (bugs.Count > 0) return;
        mat = Mats.Lit(new Color(0.08f, 0.05f, 0.05f), 0.3f);
        for (int i = 0; i < count; i++)
        {
            var go = GameObject.CreatePrimitive(PrimitiveType.Sphere);
            go.name = "Pest";
            Destroy(go.GetComponent<Collider>());
            go.GetComponent<Renderer>().sharedMaterial = mat;
            go.transform.SetParent(transform, false);
            go.transform.localScale = Vector3.one * 0.14f;
            bugs.Add(go.transform);
            offsets.Add(Random.insideUnitSphere * radius);
        }
    }

    void Update()
    {
        float t = Time.time;
        for (int i = 0; i < bugs.Count; i++)
        {
            if (bugs[i] == null) continue;
            Vector3 jitter = new Vector3(
                Mathf.PerlinNoise(i * 1.7f, t * 0.8f) - 0.5f,
                Mathf.PerlinNoise(i * 3.1f, t * 0.9f) - 0.5f,
                Mathf.PerlinNoise(i * 5.3f, t * 0.7f) - 0.5f) * 3f;
            bugs[i].localPosition = offsets[i] + jitter;
        }
    }

    public IEnumerator Eliminate(float seconds)
    {
        for (float e = 0f; e < seconds; e += Time.deltaTime)
        {
            float k = 1f - e / seconds;
            foreach (var b in bugs) if (b) b.localScale = Vector3.one * 0.14f * k;
            yield return null;
        }
        foreach (var b in bugs) if (b) Destroy(b.gameObject);
        bugs.Clear();
        offsets.Clear();
    }
}
