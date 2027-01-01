#if !SETUP_TEST
#error This harness requires SETUP_TEST and a synthetic profile.
#endif
using System;
using System.Diagnostics;
using System.IO;
using System.Security.Cryptography;
using System.Text;

internal static class SetupTests
{
    static string Root = AppDomain.CurrentDomain.BaseDirectory;
    static string P(params string[] parts) { return Path.Combine(Root, Path.Combine(parts)); }
    static string Hash(byte[] data)
    {
        using (var h = SHA256.Create()) return BitConverter.ToString(h.ComputeHash(data)).Replace("-", "");
    }
    static string Digest(string path) { return Hash(File.ReadAllBytes(path)); }
    static void Check(bool ok, string message) { if (!ok) throw new Exception(message); }
    static void Blocked(SetupEngine setup, string action, string expected)
    {
        try { setup.Apply(action); }
        catch (IOException e) { if (e.Message.Contains(expected)) return; throw; }
        throw new Exception("Unexpected success: " + action);
    }
    static void Shortcut(string path, string args, string target = null)
    {
        // Test fixtures are always absolute, local, and never executed.
        target = target ?? Path.Combine(Environment.SystemDirectory, @"WindowsPowerShell\v1.0\powershell.exe");
        SetupShortcut.Create(path,target,args,Path.GetDirectoryName(target),"Existing shortcut");
    }

    [STAThread]
    static int Main()
    {
        try { Run(); return 0; }
        catch (Exception e) { Console.Error.WriteLine(e); return 1; }
    }

