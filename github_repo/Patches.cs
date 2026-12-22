using System;
using HarmonyLib;
using Il2Cpp;

namespace GrannyCheat;

[HarmonyPatch]
internal static class Patches
{
    // --------------------------------------------------------------- captures

    [HarmonyPatch(typeof(MobileFPS), "Start")]
    internal static class MobileStart
    {
        [HarmonyPostfix]
        private static void Postfix(MobileFPS __instance)
        {
            try
            {
                Game.Mobile = __instance;
                if (Game.PlayerCc == null) Game.PlayerCc = __instance.characterController;
            }
            catch { }
        }
    }

    [HarmonyPatch(typeof(PickRay), "Update")]
    internal static class PickRayUpdate
    {
        private static bool _loggedItems;

        [HarmonyPrefix]
        private static void Prefix(PickRay __instance)
        {
            try
            {
                var player = Game.PlayerTransform;
                if (player != null && __instance.transform != player && !__instance.transform.IsChildOf(player)) return;

                Game.Pick = __instance;
                try { if (__instance.PlayerStatus != null) Game.Status = __instance.PlayerStatus; } catch { }
                try { if (__instance.EnemyControl != null) Game.EC = __instance.EnemyControl; } catch { }
                try { if (__instance.Inventory != null) Game.Inventory = __instance.Inventory; } catch { }
                if (!_loggedItems && Game.Inventory != null)
                {
                    _loggedItems = true;
                    try
                    {
                        foreach (var it in Game.Inventory.ItemDefs)
                            Main.Log?.Msg("[ITEM] " + it.itemName);
                    }
                    catch (Exception ex) { Main.Log?.Msg("[ITEM] " + ex.Message); }
                }
                Features.OnPickRayUpdate();
            }
            catch { }
        }
    }

    // --------------------------------------------------------------- run info

    [HarmonyPatch(typeof(MainMenu), "Start")]
    internal static class MainMenuStart
    {
        [HarmonyPostfix]
        private static void Postfix(MainMenu __instance) => Game.MainMenuRef = __instance;
    }

    [HarmonyPatch(typeof(Paused), "Start")]
    internal static class PausedStart
    {
        [HarmonyPostfix]
        private static void Postfix(Paused __instance) => Game.PausedRef = __instance;
    }

    [HarmonyPatch(typeof(SeedManager), "GeneratePlacement")]
    internal static class SeedPlacement
    {
        [HarmonyPostfix]
        private static void Postfix(SeedManager __instance)
        {
            try
            {
                RunInfo.Seed = __instance.Seed;
                RunInfo.RandomSeed = __instance.RandomizeSeed;
            }
            catch { }
        }
    }

    [HarmonyPatch(typeof(Escapes), "EscapeDoor")]
    internal static class EscapeDoorPatch
    {
        [HarmonyPostfix]
        private static void Postfix() => RunInfo.Finish();
    }

    [HarmonyPatch(typeof(Escapes), "EscapeCar")]
    internal static class EscapeCarPatch
    {
        [HarmonyPostfix]
        private static void Postfix() => RunInfo.Finish();
    }

    [HarmonyPatch(typeof(Escapes), "EscapeCellar")]
    internal static class EscapeCellarPatch
    {
        [HarmonyPostfix]
        private static void Postfix() => RunInfo.Finish();
    }

    [HarmonyPatch(typeof(Escapes), "EscapeRobo")]
    internal static class EscapeRoboPatch
    {
        [HarmonyPostfix]
        private static void Postfix() => RunInfo.Finish();
    }

    // ---------------------------------------------------------------- shooting

    [HarmonyPatch(typeof(PickRay), "ShootGun1")]
    internal static class ShootGun1
    {
        [HarmonyPrefix]
        private static void Prefix(PickRay __instance)
        {
            try
            {
                Game.Pick = __instance;
                Features.LogWeapon("SG1", __instance);
                Features.OnShoot();
            }
            catch { }
        }
    }

