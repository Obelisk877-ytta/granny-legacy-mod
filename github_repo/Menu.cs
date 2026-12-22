using System;
using System.Collections.Generic;
using UnityEngine;

namespace GrannyCheat;

public sealed class Menu
{
    private static readonly Color CBg = new(0.035f, 0.040f, 0.060f, 0.985f);
    private static readonly Color CHeader = new(0.055f, 0.062f, 0.095f, 1f);
    private static readonly Color CSide = new(0.025f, 0.030f, 0.048f, 0.94f);
    private static readonly Color CRow = new(0.075f, 0.085f, 0.125f, 0.88f);
    private static readonly Color CRowHover = new(0.105f, 0.118f, 0.175f, 0.96f);
    private static readonly Color CAccent = new(0.56f, 0.36f, 1f, 1f);
    private static readonly Color CAccent2 = new(0.20f, 0.78f, 1f, 1f);
    private static readonly Color CText = new(0.92f, 0.94f, 1f, 1f);
    private static readonly Color CMuted = new(0.52f, 0.56f, 0.68f, 1f);
    private static readonly Color COff = new(0.20f, 0.22f, 0.30f, 1f);
    private static readonly Color CGood = new(0.35f, 1f, 0.62f, 1f);
    private static readonly Color CBad = new(1f, 0.30f, 0.42f, 1f);
    private static readonly Color COrange = new(1f, 0.62f, 0.20f, 1f);

    private readonly string[] _tabs = { "RAGE", "MOVEMENT", "MISC", "SPEEDRUN", "VISUALS", "BINDS" };
    private readonly string[] _tabSub = { "aim / trigger / kill", "fly / speed", "invisible / god / ammo", "keys / crosshair", "esp / target esp", "keybinds / hud" };

    private Rect _win = new(80f, 80f, 790f, 530f);
    private bool _posInit;
    private bool _dragging;
    private Vector2 _dragOff;
    private int _tab;
    private float _tabAnim;

    private GUIStyle _title;
    private GUIStyle _sub;
    private GUIStyle _tabStyle;
    private GUIStyle _label;
    private GUIStyle _small;
    private GUIStyle _value;
    private GUIStyle _btn;
    private bool _styles;

    private float _scroll;
    private float _maxScroll;
    private Rect _content;
    private float _cy;
    private int _hotSlider;

    private readonly Dictionary<string, float> _anim = new();
    private bool _cursorSaved;
    private CursorLockMode _prevLock;
    private bool _prevVisible;

    // -------------------------------------------------------------------- UI

    public void Toggle()
    {
        Config.MenuOpen = !Config.MenuOpen;
        if (Config.MenuOpen)
        {
            _prevLock = Cursor.lockState;
            _prevVisible = Cursor.visible;
            _cursorSaved = true;
            Cursor.lockState = CursorLockMode.None;
            Cursor.visible = true;
        }
        else
        {
            RestoreCursor();
        }
    }

    public void Close()
    {
        if (!Config.MenuOpen) return;
        Config.MenuOpen = false;
        RestoreCursor();
    }

    private void RestoreCursor()
    {
        if (!_cursorSaved) return;
        Cursor.lockState = _prevLock;
        Cursor.visible = _prevVisible;
        _cursorSaved = false;
    }

    public void OnGUI()
    {
        EnsureStyles();
        if (!_posInit)
        {
            _posInit = true;
            _win.x = (Screen.width - _win.width) * 0.5f;
            _win.y = (Screen.height - _win.height) * 0.5f;
        }

        if (RunInfo.EndScreen)
        {
            DrawEndScreen();
            return;
        }

        if (Event.current.type == EventType.Repaint)
        {
            DrawCheatIndicator();
            if (Config.Hud) DrawHud();
            if (Config.BindHud) DrawBindHud();
            if (Game.Cam != null && !Game.InMenu)
            {
                if (Config.Esp) DrawEsp();
                if (Config.TargetEsp) DrawTargetSpirits();
                if (Config.CreakyFloors) DrawCreakyFloors();
            }
            if (Config.Crosshair) DrawCrosshair();
            if (Config.Keys) DrawKeys();
        }

        if (Config.MenuOpen) DrawMenu();
    }

    private void EnsureStyles()
    {
        if (_styles) return;
        _styles = true;
        _title = new GUIStyle { fontSize = 23, fontStyle = FontStyle.Bold, alignment = TextAnchor.MiddleLeft };
        _sub = new GUIStyle { fontSize = 10, fontStyle = FontStyle.Bold, alignment = TextAnchor.MiddleLeft };
        _tabStyle = new GUIStyle { fontSize = 12, fontStyle = FontStyle.Bold, alignment = TextAnchor.MiddleLeft };
        _label = new GUIStyle { fontSize = 13, alignment = TextAnchor.MiddleLeft };
        _small = new GUIStyle { fontSize = 10, alignment = TextAnchor.MiddleLeft };
        _value = new GUIStyle { fontSize = 11, fontStyle = FontStyle.Bold, alignment = TextAnchor.MiddleRight };
        _btn = new GUIStyle { fontSize = 12, fontStyle = FontStyle.Bold, alignment = TextAnchor.MiddleCenter };
    }

    // ---------------------------------------------------------------- window

