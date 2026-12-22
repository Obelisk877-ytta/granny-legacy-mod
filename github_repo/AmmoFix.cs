using System;
using Il2Cpp;
using UnityEngine;

namespace GrannyCheat;

public static class AmmoFix
{
    private const string MainPick = "PlayerStuff/Player/CameraShakeAnim/CameraPivot/Main Camera/PickRay";
    private const string ShotgunHand = "PlayerStuff/HandHoldObjects/ShotgunHand";

    private static readonly string[] ExtraPicks =
    {
        "PlayerStuff/HandHoldObjects/PepperSprayHand",
        "PlayerStuff/HandHoldObjects/PepperSpray",
        "PlayerStuff/HandHoldObjects/ArmborstHand",
    };

    private static ShotgunHandSounds _sounds;

    public static void Tick()
    {
        if (!Config.InfiniteAmmo) return;
        try
        {
            if (_sounds == null)
            {
                var sh = GameObject.Find(ShotgunHand);
                if (sh != null) _sounds = sh.GetComponent<ShotgunHandSounds>();
            }

            var main = GameObject.Find(MainPick);
            if (main != null)
            {
                var p = main.GetComponent<PickRay>();
                if (p != null) Apply(p);
            }

            foreach (var path in ExtraPicks)
            {
                var go = GameObject.Find(path);
                if (go == null) continue;
                var p = go.GetComponent<PickRay>();
                if (p != null) Apply(p);
            }
        }
        catch (Exception ex)
        {
            Main.Log?.Warning("[AmmoFix] " + ex.Message);
        }
    }

    private static void Apply(PickRay p)
    {
        if (Config.AmmoShotgun1 || Config.AmmoDoubleBarrel)
        {
            if (p.AmmoAmount == 0f && _sounds != null) _sounds.LoadSound();
            p.AmmoAmount = 1f;
        }
        if (Config.AmmoCrossbow)
        {
            p.IsCharged = true;
            p.DartHasEnergy = true;
            p.ChargePoints = 999f;
        }
    }
}
