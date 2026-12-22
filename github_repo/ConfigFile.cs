using System;
using System.Globalization;
using System.IO;
using System.Text;
using UnityEngine;

namespace GrannyCheat;

public static class ConfigFile
{
    private static string FilePath =>
        Path.Combine(Path.GetDirectoryName(typeof(Main).Assembly.Location) ?? ".", "GrannyCheat.cfg");

    public static void Load()
    {
        try
        {
            if (!File.Exists(FilePath)) return;
            foreach (var line in File.ReadAllLines(FilePath))
            {
                var i = line.IndexOf('=');
                if (i <= 0) continue;
                var k = line.Substring(0, i).Trim();
                var v = line.Substring(i + 1).Trim();
                switch (k)
                {
                    case "aim": Config.Aim = B(v); break;
                    case "trigger": Config.Trigger = B(v); break;
                    case "aimfov": Config.AimFov = F(v, Config.AimFov); break;
                    case "triggerdelay": Config.TriggerDelay = F(v, Config.TriggerDelay); break;
                    case "noclip": Config.Noclip = B(v); break;
                    case "noclipspeed": Config.NoclipSpeed = F(v, Config.NoclipSpeed); break;
                    case "fast": Config.Fast = B(v); break;
                    case "fastmult": Config.FastMultiplier = F(v, Config.FastMultiplier); break;
                    case "invisible": Config.Invisible = B(v); break;
                    case "god": Config.God = B(v); break;
                    case "ammo": Config.InfiniteAmmo = B(v); break;
                    case "ammo1": Config.AmmoShotgun1 = B(v); break;
                    case "ammodouble": Config.AmmoDoubleBarrel = B(v); break;
                    case "ammocross": Config.AmmoCrossbow = B(v); break;
                    case "tac": Config.Tac = B(v); break;
                    case "tacscale": Config.TacScale = F(v, Config.TacScale); break;
                    case "keys": Config.Keys = B(v); break;
                    case "hud": Config.Hud = B(v); break;
                    case "crosshair": Config.Crosshair = B(v); break;
                    case "crossdot": Config.CrossDot = B(v); break;
                    case "crosssize": Config.CrossSize = F(v, Config.CrossSize); break;
                    case "crossgap": Config.CrossGap = F(v, Config.CrossGap); break;
                    case "crossthick": Config.CrossThick = F(v, Config.CrossThick); break;
                    case "crosscolor": Config.CrossColor = Col(v, Config.CrossColor); break;
                    case "esp": Config.Esp = B(v); break;
                    case "targetesp": Config.TargetEsp = B(v); break;
                    case "chams": Config.Chams = B(v); break;
                    case "creaky": Config.CreakyFloors = B(v); break;
                    case "fullbright": Config.Fullbright = B(v); break;
                    case "nofog": Config.NoFog = B(v); break;
                    case "fovchanger": Config.FovChanger = B(v); break;
                    case "fov": Config.Fov = F(v, Config.Fov); break;
                    case "zoomhold": Config.ZoomHold = B(v); break;
                    case "zoomfov": Config.ZoomFov = F(v, Config.ZoomFov); break;
                    case "hidecross": Config.HideVanillaCrosshair = B(v); break;
                    case "bindhud": Config.BindHud = B(v); break;
                    case "bindhudx": Config.BindHudX = F(v, Config.BindHudX); break;
                    case "bindhudy": Config.BindHudY = F(v, Config.BindHudY); break;
                    default:
                        if (k.StartsWith("bind.", StringComparison.Ordinal) &&
                            Enum.TryParse<BindAction>(k.Substring(5), true, out var ba) &&
                            Enum.TryParse<KeyCode>(v, true, out var kc))
                            Binds.Keys[ba] = kc;
                        break;
                }
            }
            Main.Log?.Msg("[Cfg] loaded " + FilePath);
        }
        catch (Exception ex)
        {
            Main.Log?.Warning("[Cfg] load: " + ex.Message);
        }
    }

    public static void Save()
    {
        try
        {
            var sb = new StringBuilder();
            void L(string k, string v) => sb.AppendLine(k + "=" + v);

            L("aim", B(Config.Aim));
            L("trigger", B(Config.Trigger));
            L("aimfov", F(Config.AimFov));
            L("triggerdelay", F(Config.TriggerDelay));
            L("noclip", B(Config.Noclip));
            L("noclipspeed", F(Config.NoclipSpeed));
            L("fast", B(Config.Fast));
            L("fastmult", F(Config.FastMultiplier));
            L("invisible", B(Config.Invisible));
            L("god", B(Config.God));
            L("ammo", B(Config.InfiniteAmmo));
            L("ammo1", B(Config.AmmoShotgun1));
            L("ammodouble", B(Config.AmmoDoubleBarrel));
            L("ammocross", B(Config.AmmoCrossbow));
            L("tac", B(Config.Tac));
            L("tacscale", F(Config.TacScale));
            L("keys", B(Config.Keys));
            L("hud", B(Config.Hud));
            L("crosshair", B(Config.Crosshair));
            L("crossdot", B(Config.CrossDot));
            L("crosssize", F(Config.CrossSize));
            L("crossgap", F(Config.CrossGap));
            L("crossthick", F(Config.CrossThick));
            L("crosscolor", $"{F(Config.CrossColor.r)},{F(Config.CrossColor.g)},{F(Config.CrossColor.b)},{F(Config.CrossColor.a)}");
            L("esp", B(Config.Esp));
            L("targetesp", B(Config.TargetEsp));
            L("chams", B(Config.Chams));
            L("creaky", B(Config.CreakyFloors));
            L("fullbright", B(Config.Fullbright));
            L("nofog", B(Config.NoFog));
            L("fovchanger", B(Config.FovChanger));
            L("fov", F(Config.Fov));
            L("zoomhold", B(Config.ZoomHold));
            L("zoomfov", F(Config.ZoomFov));
            L("hidecross", B(Config.HideVanillaCrosshair));
            L("bindhud", B(Config.BindHud));
            L("bindhudx", F(Config.BindHudX));
            L("bindhudy", F(Config.BindHudY));
            foreach (var a in Binds.All)
            {
                var k = Binds.Get(a);
                if (k != KeyCode.None) L("bind." + a.ToString().ToLowerInvariant(), k.ToString());
            }

            File.WriteAllText(FilePath, sb.ToString());
        }
        catch (Exception ex)
        {
            Main.Log?.Warning("[Cfg] save: " + ex.Message);
        }
    }

    private static string B(bool v) => v ? "1" : "0";
    private static string F(float v) => v.ToString("0.###", CultureInfo.InvariantCulture);
    private static bool B(string v) => v == "1" || v.Equals("true", StringComparison.OrdinalIgnoreCase);
    private static float F(string v, float def) =>
        float.TryParse(v, NumberStyles.Float, CultureInfo.InvariantCulture, out var f) ? f : def;

    private static Color Col(string v, Color def)
    {
        var p = v.Split(',');
        if (p.Length < 4) return def;
        return new Color(F(p[0], def.r), F(p[1], def.g), F(p[2], def.b), F(p[3], def.a));
    }
}
