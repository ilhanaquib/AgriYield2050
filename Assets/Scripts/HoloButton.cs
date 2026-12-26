using System;
using UnityEngine;

/// <summary>
/// Floating holographic button. Builds its own visuals at runtime.
/// Faces -Z: orient it so its forward points away from the player.
/// </summary>
[RequireComponent(typeof(Interactable))]
public class HoloButton : MonoBehaviour
{
    public string label = "Button";
    public Color color = new Color(0.15f, 0.75f, 0.4f);
    public Vector3 size = new Vector3(0.7f, 0.24f, 0.05f);

    public event Action Clicked;
    public bool IsHeld => it != null && it.IsHeld;

    Interactable it;
    Material mat;

    public void Show(bool on) { gameObject.SetActive(on); }

    void Awake()
    {
        it = GetComponent<Interactable>();
        it.Pressed += () => Clicked?.Invoke();

        var body = GameObject.CreatePrimitive(PrimitiveType.Cube);
        body.name = "Body";
        body.transform.SetParent(transform, false);
        body.transform.localScale = size;
        mat = Mats.Unlit(color);
        body.GetComponent<Renderer>().sharedMaterial = mat;

        var lg = new GameObject("Label");
        lg.transform.SetParent(transform, false);
        lg.transform.localPosition = new Vector3(0f, 0f, -(size.z * 0.5f + 0.004f));
        var wl = lg.AddComponent<WorldLabel>();
        wl.Configure(new Vector2(size.x, size.y), new Color(0f, 0f, 0f, 0f), Color.white);
        wl.Set(label);
    }

    void Update()
    {
        if (mat == null) return;
        float k = it.IsHeld ? 0.6f : it.IsHovered ? 1.35f : 1f;
        mat.color = new Color(Mathf.Clamp01(color.r * k), Mathf.Clamp01(color.g * k), Mathf.Clamp01(color.b * k), 1f);
    }
}
