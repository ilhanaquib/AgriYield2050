using UnityEngine;

/// <summary>
/// World-space text panel (TextMesh + background quad, no TextMeshPro dependency).
/// Text is auto-fitted into the panel. The visible side faces -Z.
/// Optional: billboard toward the head, or follow the head slowly (used as the HUD).
/// </summary>
public class WorldLabel : MonoBehaviour
{
    [TextArea] public string text = "";
    public Vector2 panelSize = new Vector2(1.2f, 0.4f);
    public Color background = new Color(0.04f, 0.12f, 0.2f, 0.85f);
    public Color foreground = Color.white;
    [Range(0.3f, 1f)] public float fill = 0.85f;
    public bool billboard = false;
    public bool followHead = false;
    public float followDistance = 1.8f;
    public float followHeight = -0.4f;

    TextMesh tm;
    MeshRenderer tmRenderer;
    Transform bg;
    Material bgMat;
    Transform head;
    int fitFrames;
    bool built, snapped;

    void Awake() { Build(); }

    public void Configure(Vector2 size, Color bgColor, Color fgColor)
    {
        panelSize = size;
        background = bgColor;
        foreground = fgColor;
        Build();
    }

    public void Set(string t)
    {
        text = t;
        if (tm != null)
        {
            tm.text = t;
            fitFrames = 3;
        }
    }

    public void SetColors(Color bgColor, Color fgColor)
    {
        background = bgColor;
        foreground = fgColor;
        if (bgMat) bgMat.color = bgColor;
        if (tm) tm.color = fgColor;
    }

    void Build()
    {
        if (built)
        {
            if (bg) Destroy(bg.gameObject);
            if (tm) Destroy(tm.gameObject);
        }

        var q = GameObject.CreatePrimitive(PrimitiveType.Quad);
        q.name = "Panel";
        var col = q.GetComponent<Collider>();
        if (col) Destroy(col);
        bg = q.transform;
        bg.SetParent(transform, false);
        bg.localScale = new Vector3(panelSize.x, panelSize.y, 1f);
        bg.localPosition = new Vector3(0f, 0f, 0.002f);
        bgMat = Mats.Unlit(background);
        bgMat.renderQueue = 2990;
        var bgR = q.GetComponent<MeshRenderer>();
        bgR.sharedMaterial = bgMat;
        bgR.shadowCastingMode = UnityEngine.Rendering.ShadowCastingMode.Off;
        bgR.enabled = background.a > 0.001f;

        var t = new GameObject("Text");
        t.transform.SetParent(transform, false);
        tm = t.AddComponent<TextMesh>();
        tmRenderer = t.GetComponent<MeshRenderer>();
        Font f = Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf");
        if (f == null) f = Font.CreateDynamicFontFromOSFont("Arial", 32);
        tm.font = f;
        tmRenderer.sharedMaterial = f.material;
        tmRenderer.shadowCastingMode = UnityEngine.Rendering.ShadowCastingMode.Off;
        tm.anchor = TextAnchor.MiddleCenter;
        tm.alignment = TextAlignment.Center;
        tm.fontSize = 96;
        tm.characterSize = 0.1f;
        tm.color = foreground;
        tm.text = text;

        built = true;
        fitFrames = 3;
    }

    bool Fit()
    {
        var t = tm.transform;
        t.localScale = Vector3.one;
        Vector3 b = tmRenderer.localBounds.size;
        if (b.x < 0.0001f || b.y < 0.0001f) return false;
        float s = Mathf.Min(panelSize.x * fill / b.x, panelSize.y * fill / b.y);
        t.localScale = Vector3.one * s;
        return true;
    }

    void LateUpdate()
    {
        if (head == null && Camera.main != null) head = Camera.main.transform;

        if (head != null)
        {
            if (followHead)
            {
                Vector3 fwd = head.forward; fwd.y = 0f;
                if (fwd.sqrMagnitude < 0.01f) fwd = Vector3.forward;
                Vector3 target = head.position + fwd.normalized * followDistance + Vector3.up * followHeight;
                transform.position = snapped
                    ? Vector3.Lerp(transform.position, target, 1f - Mathf.Exp(-3f * Time.deltaTime))
                    : target;
                snapped = true;
            }
            if (billboard || followHead)
            {
                Vector3 d = transform.position - head.position;
                if (d.sqrMagnitude > 0.0001f) transform.rotation = Quaternion.LookRotation(d);
            }
        }

        if (fitFrames > 0 && tm != null)
        {
            if (string.IsNullOrEmpty(text)) fitFrames = 0;
            else if (Fit()) fitFrames--;
        }
    }
}
