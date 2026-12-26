#if !MSIX || !TESTING || !SETUP_TEST
#error This harness requires the isolated MSIX test build.
#endif
using System;
using System.IO;
using System.Linq;
using System.Security.Cryptography;
using System.Text;

internal static class StoreIdentity
{
    public const string Title = "Hover Transparency Helper";
}

internal static class Integration
{
    static string root;
    static string P(string path) { return Path.Combine(root, path); }
    static string Digest(byte[] bytes)
    {
        using (var sha = SHA256.Create()) return BitConverter.ToString(sha.ComputeHash(bytes)).Replace("-", "");
    }
    static string Digest(string path) { return Digest(File.ReadAllBytes(path)); }
    static void Assert(bool ok, string error) { if (!ok) throw new Exception(error); }
    static void Refuse(Action action, string reason)
    {
        try { action(); }
        catch (InvalidDataException) { return; }
        catch (InvalidOperationException) { return; }
        catch (IOException) { return; }
        throw new Exception("Expected refusal: " + reason);
    }
    static void Build(string path, int id, int state, int target)
    {
        File.WriteAllText(path, "\"AppState\"\r\n{\r\n\"appid\" \"3419430\"\r\n\"installdir\" \"BongoCat\"\r\n" +
            "\"StateFlags\" \"" + state + "\"\r\n\"buildid\" \"" + id + "\"\r\n\"TargetBuildID\" \"" + target + "\"\r\n}\r\n");
    }

    [STAThread]
    static int Main(string[] args)
    {
        try
        {
            root = Path.GetFullPath(args[0]);
            Assert(Path.GetFileName(root).StartsWith("msix-test-", StringComparison.Ordinal) &&
                String.Equals(P(@"Docs\BongoCatHover"), AppDomain.CurrentDomain.BaseDirectory.TrimEnd('\\'),
                    StringComparison.OrdinalIgnoreCase), "Expected the isolated integration folder.");
            Run();
            return 0;
        }
        catch (Exception ex) { Console.Error.WriteLine(ex); return 1; }
    }

