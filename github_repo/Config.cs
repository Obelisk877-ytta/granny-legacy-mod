using UnityEngine;

namespace GrannyCheat;

public static class Config
{
    // Rage
    public static bool Aim;
    public static bool Trigger;
    public static float AimFov = 170f;
    public static float TriggerDelay = 0.10f;

    // Movement
    public static bool Noclip;
    public static float NoclipSpeed = 12f;
    public static bool Fast;
    public static float FastMultiplier = 3f;

    // Misc
    public static bool Invisible;
    public static bool God;
    public static bool InfiniteAmmo;
    public static bool AmmoShotgun1 = true;
    public static bool AmmoDoubleBarrel;
    public static bool AmmoCrossbow = true;
    public static bool Tac;
    public static float TacScale = 1f;

    // Speedrun
    public static bool Keys;
    public static bool Hud = true;
    public static bool BindHud = true;
    public static float BindHudX = 18f;
    public static float BindHudY = 118f;
    public static bool HideVanillaCrosshair;
    public static bool Crosshair;
    public static bool CrossDot = true;
    public static float CrossSize = 7f;
    public static float CrossGap = 4f;
    public static float CrossThick = 2f;
    public static Color CrossColor = new Color(0.35f, 1f, 0.55f, 1f);

    // Visuals
    public static bool Esp;
    public static bool TargetEsp;
    public static bool Chams;
    public static bool CreakyFloors;
    public static bool Fullbright;
    public static bool NoFog;
    public static bool FovChanger;
    public static float Fov = 75f;
    public static bool ZoomHold;
    public static float ZoomFov = 25f;

    // UI state
    public static bool MenuOpen;

    public static bool AnyRage => Aim || Trigger;
    public static bool AnyMovement => Noclip || Fast;
    public static bool AnyMisc => Invisible || God || InfiniteAmmo;
    public static bool AnyVisual => Esp || TargetEsp;

    public static bool AnyCheat =>
        Aim || Trigger || Noclip || Fast || Invisible || God || InfiniteAmmo || Tac ||
        Esp || TargetEsp || Chams || CreakyFloors || Fullbright || NoFog || FovChanger || ZoomHold;
}
