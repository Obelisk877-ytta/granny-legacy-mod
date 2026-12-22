using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;

namespace GrannyCheat;

public static class PatchGroups
{
    public static readonly string[] All = { "core", "eyes", "shoot", "god" };

    public static string FilePath =>
        Path.Combine(Path.GetDirectoryName(typeof(Main).Assembly.Location) ?? ".", "GrannyCheat_groups.txt");

    public static HashSet<string> Load()
    {
        try
        {
            if (!File.Exists(FilePath)) return new HashSet<string>(All);
            var text = File.ReadAllText(FilePath).ToLowerInvariant();
            var parts = text.Split(new[] { ',', ';', ' ', '\r', '\n', '\t' }, StringSplitOptions.RemoveEmptyEntries);
            if (parts.Length == 0 || parts.Contains("all")) return new HashSet<string>(All);
            if (parts.Contains("none")) return new HashSet<string>();
            return new HashSet<string>(parts.Where(p => All.Contains(p)));
        }
        catch
        {
            return new HashSet<string>(All);
        }
    }

    public static string GroupOf(string typeName)
    {
        if (typeName.StartsWith("Eyes", StringComparison.Ordinal)) return "eyes";
        if (typeName.StartsWith("ShootGun", StringComparison.Ordinal)) return "shoot";
        if (typeName.StartsWith("Death", StringComparison.Ordinal) ||
            typeName.StartsWith("Damage", StringComparison.Ordinal)) return "god";
        return "core";
    }
}
