using System;
using System.Collections.Generic;
using Il2Cpp;
using UnityEngine;
using UnityEngine.SceneManagement;
using Object = UnityEngine.Object;

namespace GrannyCheat;

public enum EKind
{
    Granny,
    Grandpa,
    Spider
}

public sealed class EnemyInfo
{
    public EKind Kind;
    public GameObject Root;
    public Transform T;
    public List<Renderer> Renderers = new();
}

public static class Game
{
    public static Camera Cam;
    public static MobileFPS Mobile;
    public static CharacterController PlayerCc;
    public static PickRay Pick;
    public static PlayerStatus Status;
    public static EnemyController EC;
    public static Inventory Inventory;
    public static MainMenu MainMenuRef;
    public static Paused PausedRef;
    public static AI_Granny GrannyAI;
    public static AI_Grandpa GrandpaAI;
    public static AI_MomSpider MomAI;

    public static readonly List<EnemyInfo> Enemies = new();
    public static readonly List<Transform> Creaky = new();

    private static float _nextRefresh;
    private static float _nextEnemyRefresh;
    private static float _nextCreakScan;

    public static Transform PlayerTransform
    {
        get
        {
            if (Mobile != null) return Mobile.transform;
            if (PlayerCc != null) return PlayerCc.transform;
            if (Cam != null) return Cam.transform.root;
            return null;
        }
    }

    public static bool InMenu
    {
        get
        {
            try { return SceneManager.GetActiveScene().name == "Menu"; }
            catch { return false; }
        }
    }

    public static void Tick()
    {
        var now = Time.time;
        if (now >= _nextRefresh)
        {
            _nextRefresh = now + 0.5f;
            RefreshRefs();
        }
        if (now >= _nextEnemyRefresh)
        {
            _nextEnemyRefresh = now + 1f;
            RefreshEnemies();
        }
        ScanCreaky();
        if (InMenu && MainMenuRef != null) RunInfo.OnMenuTick(MainMenuRef);
    }

    private static void ScanCreaky()
    {
        if (!Config.CreakyFloors)
        {
            if (Creaky.Count > 0) Creaky.Clear();
            return;
        }
        if (InMenu || Time.time < _nextCreakScan) return;
        _nextCreakScan = Time.time + 2f;
        Creaky.Clear();
        try
        {
            foreach (var t in Object.FindObjectsOfType<Transform>())
            {
                if (t == null || !t.gameObject.activeInHierarchy) continue;
                var n = t.name.ToLowerInvariant();
                if (!n.Contains("creak") && !n.Contains("squeak")) continue;
                if (t.parent != null)
                {
                    var pn = t.parent.name.ToLowerInvariant();
                    if (pn.Contains("creak") || pn.Contains("squeak")) continue;
                }
                Creaky.Add(t);
            }
        }
        catch (Exception ex)
        {
            Main.Log?.Warning("[Creaky] " + ex.Message);
        }
    }

    public static void RefreshRefs()
    {
        Cam = Camera.main;
        if (Mobile != null) PlayerCc = Mobile.characterController;
        if (EC == null && Status != null) EC = Status.EC;

        if (Mobile != null)
        {
            try
            {
                var c2 = Mobile.playerCamera2;
                if (c2 != null) Cam = c2;
                else
                {
                    var t = Mobile.playerCamera;
                    if (t != null)
                    {
                        var c = t.GetComponent<Camera>();
                        if (c != null) Cam = c;
                    }
                }
            }
            catch { }
        }
    }

    public static void ResetScene()
    {
        Enemies.Clear();
        Creaky.Clear();
        Mobile = null;
        PlayerCc = null;
        Pick = null;
        Status = null;
        EC = null;
        Inventory = null;
        MainMenuRef = null;
        PausedRef = null;
        GrannyAI = null;
        GrandpaAI = null;
        MomAI = null;
        _nextRefresh = 0f;
        _nextEnemyRefresh = 0f;
        _nextCreakScan = 0f;
    }

