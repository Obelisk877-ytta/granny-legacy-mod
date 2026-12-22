using System;
using Il2Cpp;
using UnityEngine;
using UnityEngine.SceneManagement;

namespace GrannyCheat;

public static class RunInfo
{
    public static bool EndScreen;
    public static bool Active;
    public static int Seed;
    public static bool RandomSeed;

    private static float _start;
    private static float _end;
    private static float _gameTime = -1f;

    private static string _menuDiff = "?";
    private static int _menuPreset;
    private static bool _menuGranny, _menuSpider, _menuRobot, _menuSlendrina;
    private static bool _menuExtras, _menuGlitches;
    private static float _menuGrandpa;

    private static string _runDiff = "?";
    private static int _runPreset;
    private static bool _runGranny, _runSpider, _runRobot, _runSlendrina;
    private static bool _runExtras, _runGlitches;
    private static float _runGrandpa;

    public static void OnMenuTick(MainMenu m)
    {
        if (m == null) return;
        try
        {
            _menuDiff = m.Diff_Text != null
                ? m.Diff_Text.text
                : Mathf.RoundToInt(m.Difficulty != null ? m.Difficulty.value : 0f).ToString();
            _menuPreset = m.PresetS != null ? Mathf.RoundToInt(m.PresetS.value) : 0;
            _menuGranny = m.Granny != null && m.Granny.isOn;
            _menuSpider = m.Spider != null && m.Spider.isOn;
            _menuRobot = m.Robot != null && m.Robot.isOn;
            _menuSlendrina = m.Slendrina != null && m.Slendrina.isOn;
            _menuExtras = m.Extras != null && m.Extras.isOn;
            _menuGlitches = m.Glitches != null && m.Glitches.isOn;
            _menuGrandpa = m.Grandpa != null ? m.Grandpa.value : 0f;
        }
        catch { }
    }

    public static void BeginRun()
    {
        _start = Time.realtimeSinceStartup;
        _end = 0f;
        _gameTime = -1f;
        Active = true;
        EndScreen = false;
        Seed = 0;
        RandomSeed = false;

        _runDiff = _menuDiff;
        _runPreset = _menuPreset;
        _runGranny = _menuGranny;
        _runSpider = _menuSpider;
        _runRobot = _menuRobot;
        _runSlendrina = _menuSlendrina;
        _runExtras = _menuExtras;
        _runGlitches = _menuGlitches;
        _runGrandpa = _menuGrandpa;
    }

    public static void Finish()
    {
        if (!Active) return;
        Active = false;
        _end = Time.realtimeSinceStartup;
        try
        {
            if (Game.Status != null && Game.Status.TimerCurrentRun > 0.01f)
                _gameTime = Game.Status.TimerCurrentRun;
        }
        catch { }
        EndScreen = true;
        try { Time.timeScale = 0f; } catch { }
    }

    public static void HideEnd()
    {
        EndScreen = false;
        try { Time.timeScale = 1f; } catch { }
    }

    public static void OnSceneLoaded(string scene)
    {
        HideEnd();
        if (scene == "Scene") BeginRun();
        else Active = false;
    }

    public static string TimeText
    {
        get
        {
            var t = _gameTime >= 0f ? _gameTime : (_end > 0f ? _end : Time.realtimeSinceStartup) - _start;
            if (t < 0f) t = 0f;
            var ts = TimeSpan.FromSeconds(t);
            return ts.TotalHours >= 1d ? ts.ToString(@"h\:mm\:ss\.fff") : ts.ToString(@"mm\:ss\.fff");
        }
    }

    public static string DifficultyText => string.IsNullOrEmpty(_runDiff) ? "?" : _runDiff;

    public static string SeedText => RandomSeed ? "Seed " + Seed : "Preset " + _runPreset;

    public static string EnemiesText
    {
        get
        {
            static string O(bool v) => v ? "ON" : "OFF";
            var s = "Granny " + O(_runGranny) + "   Grandpa " + O(_runGrandpa > 0.01f) + "   Slendrina " + O(_runSlendrina) + "   Spider " + O(_runSpider);
            if (_runRobot) s += "   Robot ON";
            return s;
        }
    }

    public static string ExtrasText => _runExtras ? "ON" : "OFF";

    public static string GlitchesText => _runGlitches ? "ON" : "OFF";

    public static void Restart()
    {
        HideEnd();
        try
        {
            if (Game.PausedRef != null) Game.PausedRef.RestartP();
            else SceneManager.LoadScene("Scene");
        }
        catch
        {
            try { SceneManager.LoadScene("Scene"); } catch { }
        }
    }

    public static void Continue()
    {
        HideEnd();
        try
        {
            if (Game.PausedRef != null) Game.PausedRef.GoToMainMenu();
            else SceneManager.LoadScene("Menu");
        }
        catch
        {
            try { SceneManager.LoadScene("Menu"); } catch { }
        }
    }
}