    private void DrawMenu()
    {
        var e = Event.current;
        _win.x = Mathf.Clamp(_win.x, 8f, Mathf.Max(8f, Screen.width - _win.width - 8f));
        _win.y = Mathf.Clamp(_win.y, 8f, Mathf.Max(8f, Screen.height - _win.height - 8f));

        // shadow + glow
        Draw.Round(new Rect(_win.x + 4f, _win.y + 8f, _win.width, _win.height), 15f, new Color(0f, 0f, 0f, 0.45f));
        Draw.Glow(_win, 14f, new Color(CAccent.r, CAccent.g, CAccent.b, 0.35f), 5, 4f);
        Draw.Panel(_win, 14f, CBg, new Color(CAccent.r, CAccent.g, CAccent.b, 0.30f), 1f);

        // header
        Draw.Gradient(new Rect(_win.x + 1f, _win.y + 1f, _win.width - 2f, 64f), CHeader,
            new Color(CHeader.r, CHeader.g, CHeader.b, 0f), false, 20);
        Draw.Fill(new Rect(_win.x + 1f, _win.y + 64f, _win.width - 2f, 1f), new Color(1f, 1f, 1f, 0.06f));
        Draw.Gradient(new Rect(_win.x + 1f, _win.y + 65f, _win.width - 2f, 2f),
            new Color(CAccent.r, CAccent.g, CAccent.b, 0.85f),
            new Color(CAccent2.r, CAccent2.g, CAccent2.b, 0.85f), true, 40);

        DrawTxt(new Rect(_win.x + 22f, _win.y + 10f, 300f, 30f), "GRANNY", _title, CText);
        DrawTxt(new Rect(_win.x + 118f, _win.y + 10f, 300f, 30f), "LEGACY", _title, CAccent2);
        DrawTxt(new Rect(_win.x + 24f, _win.y + 38f, 420f, 16f), "CHEAT MENU   //   F1 TO OPEN   //   DRAG HEADER", _sub, CMuted);

        DrawPill(new Rect(_win.xMax - 168f, _win.y + 15f, 64f, 20f), "v1.0", CAccent);
        DrawPill(new Rect(_win.xMax - 98f, _win.y + 15f, 78f, 20f), Config.AnyRage || Config.AnyMovement || Config.AnyMisc || Config.AnyVisual ? "ACTIVE" : "READY",
            Config.AnyRage || Config.AnyMovement || Config.AnyMisc || Config.AnyVisual ? CGood : CMuted);

        // dragging
        var header = new Rect(_win.x, _win.y, _win.width, 64f);
        if (e.type == EventType.MouseDown && e.button == 0 && header.Contains(e.mousePosition))
        {
            _dragging = true;
            _dragOff = e.mousePosition - _win.position;
            e.Use();
        }
        else if (_dragging && e.type == EventType.MouseDrag)
        {
            _win.position = e.mousePosition - _dragOff;
            e.Use();
        }
        else if (e.type == EventType.MouseUp)
        {
            _dragging = false;
        }

        // sidebar
        var side = new Rect(_win.x + 14f, _win.y + 78f, 160f, _win.height - 94f);
        Draw.Panel(side, 10f, CSide, new Color(1f, 1f, 1f, 0.05f), 1f);

        _tabAnim = Mathf.Lerp(_tabAnim, _tab, 1f - Mathf.Exp(-Time.unscaledDeltaTime * 16f));
        for (var i = 0; i < _tabs.Length; i++)
        {
            var r = new Rect(side.x + 9f, side.y + 10f + i * 46f, side.width - 18f, 38f);
            var hover = r.Contains(e.mousePosition);
            var active = _tab == i;
            var a = ActiveAmount("tab" + i, active);

            if (active || a > 0.01f)
            {
                Draw.Round(r, 8f, Color.Lerp(new Color(CAccent.r, CAccent.g, CAccent.b, 0f),
                    new Color(CAccent.r, CAccent.g, CAccent.b, 0.22f), a));
                Draw.Fill(new Rect(r.x, r.y + 7f, 3f, r.height - 14f), Color.Lerp(new Color(CAccent.r, CAccent.g, CAccent.b, 0f), CAccent2, a));
            }
            else if (hover)
            {
                Draw.Round(r, 8f, new Color(1f, 1f, 1f, 0.04f));
            }

            var badge = new Rect(r.x + 10f, r.y + 10f, 18f, 18f);
            Draw.Round(badge, 5f, active ? CAccent : new Color(0.14f, 0.15f, 0.21f, 1f));
            Txt(badge, (i + 1).ToString(), _small, active ? Color.white : CMuted, TextAnchor.MiddleCenter);

            Txt(new Rect(r.x + 36f, r.y + 2f, r.width - 40f, 20f), _tabs[i], _tabStyle, active ? CText : CMuted, TextAnchor.MiddleLeft);
            Txt(new Rect(r.x + 36f, r.y + 19f, r.width - 40f, 14f), _tabSub[i], _small,
                active ? new Color(CText.r, CText.g, CText.b, 0.55f) : new Color(CMuted.r, CMuted.g, CMuted.b, 0.55f), TextAnchor.MiddleLeft);

            if (e.type == EventType.MouseDown && e.button == 0 && r.Contains(e.mousePosition))
            {
                _tab = i;
                _scroll = 0f;
                e.Use();
            }
        }

        Txt(new Rect(side.x + 12f, side.yMax - 26f, side.width - 24f, 16f), "MELONLOADER  ·  IL2CPP", _small,
            new Color(CMuted.r, CMuted.g, CMuted.b, 0.6f), TextAnchor.MiddleLeft);

        // content
        _content = new Rect(_win.x + 186f, _win.y + 80f, _win.width - 202f, _win.height - 98f);

        var wheel = e.type == EventType.ScrollWheel && _content.Contains(e.mousePosition);
        if (wheel)
        {
            _scroll = Mathf.Clamp(_scroll + e.delta.y * 34f, 0f, Mathf.Max(0f, _maxScroll));
            e.Use();
        }

        var screenContent = _content;
        GUI.BeginGroup(screenContent);
        _content = new Rect(0f, 0f, screenContent.width, screenContent.height);
        _cy = -_scroll;

        switch (_tab)
        {
            case 0: DrawRage(); break;
            case 1: DrawMovement(); break;
            case 2: DrawMisc(); break;
            case 3: DrawSpeedrun(); break;
            case 4: DrawVisuals(); break;
            case 5: DrawBinds(); break;
        }

        var total = _cy + _scroll;
        GUI.EndGroup();
        _content = screenContent;

        _maxScroll = Mathf.Max(0f, total - _content.height + 10f);
        _scroll = Mathf.Clamp(_scroll, 0f, _maxScroll);

        if (_maxScroll > 1f)
        {
            var track = new Rect(_content.xMax - 3f, _content.y, 3f, _content.height);
            Draw.Round(track, 1.5f, new Color(1f, 1f, 1f, 0.06f));
            var h = Mathf.Clamp(_content.height * (_content.height / (total + 1f)), 24f, _content.height);
            var y = _content.y + (_content.height - h) * (_scroll / _maxScroll);
            Draw.Round(new Rect(track.x, y, track.width, h), 1.5f, new Color(CAccent.r, CAccent.g, CAccent.b, 0.75f));
        }
    }