    public static void RefreshEnemies()
    {
        Enemies.Clear();
        try
        {
            if (EC != null)
            {
                Add(EC.Granny, EKind.Granny);
                Add(EC.Grandpa, EKind.Grandpa);
                Add(EC.MomSpider, EKind.Spider);
            }
            if (GrannyAI != null) Add(GrannyAI.gameObject, EKind.Granny);
            if (GrandpaAI != null) Add(GrandpaAI.gameObject, EKind.Grandpa);
            if (MomAI != null) Add(MomAI.gameObject, EKind.Spider);
        }
        catch (Exception ex)
        {
            Main.Log?.Warning("[Enemies] refs: " + ex.Message);
        }
    }

    private static void Add(GameObject go, EKind kind)
    {
        if (go == null) return;
        var tr = go.transform;
        foreach (var e in Enemies)
        {
            if (e.Root == go) return;
            if (e.Kind != kind || e.T == null) continue;
            if (!tr.IsChildOf(e.T) && !e.T.IsChildOf(tr)) continue;

            try
            {
                foreach (var r in go.GetComponentsInChildren<Renderer>())
                {
                    if (r == null) continue;
                    var has = false;
                    foreach (var er in e.Renderers)
                        if (er == r) { has = true; break; }
                    if (!has) e.Renderers.Add(r);
                }
            }
            catch { }
            return;
        }

        var info = new EnemyInfo
        {
            Kind = kind,
            Root = go,
            T = tr,
        };
        try
        {
            foreach (var r in go.GetComponentsInChildren<Renderer>())
                if (r != null) info.Renderers.Add(r);
        }
        catch { }
        Enemies.Add(info);
    }

    public static Color KindColor(EKind k) => k switch
    {
        EKind.Granny => new Color(1f, 0.28f, 0.38f),
        EKind.Grandpa => new Color(1f, 0.62f, 0.18f),
        _ => new Color(0.78f, 0.38f, 1f),
    };

    public static string KindName(EKind k) => k switch
    {
        EKind.Granny => "GRANNY",
        EKind.Grandpa => "GRANDPA",
        _ => "SPIDER MOM",
    };

    public static Vector3 Center(EnemyInfo e)
    {
        if (e == null || e.T == null) return Vector3.zero;
        var has = false;
        var b = default(Bounds);
        foreach (var r in e.Renderers)
        {
            if (r == null) continue;
            if (!has)
            {
                b = r.bounds;
                has = true;
            }
            else b.Encapsulate(r.bounds);
        }
        if (!has && e.Root != null)
        {
            try
            {
                var col = e.Root.GetComponentInChildren<Collider>();
                if (col != null)
                {
                    b = col.bounds;
                    has = true;
                }
            }
            catch { }
        }
        return has ? b.center : e.T.position + Vector3.up * 1.2f;
    }

    public static bool ScreenRect(EnemyInfo e, out Rect rect)
    {
        rect = default;
        if (Cam == null || e == null || e.T == null) return false;
        if (e.Renderers.Count == 0) return false;

        var has = false;
        var b = default(Bounds);
        foreach (var r in e.Renderers)
        {
            if (r == null) continue;
            if (!has)
            {
                b = r.bounds;
                has = true;
            }
            else b.Encapsulate(r.bounds);
        }
        if (!has && e.Root != null)
        {
            try
            {
                var col = e.Root.GetComponentInChildren<Collider>();
                if (col != null)
                {
                    b = col.bounds;
                    has = true;
                }
            }
            catch { }
        }
        if (!has)
        {
            var world = e.T.position + Vector3.up * 1.2f;
            var sp = Cam.WorldToScreenPoint(world);
            if (sp.z <= 0f) return false;
            var sy = Screen.height - sp.y;
            var dist = Vector3.Distance(Cam.transform.position, world);
            var fov = Cam.fieldOfView * Mathf.Deg2Rad;
            var h = (1.8f / Mathf.Max(0.2f, dist)) * (Screen.height / (2f * Mathf.Tan(fov * 0.5f)));
            h = Mathf.Clamp(h, 2f, 400f);
            rect = new Rect(sp.x - h * 0.25f, sy - h * 0.5f, h * 0.5f, h);
            return true;
        }

        float minX = float.MaxValue, minY = float.MaxValue, maxX = float.MinValue, maxY = float.MinValue;
        var c = b.center;
        var ext = b.extents;
        for (var i = 0; i < 8; i++)
        {
            var p = c + new Vector3((i & 1) == 0 ? -ext.x : ext.x,
                                   (i & 2) == 0 ? -ext.y : ext.y,
                                   (i & 4) == 0 ? -ext.z : ext.z);
            var sp = Cam.WorldToScreenPoint(p);
            if (sp.z <= 0f) return false;
            var y = Screen.height - sp.y;
            if (sp.x < minX) minX = sp.x;
            if (sp.x > maxX) maxX = sp.x;
            if (y < minY) minY = y;
            if (y > maxY) maxY = y;
        }
        rect = Rect.MinMaxRect(minX, minY, maxX, maxY);
        return rect.width > 1f && rect.height > 1f;
    }

