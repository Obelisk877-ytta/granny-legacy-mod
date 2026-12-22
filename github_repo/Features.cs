using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using Il2Cpp;
using UnityEngine;
using Object = UnityEngine.Object;

namespace GrannyCheat;

public static class Features
{
    [DllImport("user32.dll")]
    private static extern void mouse_event(uint dwFlags, int dx, int dy, uint dwData, UIntPtr dwExtraInfo);

    private const uint MouseLeftDown = 0x0002;
    private const uint MouseLeftUp = 0x0004;
    private const uint MouseRightDown = 0x0008;
    private const uint MouseRightUp = 0x0010;

    private static float _nextFire;
    private static float _fireUpAt;
    private static float _graceUntil;

    // Noclip
    private static bool _ncOn;
    private static readonly List<Collider> NcCols = new();
    private static Rigidbody _ncRb;
    private static bool _ncRbSaved;
    private static bool _ncGravity;
    private static bool _ncKinematic;

    // Fast
    private static MobileFPS _fastM;
    private static bool _fastSaved;
    private static float _baseMove;
    private static float _baseSpeed;
    private static float _baseCrouch;

    // Infinite ammo
    private static void AmmoTickUnused() { }

    public static void Tick()
    {
        try { TickCore(); }
        catch (Exception ex) { LogOnce("Tick", ex); }
    }

    private static void TickCore()
    {
        if (RunInfo.EndScreen)
        {
            try { Time.timeScale = 0f; } catch { }
            return;
        }
        if (Time.unscaledTime < _graceUntil) return;
        Game.Tick();
        if (DebugFlags.NoFeatures) return;

        if (Config.Aim && !Config.MenuOpen && !Game.InMenu && Game.Cam != null &&
            (Input.GetMouseButton(0) || Input.GetMouseButton(1)))
        {
            var t = Game.BestTarget(Config.AimFov);
            if (t != null) Game.AimAt(t);
        }

        TriggerTick();
        NoclipTick();
        FastTick();
        TacTick();
        LightTick();
        FovTick();
        InvisibleTick();
        GodTick();
        VanillaCrosshairTick();
        AmmoFix.Tick();
        Chams.Tick();
        WeaponLogTick();
    }

    private static float _nextWeaponLog;

    public static void LogWeapon(string tag, PickRay p)
    {
        if (!DebugFlags.ShotLog || p == null) return;
        try
        {
            static string Tx(Il2CppTMPro.TMP_Text t) => t == null ? "-" : t.text;
            static string Go(GameObject g) => g == null ? "-" : g.activeSelf ? "1" : "0";
            Main.Log?.Msg(
                $"[SHOT] {tag} ammo={p.AmmoAmount:0.#} loaded={p.LoadedGun} charged={p.IsCharged} cp={p.ChargePoints:0.#} dartE={p.DartHasEnergy} " +
                $"S1={Tx(p.Shoot1)} S2={Tx(p.Shoot2)} S3={Tx(p.Shoot3)} B1={Go(p.ShootB1)} B2={Go(p.ShootB2)} HSG={Go(p.H_SG)} HCB={Go(p.H_CB)}");
        }
        catch { }
    }

    private static void WeaponLogTick()
    {
        if (!DebugFlags.WeaponLog || Time.unscaledTime < _nextWeaponLog) return;
        _nextWeaponLog = Time.unscaledTime + 0.5f;
        try
        {
            var p = Game.Pick;
            if (p == null)
            {
                Main.Log?.Msg("[WPN] pick=null");
                return;
            }
            static string Go(GameObject g) => g == null ? "-" : g.activeSelf ? "1" : "0";
            static string Tr(Transform t) => t == null ? "-" : t.gameObject.activeSelf ? "1" : "0";
            Main.Log?.Msg(
                $"[WPN] ammo={p.AmmoAmount:0.#} loaded={p.LoadedGun} charged={p.IsCharged} cp={p.ChargePoints:0.#} dartE={p.DartHasEnergy} " +
                $"B1={Go(p.ShootB1)} B2={Go(p.ShootB2)} MA1={Go(p.MoreAmmo1)} MA2={Go(p.MoreAmmo2)} " +
                $"UI1={Go(p.AmmoUI1)} UI2={Go(p.AmmoUI2)} CB={Go(p.ChargedCrossbow)} UCB={Go(p.UnchargedCrossbow)} SD={Tr(p.SpawnDart)}");
        }
        catch (Exception ex)
        {
            Main.Log?.Msg("[WPN] " + ex.Message);
        }
    }