    private void DrawPill(Rect r, string text, Color c)
    {
        Draw.Round(r, 6f, new Color(c.r, c.g, c.b, 0.14f));
        Draw.Round(new Rect(r.x + 5f, r.y + 7f, 6f, 6f), 3f, c);
        Txt(new Rect(r.x + 15f, r.y, r.width - 18f, r.height), text, _small, c, TextAnchor.MiddleLeft);
    }

    // ----------------------------------------------------------------- tabs

    private void DrawRage()
    {
        Section("AIMBOT", "projectile lock");
        Config.Aim = Toggle("AIMBOT", Config.Aim, "Дробовик · второй дробовик · арбалет");
        if (Config.Aim) Config.AimFov = Slider("AIM FOV", Config.AimFov, 30f, 600f, "0");

        Section("TRIGGERBOT", "auto fire");
        Config.Trigger = Toggle("TRIGGER BOT", Config.Trigger, "Стреляет, когда прицел на энтити");
        if (Config.Trigger) Config.TriggerDelay = Slider("TRIGGER DELAY", Config.TriggerDelay, 0.02f, 0.5f, "0.00");

        Section("INSTANT KILL", "enemy controller");
        if (Button("KILL GRANNY", CBad)) Features.Kill(EKind.Granny);
        if (Button("KILL GRANDPA", COrange)) Features.Kill(EKind.Grandpa);

        Info("ENEMIES TRACKED", Game.Enemies.Count.ToString());
    }

    private void DrawMovement()
    {
        Section("NOCLIP", "fly through walls");
        Config.Noclip = Toggle("NOCLIP", Config.Noclip, "WASD + Space / Ctrl, Shift x2");
        if (Config.Noclip) Config.NoclipSpeed = Slider("NOCLIP SPEED", Config.NoclipSpeed, 3f, 50f, "0");

        Section("FAST", "movement speed");
        Config.Fast = Toggle("FAST", Config.Fast, "Ускоренное перемещение");
        if (Config.Fast) Config.FastMultiplier = Slider("SPEED MULTIPLIER", Config.FastMultiplier, 1.2f, 10f, "0.0");

        Info("PLAYER CONTROLLER", Game.Mobile != null ? "MOBILE FPS" : "NOT FOUND");
    }

    private void DrawMisc()
    {
        Section("PRIVILEGES", "local player");
        Config.Invisible = Toggle("INVISIBLE", Config.Invisible, "Враги не видят вас");
        Config.God = Toggle("GODMODE", Config.God, "Блокирует смерть и урон");
        Config.InfiniteAmmo = Toggle("INFINITE AMMO", Config.InfiniteAmmo, "Патроны и заряд арбалета");
        if (Config.InfiniteAmmo)
        {
            Config.AmmoShotgun1 = Toggle("SH1 AMMO", Config.AmmoShotgun1, "Первый дробовик");
            Config.AmmoDoubleBarrel = Toggle("SH2 AMMO", Config.AmmoDoubleBarrel, "Двустволка (может ломать перезарядку)");
            Config.AmmoCrossbow = Toggle("CB AMMO", Config.AmmoCrossbow, "Заряд арбалета");
        }
        Config.Tac = Toggle("TAC", Config.Tac, "Замедление / ускорение времени");
        if (Config.Tac) Config.TacScale = Slider("TIME SCALE", Config.TacScale, 0.1f, 3f, "0.00");

        Info("PICK RAY", Game.Pick != null ? "FOUND" : "NOT FOUND");
        Info("PLAYER STATUS", Game.Status != null ? "FOUND" : "NOT FOUND");
    }

    private void DrawSpeedrun()
    {
        Section("INPUT OVERLAY", "speedrun");
        Config.Keys = Toggle("KEYSTROKES", Config.Keys, "Показывает нажатые клавиши");
        Config.Hud = Toggle("HUD / WATERMARK", Config.Hud, "SubQ · FPS · скорость");

        Section("CROSSHAIR", "cs style");
        Config.Crosshair = Toggle("CUSTOM CROSSHAIR", Config.Crosshair, "Заменить стандартный прицел");
        Config.HideVanillaCrosshair = Toggle("HIDE GAME CROSSHAIR", Config.HideVanillaCrosshair, "Убирает стандартный прицел игры");
        if (Config.Crosshair)
        {
            Config.CrossSize = Slider("SIZE", Config.CrossSize, 2f, 30f, "0");
            Config.CrossGap = Slider("GAP", Config.CrossGap, 0f, 24f, "0");
            Config.CrossThick = Slider("THICKNESS", Config.CrossThick, 1f, 6f, "0.0");
            Config.CrossDot = Toggle("CENTER DOT", Config.CrossDot, "Точка в центре");
            ColorRow();
        }
    }

    private void DrawVisuals()
    {
        Section("ESP", "entities");
        Config.Esp = Toggle("ESP", Config.Esp, "Granny / Grandpa / Spider Mom");
        Config.TargetEsp = Toggle("TARGET ESP", Config.TargetEsp, "Духи вокруг цели под прицелом");
        Config.Chams = Toggle("CHAMS", Config.Chams, "Подсветка врагов сквозь стены");
        Config.CreakyFloors = Toggle("CREAKY FLOORS", Config.CreakyFloors, "Подсветка скрипучих полов");

        Section("LIGHTING", "render settings");
        Config.Fullbright = Toggle("FULLBRIGHT", Config.Fullbright, "Максимальная яркость сцены");
        Config.NoFog = Toggle("NO FOG", Config.NoFog, "Убирает туман");

        Section("CAMERA", "field of view");
        Config.FovChanger = Toggle("FOV CHANGER", Config.FovChanger, "Свой угол обзора");
        if (Config.FovChanger) Config.Fov = Slider("FOV", Config.Fov, 40f, 120f, "0");
        Config.ZoomHold = Toggle("ZOOM (HOLD Z)", Config.ZoomHold, "Приближение по клавише Z");
        if (Config.ZoomHold) Config.ZoomFov = Slider("ZOOM FOV", Config.ZoomFov, 10f, 60f, "0");

        Info("ENTITIES", Game.Enemies.Count.ToString());
        Info("CAMERA", Game.Cam != null ? "OK" : "NOT FOUND");
    }

