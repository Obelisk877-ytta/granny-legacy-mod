using System;
using System.Collections.Generic;
using UnityEngine;

namespace GrannyCheat;

public enum BindAction
{
    Aim,
    Trigger,
    Noclip,
    Fast,
    Invisible,
    God,
    Ammo,
    Tac,
    Esp,
    TargetEsp,
    Chams,
    Hud,
    Keys,
    Crosshair,
    Fullbright,
    NoFog,
    Fov,
    KillGranny,
    KillGrandpa
}

public static class Binds
{
    public static readonly BindAction[] All =
    {
        BindAction.Aim, BindAction.Trigger, BindAction.Noclip, BindAction.Fast,
        BindAction.Invisible, BindAction.God, BindAction.Ammo, BindAction.Tac,
        BindAction.Esp, BindAction.TargetEsp, BindAction.Chams, BindAction.Hud,
        BindAction.Keys, BindAction.Crosshair, BindAction.Fullbright, BindAction.NoFog,
        BindAction.Fov, BindAction.KillGranny, BindAction.KillGrandpa
    };

    public static readonly Dictionary<BindAction, KeyCode> Keys = new();
    public static BindAction? Listening;

    public static string Label(BindAction a) => a switch
    {
        BindAction.Aim => "AIMBOT",
        BindAction.Trigger => "TRIGGER BOT",
        BindAction.Noclip => "NOCLIP",
        BindAction.Fast => "FAST",
        BindAction.Invisible => "INVISIBLE",
        BindAction.God => "GODMODE",
        BindAction.Ammo => "INFINITE AMMO",
        BindAction.Tac => "TAC",
        BindAction.Esp => "ESP",
        BindAction.TargetEsp => "TARGET ESP",
        BindAction.Chams => "CHAMS",
        BindAction.Hud => "HUD / WATERMARK",
        BindAction.Keys => "KEYSTROKES",
        BindAction.Crosshair => "CUSTOM CROSSHAIR",
        BindAction.Fullbright => "FULLBRIGHT",
        BindAction.NoFog => "NO FOG",
        BindAction.Fov => "FOV CHANGER",
        BindAction.KillGranny => "KILL GRANNY",
        _ => "KILL GRANDPA"
    };

    public static KeyCode Get(BindAction a) => Keys.TryGetValue(a, out var k) ? k : KeyCode.None;

    public static bool IsOn(BindAction a) => a switch
    {
        BindAction.Aim => Config.Aim,
        BindAction.Trigger => Config.Trigger,
        BindAction.Noclip => Config.Noclip,
        BindAction.Fast => Config.Fast,
        BindAction.Invisible => Config.Invisible,
        BindAction.God => Config.God,
        BindAction.Ammo => Config.InfiniteAmmo,
        BindAction.Tac => Config.Tac,
        BindAction.Esp => Config.Esp,
        BindAction.TargetEsp => Config.TargetEsp,
        BindAction.Chams => Config.Chams,
        BindAction.Hud => Config.Hud,
        BindAction.Keys => Config.Keys,
        BindAction.Crosshair => Config.Crosshair,
        BindAction.Fullbright => Config.Fullbright,
        BindAction.NoFog => Config.NoFog,
        BindAction.Fov => Config.FovChanger,
        _ => false
    };

    public static void Toggle(BindAction a)
    {
        switch (a)
        {
            case BindAction.Aim: Config.Aim = !Config.Aim; break;
            case BindAction.Trigger: Config.Trigger = !Config.Trigger; break;
            case BindAction.Noclip: Config.Noclip = !Config.Noclip; break;
            case BindAction.Fast: Config.Fast = !Config.Fast; break;
            case BindAction.Invisible: Config.Invisible = !Config.Invisible; break;
            case BindAction.God: Config.God = !Config.God; break;
            case BindAction.Ammo: Config.InfiniteAmmo = !Config.InfiniteAmmo; break;
            case BindAction.Tac: Config.Tac = !Config.Tac; break;
            case BindAction.Esp: Config.Esp = !Config.Esp; break;
            case BindAction.TargetEsp: Config.TargetEsp = !Config.TargetEsp; break;
            case BindAction.Chams: Config.Chams = !Config.Chams; break;
            case BindAction.Hud: Config.Hud = !Config.Hud; break;
            case BindAction.Keys: Config.Keys = !Config.Keys; break;
            case BindAction.Crosshair: Config.Crosshair = !Config.Crosshair; break;
            case BindAction.Fullbright: Config.Fullbright = !Config.Fullbright; break;
            case BindAction.NoFog: Config.NoFog = !Config.NoFog; break;
            case BindAction.Fov: Config.FovChanger = !Config.FovChanger; break;
            case BindAction.KillGranny: Features.Kill(EKind.Granny); break;
            case BindAction.KillGrandpa: Features.Kill(EKind.Grandpa); break;
        }
        ConfigFile.Save();
    }

    public static void Set(BindAction a, KeyCode k)
    {
        if (k == KeyCode.None)
        {
            Keys.Remove(a);
        }
        else
        {
            foreach (var other in All)
                if (other != a && Get(other) == k) Keys.Remove(other);
            Keys[a] = k;
        }
        ConfigFile.Save();
    }

    public static void HandleInput()
    {
        if (Listening.HasValue) return;
        foreach (var a in All)
        {
            var k = Get(a);
            if (k == KeyCode.None) continue;
            if (Input.GetKeyDown(k)) Toggle(a);
        }
    }
}
