# SubQ's Granny: Legacy Cheat Menu

Чит-меню для одиночной **Granny: Legacy** на MelonLoader 0.7.x (IL2CPP, .NET 6).

## Возможности

### Rage
- AIM (дробовики, арбалет)
- TRIGGER BOT
- KILL GRANNY / KILL GRANDPA

### Movement
- NOCLIP (WASD + Space/Ctrl, Shift = x2)
- FAST

### Misc
- INVISIBLE
- GODMODE
- INFINITE AMMO с отдельными тумблерами: **SH1**, **SH2**, **CB**
- TAC (замедление/ускорение времени, 0.1–3.0)

### SpeedRun
- THEME (Purple / Red / Blue / Green / Cyan / Yellow / Orange) — меняет тему GUI, HUD и оверлеев
- KEYSTROKES
- HUD / WATERMARK (SubQ, FPS, скорость)
- Кастомный прицел в стиле CS
- Скрытие стандартного прицела игры
- RUN TIMER OVERLAY — отдельный таймер рана, синхронизирован с таймером игры (перемещаемый)
- ESCAPE STATUS — статус выходов (дверь / машина / подвал / робот) (перемещаемый)
- ASPECT RATIO — растянуть экран под 4:3 (не детектится индикатором читов)

### End Screen
- Время рана (синхронизировано с таймером игры)
- SEED / PRESET, DIFFICULTY, ENEMIES, EXTRAS, GLITCHES, HOUSE VERSION
- Кнопки ЗАНОВО и ПРОДОЛЖИТЬ

### Visuals
- ESP (Granny / Grandpa / Spider Mom)
- TARGET ESP (духи вокруг цели под прицелом)
- CHAMS (подсветка врагов сквозь стены)
- CREAKY FLOORS — подсветка скрипучих полов (MODE: OFF / MARKERS / HITBOXES / BOTH)
- ITEM PARTICLES — партиклы при взаимодействии с предметом (TYPE: CIRCLE / SNOWFLAKE / STAR, SIZE, COUNT, COLOR)
- FULLBRIGHT
- NO FOG
- FOG COLOR (цвет тумана по теме)
- FOV CHANGER
- ZOOM (удержание Z)

### Дополнительно
- Вкладка **BINDS** — назначение клавиш на функции.
- Перемещаемый HUD активных биндов.
- Индикатор `Cheats: Active / off` — всегда виден, отключить нельзя.
- Экран окончания рана: время, сид/пресет, сложность, враги, Extras, Glitches, кнопки **ЗАНОВО** и **ПРОДОЛЖИТЬ**.
- Настройки сохраняются в `Mods/GrannyCheat.cfg`.

## Требования
- Granny: Legacy 1.9.2 (на других версиях не проверялось)
- MelonLoader 0.7.x для IL2CPP
- .NET 6 (для сборки)

## Установка
1. Установи MelonLoader 0.7.x в игру.
2. Скачай `GrannyCheat.dll` из раздела **Releases**.
3. Положи его в `<папка игры>/Mods`.
4. Запусти игру. Меню открывается на **F1**.

## Сборка из исходников
```bash
dotnet build -c Release /p:GameDir="D:\Games\Granny_Legacy CH"
```
Готовая DLL: `bin/Release/GrannyCheat.dll`.

Путь к игре также можно прописать в `GrannyCheat.csproj` в свойстве `GameDir`.

## Известные ограничения
- Только одиночная игра. Не используй в онлайне/мультиплеере.
- Мод может ломать сохранения или достижения — сделай бэкап.
- Некоторые функции завязаны на внутренние классы игры и могут перестать работать после её обновления.
- Индикатор читов знает только о функциях этого мода.

## Отказ от ответственности
Проект сделан для личного использования и обучения. Используй на свой риск.

## Лицензия
MIT