    private void DrawBinds()
    {
        Section("KEYBINDS", "click row, then press key");
        foreach (var a in Binds.All) BindRow(a);

        Section("HUD", "movable overlay");
        Config.BindHud = Toggle("BINDS HUD", Config.BindHud, "Показывает активные бинды");
        if (Button("RESET HUD POSITION", CAccent2))
        {
            Config.BindHudX = 18f;
            Config.BindHudY = 118f;
            ConfigFile.Save();
        }
        Info("HINT", "LMB drag the binds panel");
        Info("HINT 2", "Backspace = clear bind");
    }

    private void BindRow(BindAction a)
    {
        var e = Event.current;
        var r = Row(34f);
        var hover = r.Contains(e.mousePosition);
        var listening = Binds.Listening == a;

        Draw.Round(r, 8f, listening ? new Color(CAccent.r, CAccent.g, CAccent.b, 0.22f)
            : hover ? CRowHover : CRow);
        Txt(new Rect(r.x + 13f, r.y, r.width - 145f, r.height), Binds.Label(a), _label, CText);

        var k = Binds.Get(a);
        var kr = new Rect(r.xMax - 116f, r.y + 7f, 100f, 20f);
        Draw.Round(kr, 5f, listening ? CAccent : new Color(0.15f, 0.16f, 0.23f, 1f));
        Txt(kr, listening ? "PRESS KEY" : k == KeyCode.None ? "NONE" : k.ToString(), _small,
            listening ? Color.white : k == KeyCode.None ? new Color(CMuted.r, CMuted.g, CMuted.b, 0.6f) : CAccent2,
            TextAnchor.MiddleCenter);

        if (e.type == EventType.MouseDown && e.button == 0 && r.Contains(e.mousePosition))
        {
            Binds.Listening = a;
            e.Use();
        }

        if (!listening || e.type != EventType.KeyDown) return;
        var kc = e.keyCode;
        if (kc == KeyCode.Escape) Binds.Listening = null;
        else if (kc == KeyCode.Backspace) { Binds.Set(a, KeyCode.None); Binds.Listening = null; }
        else if (kc != KeyCode.F1) { Binds.Set(a, kc); Binds.Listening = null; }
        e.Use();
    }

    private bool _bindDrag;
    private Vector2 _bindDragOff;

    private void DrawBindHud()
    {
        var active = new List<BindAction>();
        foreach (var a in Binds.All)
            if (Binds.Get(a) != KeyCode.None && Binds.IsOn(a)) active.Add(a);

        if (active.Count == 0 && !Config.MenuOpen) return;

        var rows = Mathf.Max(1, active.Count);
        var r = new Rect(Config.BindHudX, Config.BindHudY, 214f, 30f + rows * 19f);
        r.x = Mathf.Clamp(r.x, 0f, Mathf.Max(0f, Screen.width - r.width));
        r.y = Mathf.Clamp(r.y, 0f, Mathf.Max(0f, Screen.height - r.height));
        Config.BindHudX = r.x;
        Config.BindHudY = r.y;

        Draw.Glow(r, 8f, new Color(CAccent.r, CAccent.g, CAccent.b, 0.16f), 3, 2f);
        Draw.Panel(r, 8f, new Color(0.025f, 0.03f, 0.045f, 0.84f),
            new Color(CAccent.r, CAccent.g, CAccent.b, 0.32f));
        Draw.Gradient(new Rect(r.x + 1f, r.y + 1f, r.width - 2f, 2f),
            new Color(CAccent.r, CAccent.g, CAccent.b, 0.9f),
            new Color(CAccent2.r, CAccent2.g, CAccent2.b, 0.9f), true, 24);

        Txt(new Rect(r.x + 10f, r.y + 6f, r.width - 40f, 16f), "ACTIVE BINDS", _small, CMuted);
        for (var i = 0; i < 3; i++)
            Draw.Round(new Rect(r.xMax - 24f + i * 5f, r.y + 12f, 3f, 3f), 1.5f, CMuted);

        if (active.Count == 0)
        {
            Txt(new Rect(r.x + 10f, r.y + 25f, r.width - 20f, 16f), "NO ACTIVE BINDS", _small,
                new Color(CMuted.r, CMuted.g, CMuted.b, 0.5f));
        }
        else
        {
            for (var i = 0; i < active.Count; i++)
            {
                var a = active[i];
                var y = r.y + 26f + i * 19f;
                Draw.Round(new Rect(r.x + 10f, y + 6f, 5f, 5f), 2.5f, CAccent2);
                Txt(new Rect(r.x + 22f, y, r.width - 90f, 18f), Binds.Label(a), _small, CText);
                var kr = new Rect(r.xMax - 58f, y + 1f, 46f, 15f);
                Draw.Round(kr, 4f, new Color(0.14f, 0.15f, 0.21f, 1f));
                Txt(kr, Binds.Get(a).ToString(), _small, CAccent2, TextAnchor.MiddleCenter);
            }
        }

        if (!Config.MenuOpen) return;
        var e = Event.current;
        var head = new Rect(r.x, r.y, r.width, 24f);
        if (e.type == EventType.MouseDown && e.button == 0 && head.Contains(e.mousePosition))
        {
            _bindDrag = true;
            _bindDragOff = e.mousePosition - r.position;
            e.Use();
        }
        else if (_bindDrag && e.type == EventType.MouseDrag)
        {
            Config.BindHudX = e.mousePosition.x - _bindDragOff.x;
            Config.BindHudY = e.mousePosition.y - _bindDragOff.y;
            e.Use();
        }
        else if (_bindDrag && e.type == EventType.MouseUp)
        {
            _bindDrag = false;
            ConfigFile.Save();
        }
    }

