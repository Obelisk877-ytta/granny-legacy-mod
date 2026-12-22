using System;
using System.Collections.Generic;
using UnityEngine;

namespace GrannyCheat;

public static class Chams
{
    private static readonly Dictionary<Renderer, Material> Original = new();
    private static readonly Dictionary<EKind, Material> Mats = new();
    private static Shader _shader;
    private static bool _warned;
    private static float _next;

    public static void Tick()
    {
        if (!Config.Chams)
        {
            Restore();
            return;
        }
        if (Time.unscaledTime < _next) return;
        _next = Time.unscaledTime + 0.75f;
        Apply();
    }

    private static void Apply()
    {
        try
        {
            if (_shader == null)
            {
                _shader = Shader.Find("Hidden/Internal-Colored");
                if (_shader == null) _shader = Shader.Find("Unlit/Color");
                if (_shader == null)
                {
                    if (!_warned)
                    {
                        _warned = true;
                        Main.Log?.Warning("[Chams] shader not found");
                    }
                    return;
                }
            }

            foreach (var e in Game.Enemies)
            {
                if (e.Root == null) continue;
                var mat = GetMat(e.Kind);
                foreach (var r in e.Renderers)
                {
                    if (r == null) continue;
                    if (!Original.ContainsKey(r)) Original[r] = r.sharedMaterial;
                    r.sharedMaterial = mat;
                }
            }
        }
        catch (Exception ex)
        {
            Main.Log?.Warning("[Chams] " + ex.Message);
        }
    }

    private static Material GetMat(EKind kind)
    {
        if (Mats.TryGetValue(kind, out var m) && m != null) return m;
        var c = Game.KindColor(kind);
        m = new Material(_shader) { hideFlags = HideFlags.DontSave };
        m.SetColor("_Color", new Color(c.r, c.g, c.b, 0.58f));
        m.SetInt("_ZTest", 8);   // Always
        m.SetInt("_ZWrite", 0);
        m.SetInt("_Cull", 0);
        m.SetInt("_SrcBlend", 5);
        m.SetInt("_DstBlend", 10);
        Mats[kind] = m;
        return m;
    }

    public static void Restore()
    {
        try
        {
            foreach (var kv in Original)
                if (kv.Key != null) kv.Key.sharedMaterial = kv.Value;
        }
        catch { }
        Original.Clear();
    }

    public static void OnSceneReset()
    {
        Restore();
        try
        {
            foreach (var m in Mats.Values)
                if (m != null) UnityEngine.Object.Destroy(m);
        }
        catch { }
        Mats.Clear();
        _next = 0f;
    }
}
