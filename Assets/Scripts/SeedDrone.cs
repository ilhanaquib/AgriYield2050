using System.Collections;
using System.Collections.Generic;
using UnityEngine;

/// <summary>Seed / pest-control drone. Children named "Rotor*" spin.</summary>
public class SeedDrone : MonoBehaviour
{
    public float speed = 14f;
    public float cruiseHeight = 3.5f;

    readonly List<Transform> rotors = new List<Transform>();
    Vector3 homePos;
    Quaternion homeRot;

    void Awake()
    {
        homePos = transform.position;
        homeRot = transform.rotation;
        foreach (Transform c in transform) if (c.name.StartsWith("Rotor")) rotors.Add(c);
    }

    void Update()
    {
        foreach (var r in rotors) r.Rotate(0f, 1800f * Time.deltaTime, 0f, Space.Self);
        // gentle hover bob
        if (!flying) transform.position = homePos + Vector3.up * Mathf.Sin(Time.time * 2f) * 0.05f;
    }

    bool flying;

    public IEnumerator FlyTo(Vector3 target, float spd)
    {
        flying = true;
        while ((transform.position - target).sqrMagnitude > 0.01f)
        {
            Vector3 dir = target - transform.position;
            transform.position = Vector3.MoveTowards(transform.position, target, spd * Time.deltaTime);
            dir.y = 0f;
            if (dir.sqrMagnitude > 0.01f)
                transform.rotation = Quaternion.Slerp(transform.rotation, Quaternion.LookRotation(dir), 8f * Time.deltaTime);
            yield return null;
        }
    }

    public IEnumerator PlantAll(FieldState field)
    {
        foreach (var p in field.paddies)
        {
            for (int i = 0; i < p.TotalSpots; i++)
            {
                yield return FlyTo(p.SpotWorld(i) + Vector3.up * cruiseHeight, speed);
                p.Plant(i);
            }
        }
    }

    public IEnumerator ReturnHome()
    {
        yield return FlyTo(homePos, speed);
        transform.rotation = homeRot;
        flying = false;
    }
}