    // --------------------------------------------------------------- widgets

    private Rect Row(float h)
    {
        var r = new Rect(_content.x, _cy, _content.width, h);
        _cy += h + 5f;
        return r;
    }

    private void Section(string title, string hint)
    {
        var r = Row(26f);
        Draw.Fill(new Rect(r.x, r.y + 6f, 3f, r.height - 12f), CAccent);
        Txt(new Rect(r.x + 10f, r.y, 300f, r.height), title, _sub, CText, TextAnchor.MiddleLeft);
        Txt(new Rect(r.xMax - 220f, r.y, 220f, r.height), hint.ToUpperInvariant(), _small,
            new Color(CMuted.r, CMuted.g, CMuted.b, 0.65f), TextAnchor.MiddleRight);
        _cy += 2f;
    }

    private bool Toggle(string label, bool v, string hint)
    {
        var e = Event.current;
        var r = Row(string.IsNullOrEmpty(hint) ? 38f : 46f);
        var hover = r.Contains(e.mousePosition);
        var a = ActiveAmount("tog" + label, v);

        Draw.Round(r, 8f, hover ? CRowHover : CRow);
        Draw.Fill(new Rect(r.x, r.y + 8f, 2.5f, r.height - 16f),
            Color.Lerp(new Color(CAccent.r, CAccent.g, CAccent.b, 0.15f), CAccent2, a));

        Txt(new Rect(r.x + 13f, r.y + (string.IsNullOrEmpty(hint) ? 0f : 3f), r.width - 90f, 20f), label, _label, CText);
        if (!string.IsNullOrEmpty(hint))
            Txt(new Rect(r.x + 13f, r.y + 21f, r.width - 90f, 16f), hint, _small,
                new Color(CMuted.r, CMuted.g, CMuted.b, 0.75f));

        var track = new Rect(r.xMax - 54f, r.y + (r.height - 18f) * 0.5f, 40f, 18f);
        Draw.Round(track, 9f, Color.Lerp(COff, new Color(CAccent.r, CAccent.g, CAccent.b, 0.9f), a));
        var knobX = Mathf.Lerp(track.x + 2f, track.xMax - 16f, a);
        Draw.Round(new Rect(knobX, track.y + 2f, 14f, 14f), 7f, Color.Lerp(new Color(0.75f, 0.78f, 0.9f), Color.white, a));

        if (e.type == EventType.MouseDown && e.button == 0 && r.Contains(e.mousePosition))
        {
            v = !v;
            e.Use();
        }
        return v;
    }

    private float Slider(string label, float v, float min, float max, string fmt)
    {
        var e = Event.current;
        var r = Row(48f);
        var id = GUIUtility.GetControlID(FocusType.Passive);
        Draw.Round(r, 8f, CRow);

        Txt(new Rect(r.x + 13f, r.y + 4f, r.width - 100f, 20f), label, _label, CText);
        Txt(new Rect(r.xMax - 82f, r.y + 4f, 68f, 20f), v.ToString(fmt), _value, CAccent2);

        var track = new Rect(r.x + 13f, r.y + 33f, r.width - 26f, 4f);
        var hit = new Rect(track.x, track.y - 10f, track.width, 22f);

        if (e.type == EventType.MouseDown && e.button == 0 && hit.Contains(e.mousePosition))
        {
            _hotSlider = id;
            v = SliderValue(e.mousePosition.x, track, min, max);
            e.Use();
        }
        else if (_hotSlider == id && e.type == EventType.MouseDrag)
        {
            v = SliderValue(e.mousePosition.x, track, min, max);
            e.Use();
        }
        else if (_hotSlider == id && e.type == EventType.MouseUp)
        {
            _hotSlider = 0;
            e.Use();
        }

        var t = Mathf.InverseLerp(min, max, v);
        Draw.Round(track, 2f, COff);
        Draw.Gradient(new Rect(track.x, track.y, track.width * t, track.height), CAccent, CAccent2, true, 18);
        Draw.Round(new Rect(track.x + track.width * t - 5f, track.y - 4f, 10f, 12f), 3f, Color.white);
        return v;
    }

    private static float SliderValue(float x, Rect track, float min, float max)
        => Mathf.Lerp(min, max, Mathf.Clamp01((x - track.x) / track.width));

    private bool Button(string label, Color c)
    {
        var e = Event.current;
        var r = Row(38f);
        var hover = r.Contains(e.mousePosition);
        var a = ActiveAmount("btn" + label, hover);

        Draw.Round(r, 8f, new Color(c.r, c.g, c.b, Mathf.Lerp(0.16f, 0.34f, a)));
        Draw.Round(new Rect(r.x, r.y, 3f, r.height), 1.5f, c);
        Draw.RoundOutline(r, 8f, new Color(c.r, c.g, c.b, Mathf.Lerp(0.35f, 0.9f, a)));
        Txt(r, label, _btn, Color.Lerp(CText, Color.white, a), TextAnchor.MiddleCenter);

        if (e.type == EventType.MouseDown && e.button == 0 && r.Contains(e.mousePosition))
        {
            e.Use();
            return true;
        }
        return false;
    }

    private void ColorRow()
    {
        var e = Event.current;
        var r = Row(42f);
        Draw.Round(r, 8f, CRow);
        Txt(new Rect(r.x + 13f, r.y, 100f, r.height), "COLOR", _label, CText);

        Color[] palette =
        {
            new(0.35f, 1f, 0.55f), new(1f, 0.20f, 0.28f), new(0.20f, 0.85f, 1f),
            new(1f, 0.92f, 0.18f), new(1f, 0.32f, 0.95f), new(0.95f, 0.95f, 1f),
        };
        for (var i = 0; i < palette.Length; i++)
        {
            var c = palette[i];
            var rr = new Rect(r.xMax - 12f - (palette.Length - i) * 30f, r.y + 10f, 24f, 22f);
            Draw.Round(rr, 5f, c);
            if (Config.CrossColor == c)
                Draw.RoundOutline(new Rect(rr.x - 2f, rr.y - 2f, rr.width + 4f, rr.height + 4f), 6f, Color.white);
            if (e.type == EventType.MouseDown && e.button == 0 && rr.Contains(e.mousePosition))
            {
                Config.CrossColor = c;
                e.Use();
            }
        }
    }