    private static UnityEngine.UI.Image _vcImg;
    private static bool _vcSaved, _vcWas;
    private static readonly List<GameObject> VcObjects = new();
    private static float _nextVcScan;

    private static void VanillaCrosshairTick()
    {
        if (Config.HideVanillaCrosshair)
        {
            try
            {
                var img = Game.Pick != null ? Game.Pick.Crosshair : null;
                if (img != null)
                {
                    if (!_vcSaved)
                    {
                        _vcImg = img;
                        _vcWas = img.enabled;
                        _vcSaved = true;
                    }
                    img.enabled = false;
                }
            }
            catch (Exception ex) { LogOnce("Crosshair", ex); }

            if (Time.unscaledTime < _nextVcScan) return;
            _nextVcScan = Time.unscaledTime + 0.5f;
            try
            {
                foreach (var go in VcObjects)
                    if (go != null && go.activeSelf) go.SetActive(false);

                foreach (var t in Object.FindObjectsOfType<Transform>())
                {
                    if (t == null) continue;
                    var n = t.name.ToLowerInvariant();
                    if (!n.Contains("crosshair")) continue;
                    if (!t.gameObject.activeInHierarchy) continue;
                    var go = t.gameObject;
                    var has = false;
                    foreach (var o in VcObjects)
                        if (o == go) { has = true; break; }
                    if (has) continue;
                    VcObjects.Add(go);
                    go.SetActive(false);
                }
            }
            catch (Exception ex) { LogOnce("CrosshairScan", ex); }
        }
        else if (_vcSaved || VcObjects.Count > 0)
        {
            try { if (_vcImg != null) _vcImg.enabled = _vcWas; } catch { }
            _vcSaved = false;
            _vcImg = null;
            foreach (var go in VcObjects)
                if (go != null) go.SetActive(true);
            VcObjects.Clear();
        }
    }

    private static bool _tacApplied;

    private static void TacTick()
    {
        if (!Config.Tac && !_tacApplied) return;
        if (Config.Tac)
        {
            Time.timeScale = Mathf.Clamp(Config.TacScale, 0.1f, 3f);
            _tacApplied = true;
        }
        else if (_tacApplied)
        {
            Time.timeScale = 1f;
            _tacApplied = false;
        }
    }

    private static bool _ambSaved, _ambApplied, _fogSaved, _fogApplied;
    private static Color _ambLight, _fogColor;
    private static float _ambIntensity, _fogDensity;
    private static bool _fogEnabled;

    private static void LightTick()
    {
        if (!Config.Fullbright && !_ambApplied && !Config.NoFog && !_fogApplied) return;
        if (Config.Fullbright)
        {
            if (!_ambSaved)
            {
                _ambLight = RenderSettings.ambientLight;
                _ambIntensity = RenderSettings.ambientIntensity;
                _ambSaved = true;
            }
            RenderSettings.ambientLight = Color.white;
            RenderSettings.ambientIntensity = 1.4f;
            _ambApplied = true;
        }
        else if (_ambApplied)
        {
            RenderSettings.ambientLight = _ambLight;
            RenderSettings.ambientIntensity = _ambIntensity;
            _ambApplied = false;
            _ambSaved = false;
        }

        if (Config.NoFog)
        {
            if (!_fogSaved)
            {
                _fogEnabled = RenderSettings.fog;
                _fogDensity = RenderSettings.fogDensity;
                _fogColor = RenderSettings.fogColor;
                _fogSaved = true;
            }
            RenderSettings.fog = false;
            _fogApplied = true;
        }
        else if (_fogApplied)
        {
            RenderSettings.fog = _fogEnabled;
            RenderSettings.fogDensity = _fogDensity;
            RenderSettings.fogColor = _fogColor;
            _fogApplied = false;
            _fogSaved = false;
        }
    }

    public static void ApplyFov()
    {
        try { FovTick(); }
        catch (Exception ex) { LogOnce("Fov", ex); }
    }

    private static Camera _fovCam;
    private static bool _fovSaved, _fovApplied, _zooming;
    private static float _fovBase, _zoomBase;

