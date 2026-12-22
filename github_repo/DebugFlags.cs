using System;
using System.IO;

namespace GrannyCheat;

public static class DebugFlags
{
    public static bool Tick = true;
    public static bool Late = true;
    public static bool Gui = true;
    public static bool NoFeatures;
    public static bool VerboseScan;
    public static bool NoScan;
    public static bool WeaponLog;
    public static bool ShotLog;

    public static void Load()
    {
        try
        {
            var path = PatchGroups.FilePath;
            if (!File.Exists(path)) return;
            var text = File.ReadAllText(path).ToLowerInvariant();
            if (text.Contains("notick")) Tick = false;
            if (text.Contains("nolate")) Late = false;
            if (text.Contains("nogui")) Gui = false;
            if (text.Contains("nofeatures")) NoFeatures = true;
            if (text.Contains("verbosescan")) VerboseScan = true;
            if (text.Contains("noscan")) NoScan = true;
            if (text.Contains("weaponlog")) WeaponLog = true;
            if (text.Contains("shotlog")) ShotLog = true;
        }
        catch { }
    }
}