    private void Info(string label, string value)
    {
        var r = Row(30f);
        Draw.Round(r, 7f, new Color(1f, 1f, 1f, 0.035f));
        Txt(new Rect(r.x + 12f, r.y, r.width - 120f, r.height), label, _small, CMuted);
        Txt(new Rect(r.xMax - 180f, r.y, 168f, r.height), value, _small, CAccent2, TextAnchor.MiddleRight);
    }

    private float ActiveAmount(string key, bool on)
    {
        _anim.TryGetValue(key, out var a);
        a = Mathf.MoveTowards(a, on ? 1f : 0f, Time.unscaledDeltaTime * 10f);
        _anim[key] = a;
        return a;
    }

    // ---------------------------------------------------------------- overlay

    private void DrawEsp()
    {
        foreach (var en in Game.Enemies)
        {
            if (en.T == null || !Game.ScreenRect(en, out var r)) continue;
            var c = Game.KindColor(en.Kind);
            var l = Mathf.Clamp(Mathf.Min(r.width, r.height) * 0.22f, 10f, 30f);

            // glow
            Corner(r.x, r.y, l, 1, 1, new Color(c.r, c.g, c.b, 0.16f), 4f);
            Corner(r.xMax, r.y, l, -1, 1, new Color(c.r, c.g, c.b, 0.16f), 4f);
            Corner(r.x, r.yMax, l, 1, -1, new Color(c.r, c.g, c.b, 0.16f), 4f);
            Corner(r.xMax, r.yMax, l, -1, -1, new Color(c.r, c.g, c.b, 0.16f), 4f);

            Corner(r.x, r.y, l, 1, 1, c, 2f);
            Corner(r.xMax, r.y, l, -1, 1, c, 2f);
            Corner(r.x, r.yMax, l, 1, -1, c, 2f);
            Corner(r.xMax, r.yMax, l, -1, -1, c, 2f);

            var dist = Vector3.Distance(Game.Cam.transform.position, en.T.position);
            var label = Game.KindName(en.Kind) + "  " + dist.ToString("0") + "m";
            var lr = new Rect(r.center.x - 90f, r.y - 22f, 180f, 18f);
            Draw.Round(new Rect(lr.center.x - 46f, lr.y, 92f, 16f), 4f, new Color(0f, 0f, 0f, 0.45f));
            Txt(lr, label, _small, c, TextAnchor.MiddleCenter, true);
        }
    }

    private void Corner(float x, float y, float len, int dx, int dy, Color c, float t)
    {
        Draw.Fill(new Rect(dx > 0 ? x : x - len, dy > 0 ? y : y - t, len, t), c);
        Draw.Fill(new Rect(dx > 0 ? x : x - t, dy > 0 ? y : y - len, t, len), c);
    }

    private void DrawTargetSpirits()
    {
        var target = Game.TargetUnderCrosshair() ?? Game.TargetOnScreen();
        if (target == null || target.T == null) return;
        if (!Game.ScreenRect(target, out var r)) return;

        var time = Time.time;
        var cx = r.center.x;
        var cy = r.center.y;
        var baseColor = Game.KindColor(target.Kind);

        // soft pulse ring
        for (var i = 0; i < 28; i++)
        {
            var ang = time * 0.9f + i * (Mathf.PI * 2f / 28f);
            var rad = r.width * 0.62f + 12f + Mathf.Sin(time * 2.2f + i) * 5f;
            var px = cx + Mathf.Cos(ang) * rad;
            var py = cy + Mathf.Sin(ang) * rad * 0.55f;
            var s = 5f + Mathf.Sin(time * 3f + i) * 2f;
            Draw.Fill(new Rect(px - s * 0.5f, py - s * 0.5f, s, s),
                new Color(baseColor.r, baseColor.g, baseColor.b, 0.35f));
        }

        var arms = 10;
        for (var i = 0; i < arms; i++)
        {
            for (var j = 0; j < 6; j++)
            {
                var t = time * 1.6f - j * 0.10f;
                var ang = t + i * (Mathf.PI * 2f / arms);
                var radius = r.width * 0.55f + 18f + Mathf.Sin(t * 1.7f + i) * 10f;
                var px = cx + Mathf.Cos(ang) * radius;
                var py = cy + Mathf.Sin(t * 1.3f + i) * r.height * 0.40f + Mathf.Sin(ang) * radius * 0.14f;
                var size = (24f - j * 3.2f);
                var hue = (time * 0.10f + i / (float)arms) % 1f;
                var c = Color.HSVToRGB(hue, 0.55f, 1f);
                c.a = (1f - j / 6f) * 0.8f;
                Draw.Sprite(new Rect(px - size * 0.5f, py - size * 0.5f, size, size), Draw.Circle, c);
            }
        }
    }