    private static void FovTick()
    {
        if (!Config.FovChanger && !Config.ZoomHold && !_fovApplied) return;
        var cam = Game.Cam;
        if (cam == null) return;

        if (_fovCam != cam)
        {
            _fovCam = cam;
            _fovSaved = false;
            _fovApplied = false;
            _zooming = false;
        }
        if (!_fovSaved)
        {
            _fovBase = cam.fieldOfView;
            _fovSaved = true;
        }

        var zoomHeld = Config.ZoomHold && Input.GetKey(KeyCode.Z);
        if (zoomHeld)
        {
            if (!_zooming)
            {
                _zooming = true;
                _zoomBase = cam.fieldOfView;
            }
            var target = Mathf.Clamp(Config.ZoomFov, 5f, 80f);
            cam.fieldOfView = Mathf.MoveTowards(cam.fieldOfView, target, Time.unscaledDeltaTime * 160f);
            return;
        }
        if (_zooming)
        {
            _zooming = false;
            cam.fieldOfView = Config.FovChanger ? Mathf.Clamp(Config.Fov, 20f, 140f) : _fovBase;
        }

        if (Config.FovChanger)
        {
            cam.fieldOfView = Mathf.Clamp(Config.Fov, 20f, 140f);
            _fovApplied = true;
        }
        else if (_fovApplied)
        {
            cam.fieldOfView = _fovBase;
            _fovApplied = false;
        }
    }

    public static void OnPickRayUpdate()
    {
        if (DebugFlags.NoFeatures || Time.unscaledTime < _graceUntil) return;
        try
        {
            if (!Config.Aim || Config.MenuOpen || Game.InMenu) return;
            if (!Input.GetMouseButton(0) && !Input.GetMouseButton(1)) return;
            var t = Game.BestTarget(Config.AimFov);
            if (t != null) Game.AimAt(t);
        }
        catch (Exception ex) { LogOnce("Aim", ex); }
    }

    public static void OnLateUpdate()
    {
        if (DebugFlags.NoFeatures || RunInfo.EndScreen || Time.unscaledTime < _graceUntil) return;
        try
        {
            if (!Config.Aim || Config.MenuOpen || Game.InMenu || Game.Cam == null) return;
            if (!Input.GetMouseButton(0) && !Input.GetMouseButton(1)) return;
            var t = Game.BestTarget(Config.AimFov);
            if (t != null) Game.AimAt(t);
        }
        catch (Exception ex) { LogOnce("AimLate", ex); }

        try { FovTick(); }
        catch (Exception ex) { LogOnce("FovLate", ex); }
    }

    public static void OnShoot()
    {
        if (DebugFlags.NoFeatures || Time.unscaledTime < _graceUntil) return;
        try
        {
            if (!Config.Aim || Game.InMenu) return;
            var t = Game.BestTarget(Config.AimFov);
            if (t != null) Game.AimAt(t);
        }
        catch (Exception ex) { LogOnce("Shoot", ex); }
    }

    private static readonly Dictionary<string, float> ErrAt = new();

    private static void LogOnce(string tag, Exception ex)
    {
        if (ErrAt.TryGetValue(tag, out var until) && Time.time < until) return;
        ErrAt[tag] = Time.time + 10f;
        Main.Log?.Warning($"[{tag}] {ex.Message}");
    }

    private static void TriggerTick()
    {
        if (!Config.Trigger && _fireUpAt <= 0f) return;

        if (_fireUpAt > 0f && Time.time >= _fireUpAt)
        {
            mouse_event(MouseRightUp, 0, 0, 0, UIntPtr.Zero);
            _fireUpAt = 0f;
        }

        if (!Config.Trigger || Config.MenuOpen || Game.InMenu || Time.time < _nextFire) return;
        if (Game.TargetUnderCrosshair() == null) return;

        mouse_event(MouseRightDown, 0, 0, 0, UIntPtr.Zero);
        _fireUpAt = Time.time + 0.035f;
        _nextFire = Time.time + Mathf.Max(0.03f, Config.TriggerDelay);
    }

    // ---------------------------------------------------------------- noclip

    private static void NoclipTick()
    {
        if (!Config.Noclip && !_ncOn) return;
        var player = Game.PlayerTransform;
        if (player == null) return;

        if (Config.Noclip)
        {
            if (!_ncOn) NoclipEnable(player);
            if (Config.MenuOpen) return;

            var cam = Game.Cam;
            if (cam == null) return;
            var dir = Vector3.zero;
            var f = cam.transform.forward;
            var r = cam.transform.right;
            if (Input.GetKey(KeyCode.W)) dir += f;
            if (Input.GetKey(KeyCode.S)) dir -= f;
            if (Input.GetKey(KeyCode.D)) dir += r;
            if (Input.GetKey(KeyCode.A)) dir -= r;
            if (Input.GetKey(KeyCode.Space)) dir += Vector3.up;
            if (Input.GetKey(KeyCode.LeftControl)) dir -= Vector3.up;

            if (dir.sqrMagnitude > 0.001f)
            {
                var speed = Config.NoclipSpeed;
                if (Input.GetKey(KeyCode.LeftShift)) speed *= 2f;
                player.position += dir.normalized * speed * Time.deltaTime;
            }
        }
        else if (_ncOn)
        {
            NoclipDisable();
        }
    }

