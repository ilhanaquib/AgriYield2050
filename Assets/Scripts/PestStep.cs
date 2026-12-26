using System.Collections;
using UnityEngine;

/// <summary>
/// Storyboard 6: Crisis event, pest outbreak. The faster the player responds, the less yield is lost
/// (up to 30% if they wait 40 s or more).
/// </summary>
public class PestStep : StepBase
{
    public PestSwarm swarm;
    public WorldLabel alert;
    public HoloButton sprayButton;
    public SeedDrone drone;
    public Light sun;

    float t0, sunBase;
    Color ambientBase;
    bool flashing;

    public override AgriStep Step => AgriStep.Pest;
    public override string Title => "Crisis Event: Pest Outbreak";

    protected override void OnBegin() { StartCoroutine(Outbreak()); }

    IEnumerator Outbreak()
    {
        gm.Say("Monitoring the field...");
        yield return new WaitForSeconds(3f);

        sunBase = sun ? sun.intensity : 1f;
        ambientBase = RenderSettings.ambientLight;

        gm.Say("Pest detected!\nYield at risk.");
        alert.gameObject.SetActive(true);
        swarm.Spawn();
        sprayButton.Clicked += OnSpray;
        sprayButton.Show(true);
        t0 = Time.time;
        flashing = true;

        for (float e = 0f; e < 2f; e += Time.deltaTime)
        {
            SetLight(Mathf.Lerp(1f, 0.4f, e / 2f));
            yield return null;
        }
        SetLight(0.4f);
    }

    void SetLight(float k)
    {
        if (sun) sun.intensity = sunBase * k;
        RenderSettings.ambientLight = ambientBase * Mathf.Lerp(0.5f, 1f, Mathf.InverseLerp(0.4f, 1f, k));
    }

    void Update()
    {
        if (!flashing) return;
        float k = Mathf.PingPong(Time.time * 2f, 1f);
        alert.SetColors(Color.Lerp(new Color(0.35f, 0f, 0f, 0.9f), new Color(0.95f, 0.1f, 0.1f, 0.95f), k), Color.white);
    }

    void OnSpray()
    {
        sprayButton.Clicked -= OnSpray;
        sprayButton.Show(false);
        StartCoroutine(Resolve());
    }

    IEnumerator Resolve()
    {
        var f = gm.field;
        f.pestResponseSeconds = Time.time - t0;
        f.pestDamage = Mathf.Clamp01(f.pestResponseSeconds / 40f) * 0.3f;

        gm.Say("Pest-control drone deployed...");
        yield return drone.FlyTo(swarm.Center + Vector3.up * 1.5f, 12f);
        yield return swarm.Eliminate(3f);

        flashing = false;
        alert.gameObject.SetActive(false);
        gm.Say("Threat neutralised.");
        StartCoroutine(drone.ReturnHome());

        for (float e = 0f; e < 2f; e += Time.deltaTime)
        {
            SetLight(Mathf.Lerp(0.4f, 1f, e / 2f));
            yield return null;
        }
        SetLight(1f);
        yield return new WaitForSeconds(1f);
        Complete();
    }
}