    [HarmonyPatch(typeof(PickRay), "ShootGun2")]
    internal static class ShootGun2
    {
        [HarmonyPrefix]
        private static void Prefix(PickRay __instance)
        {
            try
            {
                Game.Pick = __instance;
                Features.LogWeapon("SG2", __instance);
                Features.OnShoot();
            }
            catch { }
        }
    }

    // ------------------------------------------------------------------- eyes

    [HarmonyPatch(typeof(Eyes_Granny), "FixedUpdate")]
    internal static class EyesGrannyPatch
    {
        [HarmonyPrefix]
        private static bool Prefix(Eyes_Granny __instance)
        {
            try
            {
                if (__instance.AI != null) Game.GrannyAI = __instance.AI;
                if (!Config.Invisible) return true;
                __instance.Seeing = false;
                __instance.PlayerSpotted = false;
                return false;
            }
            catch { return true; }
        }
    }

    [HarmonyPatch(typeof(Eyes_Grandpa), "FixedUpdate")]
    internal static class EyesGrandpaPatch
    {
        [HarmonyPrefix]
        private static bool Prefix(Eyes_Grandpa __instance)
        {
            try
            {
                if (__instance.AI != null) Game.GrandpaAI = __instance.AI;
                if (!Config.Invisible) return true;
                __instance.Seeing = false;
                __instance.PlayerSpotted = false;
                return false;
            }
            catch { return true; }
        }
    }

    [HarmonyPatch(typeof(Eyes_MomSpider), "FixedUpdate")]
    internal static class EyesMomPatch
    {
        [HarmonyPrefix]
        private static bool Prefix(Eyes_MomSpider __instance)
        {
            try
            {
                if (__instance.AI != null) Game.MomAI = __instance.AI;
                if (!Config.Invisible) return true;
                __instance.Seeing = false;
                return false;
            }
            catch { return true; }
        }
    }

    // ---------------------------------------------------------------- godmode

    [HarmonyPatch(typeof(PlayerStatus), "GrannyCaughtYou")]
    internal static class DeathGranny
    {
        [HarmonyPrefix]
        private static bool Prefix() => !Config.God;
    }

    [HarmonyPatch(typeof(PlayerStatus), "GrannyCaughtYouBed")]
    internal static class DeathGrannyBed
    {
        [HarmonyPrefix]
        private static bool Prefix() => !Config.God;
    }

    [HarmonyPatch(typeof(PlayerStatus), "GrandpaCaughtYou")]
    internal static class DeathGrandpa
    {
        [HarmonyPrefix]
        private static bool Prefix() => !Config.God;
    }

    [HarmonyPatch(typeof(PlayerStatus), "GrandpaCaughtYouBed")]
    internal static class DeathGrandpaBed
    {
        [HarmonyPrefix]
        private static bool Prefix() => !Config.God;
    }

    [HarmonyPatch(typeof(PlayerStatus), "MomDeath")]
    internal static class DeathMom
    {
        [HarmonyPrefix]
        private static bool Prefix() => !Config.God;
    }

    [HarmonyPatch(typeof(PlayerStatus), "KnockDeath")]
    internal static class DeathKnock
    {
        [HarmonyPrefix]
        private static bool Prefix() => !Config.God;
    }

    [HarmonyPatch(typeof(PlayerStatus), "NormalDeath")]
    internal static class DeathNormal
    {
        [HarmonyPrefix]
        private static bool Prefix() => !Config.God;
    }

    [HarmonyPatch(typeof(PlayerStatus), "DamageFeet")]
    internal static class DamageFeet
    {
        [HarmonyPrefix]
        private static bool Prefix() => !Config.God;
    }

    [HarmonyPatch(typeof(PlayerStatus), "DamageSpider")]
    internal static class DamageSpider
    {
        [HarmonyPrefix]
        private static bool Prefix() => !Config.God;
    }
}