    static void Run()
    {
        SetupEngine.Chinese = false;
        string steam = P("Steam"), apps = P("Library A", "steamapps");
        string docs = P("Docs \u732b \ud55c\uae00"), local = P("Local \u00e9"), start = P("Startup \u732b");
        string profile = P(@"Steam\userdata\7\config\localconfig.vdf");
        string other = P(@"Steam\userdata\8\config\localconfig.vdf");
        string game = Path.Combine(apps, @"common\BongoCat"), data = Path.Combine(game, "BongoCat_Data");
        foreach (string dir in new[] { P(@"Steam\steamapps"),Path.GetDirectoryName(profile),
                 Path.GetDirectoryName(other),docs,local,start,data }) Directory.CreateDirectory(dir);
        File.WriteAllText(P(@"Steam\steamapps\libraryfolders.vdf"),
            "\"path\" \"" + P("Library A").Replace("\\","\\\\") + "\"\r\n");
        File.WriteAllText(Path.Combine(apps, "appmanifest_3419430.acf"),
            "\"appid\" \"3419430\"\n\"installdir\" \"BongoCat\"\n\"StateFlags\" \"4\"\n\"buildid\" \"91\"\n");
        File.WriteAllText(Path.Combine(game,"BongoCat.exe"), "Placeholder. Never run.");
        string scene = Path.Combine(data,"level0");
        File.Copy(P("original"),scene);
        File.Copy(P("globals"),Path.Combine(data,"globalgamemanagers.assets"));
        byte[] on = File.ReadAllBytes(scene);
        string offHash = Hash(on);
        foreach (int i in BongoCatLayout.Locate(on,File.ReadAllBytes(P("globals"))))
        {
            Check(on[i] == 0,"Supply the original unmodified scene.");
            on[i] = 1;
        }
        string vdf = "\"UserLocalConfigStore\"{ \"Software\"{ \"Valve\"{ \"Steam\"{ \"apps\"{\r\n" +
            "\"3419430\"\r\n{\r\n\t\"nested\" { \"LaunchOptions\" \"\u732b\" }\r\n}\r\n}}}}}\r\n";
        File.WriteAllText(profile,vdf,new UTF8Encoding(true));
        File.Copy(profile,other);
        string clean = Digest(profile);
        var setup = new SetupEngine(docs,local,start,steam,7);
        string installed = Path.Combine(setup.Home,"BongoCatHover.exe");
        string login = Path.Combine(start,"Bongo Cat (Steam).lnk");
        Blocked(setup,"login-on","Install this version");
        Blocked(new SetupEngine(docs,local,start,steam,0),"install","one Steam account");
        SteamOptions.Set(profile,"-existing",true);
        string conflict = Digest(profile);
        foreach (string action in new[] {"install","disable","restore"}) Blocked(setup,action,"Different launch options");
        Check(Digest(profile)==conflict && !Directory.Exists(setup.Home),"Conflict modified the installation.");
        setup.Apply("manual");
        Check(Digest(profile)==conflict && Digest(installed)==Digest(P("payload.exe")) &&
              File.ReadAllText(Path.Combine(setup.Home,"steamapps.path"))==apps && Digest(scene)==offHash,
              "Manual installation changed Steam settings or did not install the packaged launcher.");
        Console.WriteLine("PASS multiple accounts, conflicting options, manual installation and library discovery");

        Check(!File.Exists(login),"Sign-in must be opt-in.");
        setup.TestLoginProblem = "Cannot run as administrator";
        Blocked(setup,"login-on","administrator");
        setup.TestLoginProblem = "";
        Check(!File.Exists(login),"Failed preflight created a shortcut.");
        File.WriteAllText(installed,"old launcher");
        Blocked(setup,"login-on","Install this version");
        File.Copy(P("payload.exe"),installed,true);
        foreach(string previous in new[] { Path.Combine(setup.Home,"BongoCatLogin.exe"), P("other.exe"), installed })
        {
            Shortcut(login,"--login",previous);
            var previousLink = SetupShortcut.Read(login);
            Check(String.Equals(previousLink.TargetPath,previous,StringComparison.OrdinalIgnoreCase) &&
                  previousLink.Arguments=="--login" && previousLink.Description=="Existing shortcut",
                  "Existing Unicode fixture did not round-trip.");
            string saved = Digest(login);
            Blocked(setup,"login-on","Another sign-in");
            Blocked(setup,"login-off","Another sign-in");
            Check(Digest(login)==saved,"Existing sign-in shortcut altered.");
            File.Delete(login);
        }
        setup.Apply("login-on");
        string verified = Digest(login);
        var actual = SetupShortcut.Read(login);
        Check(String.Equals(actual.TargetPath,installed,StringComparison.OrdinalIgnoreCase) &&
              actual.Arguments=="--login" &&
              String.Equals(actual.WorkingDirectory,setup.Home,StringComparison.OrdinalIgnoreCase) &&
              (BitConverter.ToUInt32(File.ReadAllBytes(login),20) & 0x2000)==0,"Unexpected startup link.");
        setup.Apply("login-on");
        Check(Digest(login)==verified,"Re-enabling replaced the shortcut.");
        setup.Apply("login-off");
        setup.Apply("login-off");
        Check(!File.Exists(login) && Digest(profile)==conflict && Digest(other)==clean && Digest(scene)==offHash,
            "Sign-in changes must leave profiles and the game alone.");
        Console.WriteLine("PASS sign-in opt-in, Unicode shortcuts, conflicts, compatibility, ordinary permissions and independent removal");

        SteamOptions.Set(profile,"-existing",false);
        setup.Apply("install");
        string configured = Digest(profile);
        setup.Apply("install");
        Check(SteamOptions.Read(profile)==setup.Option && Digest(profile)==configured && Digest(scene)==offHash,
              "Expected an idempotent install and no changes to the scene before launch.");
        var info = new ProcessStartInfo(installed,"--enable") { UseShellExecute=false, CreateNoWindow=true };
        using (var child = Process.Start(info))
            Check(child.WaitForExit(15000) && child.ExitCode==0 && Digest(scene)==Hash(on),"Installed launcher failed.");
        setup.Apply("login-on");
        setup.Apply("disable");
        Check(!File.Exists(login) && Digest(profile)==clean && Digest(scene)==Hash(on),"Disable must remove sign-in and keep the enabled scene.");
        setup.Apply("install");
        setup.Apply("login-on");
        setup.Apply("restore");
        Check(!File.Exists(login) && Digest(profile)==clean && Digest(scene)==offHash &&
              Digest(Path.Combine(setup.Home,"Backups","91",offHash+".original"))==offHash,"Restore failed.");
        Console.WriteLine("PASS embedded launcher, repeat install, enable, disable and byte-exact restore");

        var upgrade = new SetupEngine(P("Upgrade"),local,start,steam,7);
        string old = Path.Combine(local,"BongoCatHover"), backup = Path.Combine(old,"Backups","90",offHash+".original");
        string flag = Path.Combine(old,"watch.enabled"), link = Path.Combine(start,"BongoCat Hover.lnk");
        Directory.CreateDirectory(Path.GetDirectoryName(backup));
        File.WriteAllText(flag,"BongoCat 3419430");
        File.WriteAllBytes(scene,on);
        File.WriteAllText(backup,"corrupt");
        Blocked(upgrade,"install","backup failed");
        File.Copy(P("original"),backup,true);
        Shortcut(link,"-NoProfile -File \"unrelated.ps1\"");
        Blocked(upgrade,"install","unrelated startup");
        Check(File.Exists(flag) && File.Exists(link) && Digest(profile)==clean,"Unrelated shortcut touched.");
        File.Delete(link);
        Shortcut(link,"-NoProfile -File \""+Path.Combine(old,"BongoCat-Hover.ps1")+"\" -Mode Watch");
        upgrade.Apply("install");
        Check(!File.Exists(flag) && !File.Exists(link) && Digest(backup)==offHash &&
            Digest(Path.Combine(upgrade.Home,"Backups","90",offHash+".original"))==offHash &&
            SteamOptions.Read(profile)==upgrade.Option,"v1 migration failed.");
        Shortcut(login,"--login",Path.Combine(setup.Home,"BongoCatLogin.exe"));
        string originalShortcut = Digest(login);
        string restored = upgrade.Apply("restore");
        Check(restored.Contains("Another sign-in") && Digest(login)==originalShortcut &&
            Digest(scene)==offHash && Digest(profile)==clean && Digest(other)==clean,"Migrated restore failed.");
        Console.WriteLine("PASS corrupt v1 backup, unrelated shortcut, v1 migration and exact cross-build restore");
    }
}