    public static EnemyInfo BestTarget(float fovPixels)
    {
        if (Cam == null) return null;
        var center = new Vector2(Screen.width * 0.5f, Screen.height * 0.5f);
        EnemyInfo best = null;
        var bestDist = fovPixels;
        foreach (var e in Enemies)
        {
            if (e.T == null) continue;
            var sp = Cam.WorldToScreenPoint(Center(e));
            if (sp.z <= 0f) continue;
            var d = Vector2.Distance(new Vector2(sp.x, Screen.height - sp.y), center);
            if (d < bestDist)
            {
                bestDist = d;
                best = e;
            }
        }
        return best;
    }

    public static EnemyInfo TargetUnderCrosshair()
    {
        if (Cam == null) return null;
        var hits = new List<RaycastHit>();
        try
        {
            foreach (var h in Physics.RaycastAll(Cam.transform.position, Cam.transform.forward, 120f))
                hits.Add(h);
        }
        catch { return null; }

        hits.Sort((a, b) => a.distance.CompareTo(b.distance));
        var player = PlayerTransform;
        foreach (var h in hits)
        {
            var t = h.transform;
            if (t == null) continue;
            if (player != null && t.IsChildOf(player)) continue;
            foreach (var e in Enemies)
            {
                if (e.T == null) continue;
                if (t.IsChildOf(e.T) || e.T.IsChildOf(t)) return e;
            }
            return null; // first non-player hit blocks the line of sight
        }
        return null;
    }

    public static EnemyInfo TargetOnScreen()
    {
        if (Cam == null) return null;
        var cross = new Vector2(Screen.width * 0.5f, Screen.height * 0.5f);
        EnemyInfo best = null;
        var bestD = float.MaxValue;
        foreach (var e in Enemies)
        {
            if (e.T == null || !ScreenRect(e, out var r)) continue;
            if (!r.Contains(cross)) continue;
            var d = Vector2.Distance(r.center, cross);
            if (d < bestD)
            {
                bestD = d;
                best = e;
            }
        }
        return best;
    }

    public static void AimAt(EnemyInfo e)
    {
        if (Cam == null || e == null || e.T == null) return;
        var target = Center(e);
        var dir = target - Cam.transform.position;
        if (dir.sqrMagnitude < 0.01f) return;
        var rot = Quaternion.LookRotation(dir);

        if (Mobile != null)
        {
            var eu = rot.eulerAngles;
            Mobile.transform.rotation = Quaternion.Euler(0f, eu.y, 0f);
        }
        else if (PlayerCc != null)
        {
            var eu = rot.eulerAngles;
            PlayerCc.transform.rotation = Quaternion.Euler(0f, eu.y, 0f);
        }
        Cam.transform.rotation = rot;
    }

    public static bool IsEnemy(GameObject go)
    {
        if (go == null) return false;
        foreach (var e in Enemies)
            if (e.Root == go) return true;
        return false;
    }
}