    static void Run()
    {
        SetupEngine.Chinese = false;
        string docs = P("Docs"), local = P("Local \u732b"), startup = P("Startup"), steam = P("Steam");
        string alias = Path.Combine(local, @"Microsoft\WindowsApps\HoverTransparencyHelper.exe");
        string apps = P(@"Steam Library\steamapps"), game = Path.Combine(apps, @"common\BongoCat");
        string data = Path.Combine(game, "BongoCat_Data"), scene = Path.Combine(data, "level0");
        string globals = Path.Combine(data, "globalgamemanagers.assets"), exe = Path.Combine(game, "BongoCat.exe");
        string manifest = Path.Combine(apps, "appmanifest_3419430.acf");
        string profile = P(@"Steam\userdata\7\config\localconfig.vdf");
        string other = P(@"Steam\userdata\8\config\localconfig.vdf");
        foreach (string folder in new[] { P(@"Steam\steamapps"), Path.GetDirectoryName(profile),
            Path.GetDirectoryName(other), Path.GetDirectoryName(alias), startup, data })
            Directory.CreateDirectory(folder);
        File.WriteAllText(P(@"Steam\steamapps\libraryfolders.vdf"),
            "\"path\" \"" + P("Steam Library").Replace("\\", "\\\\") + "\"\r\n");
        Build(manifest, 91, 4, 91);
        File.WriteAllText(exe, "Fake game. Never executed.");
        File.Copy(P("original"), scene);
        File.Copy(P("globals"), globals);
        byte[] off = File.ReadAllBytes(scene), on = (byte[])off.Clone();
        int[] offsets = BongoCatLayout.Locate(off, File.ReadAllBytes(globals));
        Assert(offsets.Length == 2 && offsets[0] != offsets[1] && offsets.All(i => off[i] == 0),
            "Supply the original scene with hover disabled.");
        foreach (int offset in offsets) on[offset] = 1;
        string stock = Digest(off), enabled = Digest(on);

        const string vdf = "\"UserLocalConfigStore\"{ \"Software\"{ \"Valve\"{ \"Steam\"{ \"apps\"{\r\n" +
            "\"70\" { \"LaunchOptions\" \"-novid\" }\r\n// unrelated settings\r\n" +
            "\"3419430\"\r\n{\r\n\t\"nested\" { \"LaunchOptions\" \"\u732b\" }\r\n}\r\n}}}}}\r\n";
        File.WriteAllText(profile, vdf, new UTF8Encoding(true));
        File.Copy(profile, other);
        string clean = Digest(profile);
        var absent = new SetupEngine(docs, local, startup, P("Missing Steam"), 7);
        var ambiguous = new SetupEngine(docs, local, startup, steam, 0);
        var setup = new SetupEngine(docs, local, startup, steam, 7);
        Refuse(() => absent.Library(), "missing Steam");
        Refuse(() => absent.Configure(true), "missing Steam setup");
        Assert(!absent.IsConfigured() && !setup.IsConfigured(), "Unexpected initial configuration.");
        Assert(setup.Library() == apps, "Library discovery failed.");
        Refuse(() => setup.Configure(true), "missing alias");
        File.WriteAllText(alias, "Simulated package alias. Never executed.");
        Assert(setup.Option == "\"" + alias + "\" --steam %command%", "Unexpected Steam launch option.");
        Refuse(() => ambiguous.Configure(true), "ambiguous account");
        Assert(Digest(profile) == clean && Digest(other) == clean, "A rejected operation changed a Steam account.");

        string oldOption = "\"" + Path.Combine(setup.Home, "BongoCatHover.exe") + "\" --steam %command%";
        foreach (string option in new[] { "-existing", oldOption }) {
            SteamOptions.Set(profile, option, true);
            string before = Digest(profile);
            Refuse(() => setup.Configure(true), "existing launch option");
            Refuse(() => setup.Configure(false), "removing someone else's launch option");
            Assert(Digest(profile) == before, "Existing launch option changed.");
            SteamOptions.Set(profile, option, false);
        }
        setup.Configure(true);
        string configured = Digest(profile);
        Assert(setup.IsConfigured() && SteamOptions.Read(profile) == setup.Option && File.ReadAllText(profile).Contains("\"-novid\""),
            "Wrong alias or lost another game's launch option.");
        Refuse(() => ambiguous.Configure(false), "ambiguous account on removal");
        setup.Configure(true);
        Assert(Digest(profile) == configured && Digest(other) == clean && Digest(scene) == stock, "Setup was not idempotent.");
        File.Delete(alias);
        setup.Configure(false);
        Assert(!setup.IsConfigured() && Digest(profile) == clean, "Could not remove an option with a missing alias.");
        File.WriteAllText(alias, "Simulated package alias. Never executed.");
        setup.Configure(true);
        File.Delete(exe);
        setup.Configure(false);
        setup.Configure(false);
        Refuse(() => setup.Configure(true), "game uninstalled");
        Assert(Digest(profile) == clean && Digest(other) == clean, "Steam profiles did not round-trip byte for byte.");
        File.WriteAllText(exe, "Fake game. Never executed.");
        Console.WriteLine("PASS library, profiles, VDF isolation, conflicts, alias, repeated setup and removal without game or alias");

        Func<string, string> check = mode => Launcher.StoreCheck(setup, mode);
        string store = Path.Combine(setup.Home, "Backups");
        string legacy = Path.Combine(store, "90", stock + ".original");
        Refuse(() => check("--steam"), "invalid management operation");
        Assert(!String.IsNullOrWhiteSpace(check("--status")) && Digest(scene) == stock && !Directory.Exists(store),
            "Status changed the scene or created a backup.");
        File.WriteAllBytes(scene, on);
        Refuse(() => check("--restore"), "missing backup");
        Directory.CreateDirectory(Path.GetDirectoryName(legacy));
        File.WriteAllText(legacy, "damaged");
        Refuse(() => check("--restore"), "corrupt backup");
        Assert(Digest(scene) == enabled, "An unverified restore modified the scene.");
        File.WriteAllBytes(legacy, off);
        check("--restore");
        Assert(Digest(scene) == stock && Digest(legacy) == stock, "Could not use a verified legacy backup.");
        Console.WriteLine("PASS read-only status, missing/corrupt backup guards and shared Documents backup restore");

        foreach (int id in new[] { 91, 91, 92 }) {
            Build(manifest, id, 4, id);
            File.WriteAllBytes(scene, off); // Simulate file verification, then a new Steam build.
            check("--enable");
            string backup = Path.Combine(store, id.ToString(), stock + ".original");
            Assert(Digest(scene) == enabled && Digest(backup) == stock, "Expected two changed flags and a verified original.");
            DateTime stamp = File.GetLastWriteTimeUtc(scene);
            check("--enable");
            Assert(Digest(scene) == enabled && File.GetLastWriteTimeUtc(scene) == stamp, "Repeat enable rewrote the scene.");
        }
        check("--restore");
        Assert(Digest(scene) == stock && Digest(legacy) == stock, "Restore did not retain the original bytes.");
        Console.WriteLine("PASS exact two-flag repair, Steam overwrite, new build, per-build backups, idempotence and restore");

        Build(manifest, 92, 1024, 93);
        Refuse(() => check("--enable"), "update in progress");
        Build(manifest, 92, 4, 93);
        Refuse(() => check("--enable"), "pending update");
        Build(manifest, 92, 4, 92);
        File.WriteAllText(Path.Combine(setup.Home, "simulated-running.flag"), "test");
        Refuse(() => check("--enable"), "game running");
        File.Delete(Path.Combine(setup.Home, "simulated-running.flag"));
        Assert(Digest(scene) == stock, "A blocked check changed the scene.");
        byte[] unknown = (byte[])off.Clone();
        unknown[offsets[1]] = 1;
        File.WriteAllBytes(scene, unknown);
        Refuse(() => check("--enable"), "unknown layout");
        Assert(Digest(scene) == Digest(unknown) && Digest(globals) == Digest(P("globals")) &&
            Digest(profile) == clean && Digest(other) == clean, "Unrelated files changed.");
        Console.WriteLine("PASS update, running game and unknown layout protections");
    }
}
