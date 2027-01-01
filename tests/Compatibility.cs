using System;
using System.IO;

internal static class CompatibilityTests
{
    static int Main(string[] args)
    {
        foreach (string value in new[] { "RUNASADMIN", "~ DISABLEDXMAXIMIZEDWINDOWEDMODE RUNASADMIN", "  runasadmin\tWIN8RTM" })
            if (!LoginCompatibility.RequiresAdmin(value)) return 1;
        foreach (string value in new[] { null, "", "~ DISABLEDXMAXIMIZEDWINDOWEDMODE", "NOTRUNASADMIN", "RUNASADMIN_EXTRA" })
            if (LoginCompatibility.RequiresAdmin(value)) return 2;
        string game = Path.Combine(args[0], "BongoCat.exe");
        if (LoginCompatibility.Problem(game, false) == "") return 3;
        File.WriteAllText(game, "This is a test file. It is never launched.");
        if (LoginCompatibility.Problem(game, true) != "") return 4;
        Console.WriteLine("PASS administrator token parsing and read-only checks on the fixture path.");
        return 0;
    }
}