    private void DrawEndScreen()
    {
        Draw.Fill(new Rect(0f, 0f, Screen.width, Screen.height), new Color(0f, 0f, 0f, 0.72f));

        const float w = 500f;
        const float h = 380f;
        var r = new Rect((Screen.width - w) * 0.5f, (Screen.height - h) * 0.5f, w, h);
        Draw.Glow(r, 12f, new Color(CAccent.r, CAccent.g, CAccent.b, 0.35f), 5, 4f);
        Draw.Panel(r, 12f, new Color(0.03f, 0.035f, 0.055f, 0.97f),
            new Color(CAccent.r, CAccent.g, CAccent.b, 0.55f));
        Draw.Gradient(new Rect(r.x + 1f, r.y + 1f, r.width - 2f, 2f), CAccent, CAccent2, true, 32);

        Txt(new Rect(r.x + 24f, r.y + 18f, r.width - 48f, 34f), "RUN COMPLETE", _title, CText);
        Txt(new Rect(r.x + 25f, r.y + 50f, r.width - 48f, 18f), "ПОБЕГ ЗАВЕРШЁН", _small, CMuted);
        Txt(new Rect(r.x + 24f, r.y + 78f, r.width - 48f, 48f), RunInfo.TimeText, _title, CAccent2);

        EndRow(new Rect(r.x + 24f, r.y + 138f, r.width - 48f, 20f), "SEED / PRESET", RunInfo.SeedText);
        EndRow(new Rect(r.x + 24f, r.y + 164f, r.width - 48f, 20f), "DIFFICULTY", RunInfo.DifficultyText);
        EndRow(new Rect(r.x + 24f, r.y + 190f, r.width - 48f, 20f), "ENEMIES", RunInfo.EnemiesText);
        EndRow(new Rect(r.x + 24f, r.y + 216f, r.width - 48f, 20f), "EXTRAS", RunInfo.ExtrasText);
        EndRow(new Rect(r.x + 24f, r.y + 242f, r.width - 48f, 20f), "GLITCHES", RunInfo.GlitchesText);

        var bw = (r.width - 60f) * 0.5f;
        if (EndButton(new Rect(r.x + 24f, r.yMax - 62f, bw, 40f), "ЗАНОВО", CAccent))
            RunInfo.Restart();
        if (EndButton(new Rect(r.x + 36f + bw, r.yMax - 62f, bw, 40f), "ПРОДОЛЖИТЬ", CAccent2))
            RunInfo.Continue();

        DrawCheatIndicator();
    }

    private void EndRow(Rect r, string label, string value)
    {
        Txt(new Rect(r.x, r.y, 120f, r.height), label, _small, CMuted);
        Txt(new Rect(r.x + 120f, r.y, r.width - 120f, r.height), value, _small, CText, TextAnchor.MiddleRight);
    }

    private bool EndButton(Rect r, string label, Color c)
    {
        var e = Event.current;
        var hover = r.Contains(e.mousePosition);
        var a = ActiveAmount("end" + label, hover);
        Draw.Round(r, 8f, new Color(c.r, c.g, c.b, Mathf.Lerp(0.18f, 0.38f, a)));
        Draw.RoundOutline(r, 8f, new Color(c.r, c.g, c.b, Mathf.Lerp(0.45f, 1f, a)));
        Txt(r, label, _btn, Color.Lerp(CText, Color.white, a), TextAnchor.MiddleCenter);
        if (e.type != EventType.MouseDown || e.button != 0 || !r.Contains(e.mousePosition)) return false;
        e.Use();
        return true;
    }

    private void DrawCheatIndicator()
    {
        var active = Config.AnyCheat;
        const float w = 154f;
        var r = new Rect((Screen.width - w) * 0.5f, 18f, w, 26f);
        if (active) Draw.Glow(r, 7f, new Color(CBad.r, CBad.g, CBad.b, 0.28f), 3, 2f);
        Draw.Panel(r, 7f, new Color(0.02f, 0.025f, 0.04f, 0.88f),
            active ? new Color(CBad.r, CBad.g, CBad.b, 0.65f) : new Color(CGood.r, CGood.g, CGood.b, 0.35f));

        var pulse = 0.6f + 0.4f * Mathf.Sin(Time.unscaledTime * 5f);
        Draw.Round(new Rect(r.x + 9f, r.y + 10f, 6f, 6f), 3f,
            active ? new Color(CBad.r, CBad.g, CBad.b, pulse) : new Color(CGood.r, CGood.g, CGood.b, 0.8f));
        Txt(new Rect(r.x + 21f, r.y, r.width - 26f, r.height),
            active ? "Cheats: Active" : "Cheats: off",
            _label, active ? CBad : CGood, TextAnchor.MiddleLeft);
    }

    private void DrawCreakyFloors()
    {
        if (Game.Cam == null) return;
        var time = Time.unscaledTime;
        foreach (var t in Game.Creaky)
        {
            if (t == null) continue;
            var sp = Game.Cam.WorldToScreenPoint(t.position + Vector3.up * 0.05f);
            if (sp.z <= 0f) continue;
            var x = sp.x;
            var y = Screen.height - sp.y;
            if (x < -40f || x > Screen.width + 40f || y < -40f || y > Screen.height + 40f) continue;

            var pulse = 0.75f + 0.25f * Mathf.Sin(time * 4f);
            var c = new Color(1f, 0.82f, 0.25f, pulse);
            const float s = 9f;
            Draw.Round(new Rect(x - s * 0.5f - 2f, y - s * 0.5f - 2f, s + 4f, s + 4f), 4f, new Color(0f, 0f, 0f, 0.75f));
            Draw.Round(new Rect(x - s * 0.5f, y - s * 0.5f, s, s), 2f, c);

            var dist = Vector3.Distance(Game.Cam.transform.position, t.position);
            Txt(new Rect(x + 9f, y - 8f, 90f, 16f), "CREAK " + dist.ToString("0") + "m", _small, c,
                TextAnchor.MiddleLeft, true);
        }
    }

    private float _hudFps;
    private float _hudSpeed;
    private Vector3 _lastPlayerPos;
    private bool _hasLastPos;

