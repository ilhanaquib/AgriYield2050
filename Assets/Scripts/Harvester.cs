using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

/// <summary>Combine harvester. Model faces +Z; the header (cutter) is ~2.3 m in front of the origin.</summary>
public class Harvester : MonoBehaviour
{
    public float harvestSpeed = 4f;
    public float travelSpeed = 7f;
    public float headerOffset = 2.3f;
    public Transform reel;

    void Update()
    {
        if (reel) reel.Rotate(0f, 200f * Time.deltaTime, 0f, Space.Self);
    }

    IEnumerator Face(Vector3 dir)
    {
        dir.y = 0f;
        var target = Quaternion.LookRotation(dir);
        while (Quaternion.Angle(transform.rotation, target) > 2f)
        {
            transform.rotation = Quaternion.Slerp(transform.rotation, target, 8f * Time.deltaTime);
            yield return null;
        }
        transform.rotation = target;
    }

    IEnumerator Move(Vector3 target, float spd, Action each = null)
    {
        target.y = transform.position.y;
        while ((target - transform.position).sqrMagnitude > 0.0004f)
        {
            transform.position = Vector3.MoveTowards(transform.position, target, spd * Time.deltaTime);
            each?.Invoke();
            yield return null;
        }
    }

    float HeaderX() { return (transform.position + transform.forward * headerOffset).x; }

    public IEnumerator HarvestAll(FieldState field)
    {
        var list = new List<Paddy>(field.paddies);
        list.Sort((a, b) =>
        {
            int cz = Mathf.RoundToInt(a.transform.position.z).CompareTo(Mathf.RoundToInt(b.transform.position.z));
            return cz != 0 ? cz : a.transform.position.x.CompareTo(b.transform.position.x);
        });

        for (int idx = 0; idx < list.Count; idx++)
        {
            var p = list[idx];
            float half = p.size.x * 0.5f + 2.5f;
            Vector3 c = p.transform.position;
            Vector3 a = c + Vector3.left * half;
            Vector3 b = c + Vector3.right * half;
            if (idx % 2 == 1) { var tmp = a; a = b; b = tmp; }

            Vector3 toA = a - transform.position;
            yield return Face(toA);
            yield return Move(a, travelSpeed);
            yield return Face(b - a);
            yield return Move(b, harvestSpeed, () => p.HarvestBand(HeaderX(), 0.9f));
            p.ClearAll();
        }
    }
}