    private static void NoclipEnable(Transform player)
    {
        _ncOn = true;
        NcCols.Clear();
        try
        {
            foreach (var c in player.GetComponentsInChildren<Collider>())
            {
                if (c == null || !c.enabled) continue;
                c.enabled = false;
                NcCols.Add(c);
            }
            _ncRb = player.GetComponent<Rigidbody>();
            if (_ncRb != null)
            {
                _ncRbSaved = true;
                _ncGravity = _ncRb.useGravity;
                _ncKinematic = _ncRb.isKinematic;
                _ncRb.useGravity = false;
                _ncRb.isKinematic = true;
            }
        }
        catch (Exception ex)
        {
            Main.Log?.Warning("[Noclip] " + ex.Message);
        }
    }

    private static void NoclipDisable()
    {
        _ncOn = false;
        try
        {
            foreach (var c in NcCols)
                if (c != null) c.enabled = true;
            NcCols.Clear();
            if (_ncRb != null && _ncRbSaved)
            {
                _ncRb.useGravity = _ncGravity;
                _ncRb.isKinematic = _ncKinematic;
            }
        }
        catch { }
        _ncRb = null;
        _ncRbSaved = false;
    }

    public static void OnSceneReset()
    {
        Chams.OnSceneReset();
        _ncOn = false;
        NcCols.Clear();
        _ncRb = null;
        _ncRbSaved = false;
        _fastM = null;
        _fastSaved = false;
        _fireUpAt = 0f;
        _nextFire = 0f;
        _graceUntil = Time.unscaledTime + 5f;
        _tacApplied = false;
        _invApplied = false;
        _vcSaved = false;
        _vcImg = null;
        VcObjects.Clear();
        _nextVcScan = 0f;
        try { Time.timeScale = 1f; } catch { }

        try
        {
            if (_ambApplied)
            {
                RenderSettings.ambientLight = _ambLight;
                RenderSettings.ambientIntensity = _ambIntensity;
            }
            if (_fogApplied)
            {
                RenderSettings.fog = _fogEnabled;
                RenderSettings.fogDensity = _fogDensity;
                RenderSettings.fogColor = _fogColor;
            }
        }
        catch { }
        _ambSaved = _ambApplied = _fogSaved = _fogApplied = false;
        _fovCam = null;
        _fovSaved = _fovApplied = _zooming = false;
    }

    // ------------------------------------------------------------------ fast

    private static void FastTick()
    {
        if (!Config.Fast && !_fastSaved) return;
        if (Config.Fast && !Config.Noclip)
        {
            if (Game.Mobile != null)
            {
                var m = Game.Mobile;
                if (!_fastSaved || _fastM != m)
                {
                    _fastM = m;
                    _baseMove = m.moveSpeed;
                    _baseSpeed = m.SpeedMove;
                    _baseCrouch = m.SpeedMoveCrouch;
                    _fastSaved = true;
                }
                var k = Config.FastMultiplier;
                m.moveSpeed = _baseMove * k;
                m.SpeedMove = _baseSpeed * k;
                m.SpeedMoveCrouch = _baseCrouch * k;
                return;
            }

            if (Game.PlayerCc != null && Game.PlayerCc.enabled && !Config.MenuOpen && Game.Cam != null)
            {
                var d = InputFlatDir();
                if (d.sqrMagnitude > 0.001f)
                    Game.PlayerCc.Move(d.normalized * (Config.FastMultiplier - 1f) * 6f * Time.deltaTime);
            }
        }
        else if (_fastSaved)
        {
            if (_fastM != null)
            {
                _fastM.moveSpeed = _baseMove;
                _fastM.SpeedMove = _baseSpeed;
                _fastM.SpeedMoveCrouch = _baseCrouch;
            }
            _fastSaved = false;
            _fastM = null;
        }
    }

