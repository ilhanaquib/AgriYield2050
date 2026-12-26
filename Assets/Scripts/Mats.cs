using UnityEngine;
using UnityEngine.Rendering;

/// <summary>Runtime material helpers (built-in pipeline first, URP as a fallback).</summary>
public static class Mats
{
    static Shader Find(params string[] names)
    {
        foreach (var n in names)
        {
            var s = Shader.Find(n);
            if (s != null) return s;
        }
        return Shader.Find("Sprites/Default");
    }

    public static Material Lit(Color c, float smoothness = 0.15f)
    {
        var m = new Material(Find("Standard", "Universal Render Pipeline/Lit"));
        m.color = c;
        if (m.HasProperty("_Glossiness")) m.SetFloat("_Glossiness", smoothness);
        return m;
    }

    public static Material Unlit(Color c)
    {
        var m = new Material(Find("Sprites/Default"));
        m.color = c;
        return m;
    }

    /// <summary>Semi-transparent lit material (Standard "Fade" mode). Falls back to unlit.</summary>
    public static Material Transparent(Color c)
    {
        var sh = Shader.Find("Standard");
        if (sh == null) return Unlit(c);
        var m = new Material(sh);
        m.SetFloat("_Mode", 3f);
        m.SetInt("_SrcBlend", (int)BlendMode.SrcAlpha);
        m.SetInt("_DstBlend", (int)BlendMode.OneMinusSrcAlpha);
        m.SetInt("_ZWrite", 0);
        m.DisableKeyword("_ALPHATEST_ON");
        m.EnableKeyword("_ALPHABLEND_ON");
        m.DisableKeyword("_ALPHAPREMULTIPLY_ON");
        m.renderQueue = 3000;
        m.color = c;
        if (m.HasProperty("_Glossiness")) m.SetFloat("_Glossiness", 0.9f);
        return m;
    }
}