    private void DrawHud()
    {
        var udt = Time.unscaledDeltaTime;
        if (udt > 0.0001f)
        {
            var inst = 1f / udt;
            _hudFps = _hudFps <= 0f ? inst : Mathf.Lerp(_hudFps, inst, 0.08f);
        }

        var pt = Game.PlayerTransform;
        if (pt != null)
        {
            var pos = pt.position;
            if (_hasLastPos)
            {
                var gdt = Mathf.Max(0.0001f, Time.deltaTime);
                var sp = Vector3.Distance(pos, _lastPlayerPos) / gdt;
                if (sp < 100f) _hudSpeed = Mathf.Lerp(_hudSpeed, sp, 0.2f);
            }
            _lastPlayerPos = pos;
            _hasLastPos = true;
        }
        else
        {
            _hasLastPos = false;
            _hudSpeed = 0f;
        }

        var r = new Rect(18f, 18f, 238f, 88f);
        Draw.Glow(r, 10f, new Color(CAccent.r, CAccent.g, CAccent.b, 0.22f), 3, 2f);
        Draw.Panel(r, 10f, new Color(0.025f, 0.03f, 0.045f, 0.86f),
            new Color(CAccent.r, CAccent.g, CAccent.b, 0.38f));
        Draw.Gradient(new Rect(r.x + 1f, r.y + 1f, r.width - 2f, 2f),
            new Color(CAccent.r, CAccent.g, CAccent.b, 0.9f),
            new Color(CAccent2.r, CAccent2.g, CAccent2.b, 0.9f), true, 24);

        var logo = new Rect(r.x + 12f, r.y + 14f, 30f, 30f);
        Draw.Round(logo, 8f, CAccent);
        Txt(logo, "S", _title, Color.white, TextAnchor.MiddleCenter);

        Txt(new Rect(r.x + 50f, r.y + 8f, 160f, 26f), "SubQ", _title, CText);
        Txt(new Rect(r.x + 51f, r.y + 31f, 180f, 14f), "GRANNY LEGACY  //  CHEAT", _small,
            new Color(CMuted.r, CMuted.g, CMuted.b, 0.8f));

        Draw.Fill(new Rect(r.x + 12f, r.y + 50f, r.width - 24f, 1f), new Color(1f, 1f, 1f, 0.07f));

        var fpsColor = _hudFps >= 55f ? CGood : _hudFps >= 30f ? new Color(1f, 0.85f, 0.3f) : CBad;
        Txt(new Rect(r.x + 12f, r.y + 55f, 100f, 16f), "FPS", _small, CMuted);
        Txt(new Rect(r.x + 12f, r.y + 68f, 100f, 18f), _hudFps.ToString("0"), _value, fpsColor, TextAnchor.MiddleLeft);
        Txt(new Rect(r.x + 120f, r.y + 55f, 106f, 16f), "SPEED", _small, CMuted, TextAnchor.MiddleRight);
        Txt(new Rect(r.x + 120f, r.y + 68f, 106f, 18f), _hudSpeed.ToString("0.0") + " m/s", _value, CAccent2, TextAnchor.MiddleRight);
    }

    private void DrawCrosshair()
    {
        float cx = Screen.width * 0.5f;
        float cy = Screen.height * 0.5f;
        var s = Config.CrossSize;
        var g = Config.CrossGap;
        var t = Config.CrossThick;
        var col = Config.CrossColor;

        Rect[] lines =
        {
            new(cx - g - s, cy - t * 0.5f, s, t),
            new(cx + g, cy - t * 0.5f, s, t),
            new(cx - t * 0.5f, cy - g - s, t, s),
            new(cx - t * 0.5f, cy + g, t, s),
        };

        foreach (var l in lines)
            Draw.Fill(new Rect(l.x - 1f, l.y - 1f, l.width + 2f, l.height + 2f), new Color(0f, 0f, 0f, 0.85f));
        foreach (var l in lines)
            Draw.Fill(l, col);

        if (Config.CrossDot)
        {
            Draw.Fill(new Rect(cx - t * 0.5f - 1f, cy - t * 0.5f - 1f, t + 2f, t + 2f), new Color(0f, 0f, 0f, 0.85f));
            Draw.Fill(new Rect(cx - t * 0.5f, cy - t * 0.5f, t, t), col);
        }
    }

    private void DrawKeys()
    {
        const float x = 26f;
        var y = Screen.height - 170f;
        const float k = 42f;
        const float gap = 6f;

        Keycap("W", Input.GetKey(KeyCode.W), new Rect(x + k + gap, y, k, k));
        Keycap("A", Input.GetKey(KeyCode.A), new Rect(x, y + k + gap, k, k));
        Keycap("S", Input.GetKey(KeyCode.S), new Rect(x + k + gap, y + k + gap, k, k));
        Keycap("D", Input.GetKey(KeyCode.D), new Rect(x + (k + gap) * 2f, y + k + gap, k, k));

        Keycap("SHIFT", Input.GetKey(KeyCode.LeftShift), new Rect(x, y + (k + gap) * 2f, 68f, 30f));
        Keycap("CTRL", Input.GetKey(KeyCode.LeftControl), new Rect(x + 74f, y + (k + gap) * 2f, 56f, 30f));
        Keycap("SPACE", Input.GetKey(KeyCode.Space), new Rect(x + 136f, y + (k + gap) * 2f, 72f, 30f));

        Keycap("LMB", Input.GetMouseButton(0), new Rect(x + (k + gap) * 3f + 10f, y + k + gap, 52f, k));
        Keycap("RMB", Input.GetMouseButton(1), new Rect(x + (k + gap) * 3f + 68f, y + k + gap, 52f, k));
    }

    private void Keycap(string label, bool down, Rect r)
    {
        var a = ActiveAmount("key" + label, down);
        Draw.Round(r, 6f, Color.Lerp(new Color(0.06f, 0.07f, 0.10f, 0.82f),
            new Color(CAccent.r, CAccent.g, CAccent.b, 0.95f), a));
        Draw.RoundOutline(r, 6f, Color.Lerp(new Color(1f, 1f, 1f, 0.13f), Color.white, a));
        Txt(r, label, _btn, Color.Lerp(new Color(CText.r, CText.g, CText.b, 0.75f), Color.white, a), TextAnchor.MiddleCenter);
    }

    // ------------------------------------------------------------------ text

    private void Txt(Rect r, string s, GUIStyle st, Color c, TextAnchor align = TextAnchor.MiddleLeft, bool shadow = false)
    {
        if (Event.current == null || Event.current.type != EventType.Repaint) return;
        var old = st.alignment;
        st.alignment = align;
        if (shadow)
        {
            st.normal.textColor = new Color(0f, 0f, 0f, 0.85f);
            GUI.Label(new Rect(r.x + 1f, r.y + 1f, r.width, r.height), s, st);
        }
        st.normal.textColor = c;
        GUI.Label(r, s, st);
        st.alignment = old;
    }

    private static void DrawTxt(Rect r, string s, GUIStyle st, Color c)
    {
        if (Event.current == null || Event.current.type != EventType.Repaint) return;
        GUI.Label(r, s, WithColor(st, c));
    }

    private static GUIStyle WithColor(GUIStyle st, Color c)
    {
        st.normal.textColor = c;
        return st;
    }
}