    private static Vector3 InputFlatDir()
    {
        if (Game.Cam == null) return Vector3.zero;
        var t = Game.Cam.transform;
        var f = t.forward;
        var r = t.right;
        f.y = 0f;
        r.y = 0f;
        f.Normalize();
        r.Normalize();
        var d = Vector3.zero;
        if (Input.GetKey(KeyCode.W)) d += f;
        if (Input.GetKey(KeyCode.S)) d -= f;
        if (Input.GetKey(KeyCode.D)) d += r;
        if (Input.GetKey(KeyCode.A)) d -= r;
        return d;
    }

    // ------------------------------------------------------------------ ammo

    public static void ForceAmmo(PickRay p)
    {
        if (p == null) return;
        p.AmmoAmount = 9999f;
    }

    public static void ForceCharge(PickRay p)
    {
        if (p == null) return;
        p.DartHasEnergy = true;
        p.ChargePoints = 999f;
    }

    public static bool IsCrossbowActive(PickRay p)
    {
        try
        {
            if ((p.ShootB1 != null && p.ShootB1.activeSelf) ||
                (p.ShootB2 != null && p.ShootB2.activeSelf)) return false;
            if (p.ChargedCrossbow != null && p.ChargedCrossbow.activeInHierarchy) return true;
            if (p.UnchargedCrossbow != null && p.UnchargedCrossbow.activeInHierarchy) return true;
            if (p.SpawnDart != null && p.SpawnDart.gameObject.activeInHierarchy) return true;
        }
        catch { }
        return false;
    }

    public static bool IsDoubleBarrel(PickRay p)
    {
        try
        {
            return p.ShootB2 != null && p.ShootB2.activeSelf &&
                   (p.ShootB1 == null || !p.ShootB1.activeSelf);
        }
        catch { return false; }
    }

    // ------------------------------------------------------------- invisible

    private static bool _invApplied;
    private static string _invTag;
    private static int _invLayer;

    private static void InvisibleTick()
    {
        if (Config.Invisible)
        {
            var player = Game.PlayerTransform;
            if (!_invApplied && player != null)
            {
                _invApplied = true;
                _invTag = player.gameObject.tag;
                _invLayer = player.gameObject.layer;
                try { player.gameObject.tag = "Untagged"; } catch { }
                player.gameObject.layer = 2;
            }
        }
        else if (_invApplied)
        {
            var player = Game.PlayerTransform;
            if (player != null)
            {
                try { player.gameObject.tag = _invTag; } catch { }
                player.gameObject.layer = _invLayer;
            }
            _invApplied = false;
        }
    }

    // ------------------------------------------------------------------- god

    private static void GodTick()
    {
        if (!Config.God) return;
        try
        {
            if (Game.Status != null)
            {
                Game.Status.Killed = false;
                Game.Status.IsJumpscared = false;
            }
            if (Game.GrannyAI != null) Game.GrannyAI.CaughtPlayer = false;
            if (Game.GrandpaAI != null) Game.GrandpaAI.CaughtPlayer = false;
        }
        catch (Exception ex) { LogOnce("God", ex); }
    }

    // ------------------------------------------------------------------ kill

    public static void Kill(EKind kind)
    {
        var ec = Game.EC;
        try
        {
            if (ec != null)
            {
                if (kind == EKind.Granny) ec.GrannyDeath(false);
                else if (kind == EKind.Grandpa) ec.GrandpaDeath(false);
                else if (ec.MomSpider != null) ec.MomSpider.SetActive(false);
                Main.Log?.Msg($"[Kill] {kind} -> EnemyController");
                return;
            }
        }
        catch (Exception ex)
        {
            Main.Log?.Warning($"[Kill] {kind}: {ex.Message}");
        }

        try
        {
            if (kind == EKind.Granny && Game.GrannyAI != null)
            {
                Game.GrannyAI.DeadDisable();
                Game.GrannyAI.gameObject.SetActive(false);
                Main.Log?.Msg("[Kill] Granny -> AI.DeadDisable");
                return;
            }
            if (kind == EKind.Grandpa && Game.GrandpaAI != null)
            {
                Game.GrandpaAI.DeadDisable();
                Game.GrandpaAI.gameObject.SetActive(false);
                Main.Log?.Msg("[Kill] Grandpa -> AI.DeadDisable");
                return;
            }
        }
        catch (Exception ex)
        {
            Main.Log?.Warning($"[Kill] AI {kind}: {ex.Message}");
        }

        foreach (var e in Game.Enemies)
        {
            if (e.Kind != kind || e.Root == null) continue;
            e.Root.SetActive(false);
        }
        Main.Log?.Msg($"[Kill] {kind} -> SetActive(false)");
    }
}
