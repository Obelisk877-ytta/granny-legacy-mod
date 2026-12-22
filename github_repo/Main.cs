using System;
using MelonLoader;
using UnityEngine;

[assembly: MelonInfo(typeof(GrannyCheat.Main), "Granny Cheat", "1.2.1", "SubQ")]
[assembly: MelonGame(null, null)]

namespace GrannyCheat;

public class Main : MelonMod
{
    public static MelonLogger.Instance Log;
    private Menu _menu;

    public override void OnInitializeMelon()
    {
        Log = LoggerInstance;
        ConfigFile.Load();
        _menu = new Menu();
        DebugFlags.Load();
        try
        {
            var ok = 0;
            var fail = 0;
            var skip = 0;
            var groups = PatchGroups.Load();
            Log.Msg("Patch groups: " + (groups.Count == 0 ? "none" : string.Join(",", groups)));
            foreach (var t in typeof(Patches).GetNestedTypes(System.Reflection.BindingFlags.Public | System.Reflection.BindingFlags.NonPublic))
            {
                var group = PatchGroups.GroupOf(t.Name);
                if (!groups.Contains(group))
                {
                    skip++;
                    continue;
                }
                try
                {
                    HarmonyInstance.PatchAll(t);
                    ok++;
                }
                catch (Exception ex)
                {
                    fail++;
                    Log.Warning($"Patch {t.Name} failed: {ex.Message}");
                }
            }
            Log.Msg($"Harmony patches applied: {ok} ok, {fail} failed, {skip} skipped.");
        }
        catch (Exception ex)
        {
            Log.Error("Patch error: " + ex);
        }
        Log.Msg("Granny Cheat loaded. F1 - menu.");
    }

    public override void OnUpdate()
    {
        if (RunInfo.EndScreen)
        {
            Cursor.lockState = CursorLockMode.None;
            Cursor.visible = true;
            if (DebugFlags.Tick) Features.Tick();
            return;
        }

        if (Binds.Listening.HasValue)
        {
            if (Input.GetKeyDown(KeyCode.Escape)) Binds.Listening = null;
        }
        else if (Input.GetKeyDown(KeyCode.F1))
        {
            _menu.Toggle();
        }

        if (Config.MenuOpen && Input.GetKeyDown(KeyCode.Escape)) _menu.Close();
        if (!Config.MenuOpen) Binds.HandleInput();

        if (Config.MenuOpen)
        {
            Cursor.lockState = CursorLockMode.None;
            Cursor.visible = true;
            if (Time.time > _nextCfgSave)
            {
                _nextCfgSave = Time.time + 3f;
                ConfigFile.Save();
            }
        }
        if (DebugFlags.Tick) Features.Tick();
    }

    private static float _nextCfgSave;

    public override void OnApplicationQuit()
    {
        ConfigFile.Save();
    }

    public override void OnLateUpdate()
    {
        if (RunInfo.EndScreen) return;
        if (DebugFlags.Late) Features.OnLateUpdate();
    }

    public override void OnGUI()
    {
        if (!DebugFlags.Gui) return;
        try { _menu?.OnGUI(); }
        catch (Exception ex) { Log?.Error("GUI error: " + ex); }
    }

    public override void OnSceneWasLoaded(int buildIndex, string sceneName)
    {
        if (sceneName != "Menu")
        {
            _menu?.Close();
            Config.Noclip = false;
            Config.Tac = false;
        }
        Game.ResetScene();
        Features.OnSceneReset();
        RunInfo.OnSceneLoaded(sceneName);
    }
}
