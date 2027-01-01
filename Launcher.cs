// Windows .NET Framework 4.x. Runs only at launch or on an explicit management command.
using System;
using System.Diagnostics;
using System.IO;
using System.Security.Cryptography;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading;
using System.Windows.Forms;

#if !MSIX && !STANDALONE
[assembly: System.Reflection.AssemblyTitle("Bongo Cat Hover Launcher")]
[assembly: System.Reflection.AssemblyProduct("Bongo Cat Hover")]
[assembly: System.Reflection.AssemblyDescription("Check the local hover setting before launching Bongo Cat from Steam")]
[assembly: System.Reflection.AssemblyVersion("2.4.0.0")]
[assembly: System.Reflection.AssemblyFileVersion("2.4.0.0")]
#endif

internal static partial class Launcher
{
#if (MSIX || STANDALONE) && !TESTING
    static readonly string Home = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.MyDocuments), "BongoCatHover");
#else
    static readonly string Home = AppDomain.CurrentDomain.BaseDirectory;
#endif
    static readonly string Store = Path.Combine(Home, "Backups");
    static string manifest, level, globals, game;

    static void Check(bool ok, string why)
    {
        if (!ok) throw new InvalidDataException(why);
    }
    static bool IsGameOpen()
    {
#if TESTING
        return File.Exists(Path.Combine(Home, "simulated-running.flag"));
#else
        var matches = Process.GetProcessesByName("BongoCat");
        foreach (var p in matches) p.Dispose();
        return matches.Length != 0;
#endif
    }
    static string Hash(byte[] bytes)
    {
        using (var sha = SHA256.Create())
            return BitConverter.ToString(sha.ComputeHash(bytes)).Replace("-", "");
    }
    static byte[] Read(string path)
    {
        var f = new FileInfo(path);
        Check(f.Exists && f.Length > 0 && f.Length <= 67108864 &&
              (f.Attributes & FileAttributes.ReparsePoint) == 0, "Missing or unexpected " + f.Name);
        return File.ReadAllBytes(path);
    }
    static string Field(string vdf, string key, bool optional = false)
    {
        var rows = Regex.Matches(vdf, "(?im)^[ \\t]*\"" + key + "\"[ \\t]+\"([^\"]*)\"[ \\t]*\\r?$");
        if (optional && rows.Count == 0) return "";
        Check(rows.Count == 1, "Missing or ambiguous Steam field: " + key);
        return rows[0].Groups[1].Value;
    }
    static string Build()
    {
        var vdf = Encoding.UTF8.GetString(Read(manifest)).TrimStart('\uFEFF');
        string id = Field(vdf, "buildid"), target = Field(vdf, "TargetBuildID", true);
        Check(Field(vdf, "appid") == "3419430" && Field(vdf, "installdir") == "BongoCat" &&
              Regex.IsMatch(id, "^[0-9]{1,16}$"), "Unexpected Steam manifest");
        Check(Field(vdf, "StateFlags") == "4" && (target == "" || target == "0" || target == id),
              "Steam has not finished updating");
        return id;
    }
    static void Backup(byte[] original, string build, string hash)
    {
        string dir = Path.Combine(Store, build);
        Directory.CreateDirectory(dir);
        foreach (string pathPart in new[] {Home, Store, dir})
            Check((File.GetAttributes(pathPart) & FileAttributes.ReparsePoint) == 0, "Unexpected link in backup path");
        string path = Path.Combine(dir, hash + ".original");
        if (!File.Exists(path))
        {
            string tmp = Path.Combine(dir, Guid.NewGuid().ToString("N") + ".tmp");
            try
            {
                using (var fs = new FileStream(tmp, FileMode.CreateNew, FileAccess.Write, FileShare.None))
                {
                    fs.Write(original, 0, original.Length);
                    fs.Flush(true);
                }
                Check(Hash(Read(tmp)) == hash, "Backup write failed");
                File.Move(tmp, path);
            }
            finally { if (File.Exists(tmp)) File.Delete(tmp); }
        }
        Check(Hash(Read(path)) == hash, "Backup verification failed");
    }
    static bool HasOriginal(string hash)
    {
        if (!Directory.Exists(Store)) return false;
        foreach (string dir in Directory.GetDirectories(Store))
        {
            if (!Regex.IsMatch(Path.GetFileName(dir), "^[0-9]{1,16}$")) continue;
            if ((File.GetAttributes(dir) & FileAttributes.ReparsePoint) != 0) continue;
            string backup = Path.Combine(dir, hash + ".original");
            if (File.Exists(backup) && Hash(Read(backup)) == hash) return true;
        }
        return false;
    }
    static void Replace(byte[] next, string before, string after, string build, string globalHash)
    {
        string tmp = level + "." + Guid.NewGuid().ToString("N") + ".tmp";
        string old = tmp + ".previous";
        try
        {
            File.WriteAllBytes(tmp, next);
            Check(Hash(Read(tmp)) == after && Hash(Read(globals)) == globalHash &&
                  Hash(Read(level)) == before && Build() == build && !IsGameOpen(),
                  "State changed during check");
            File.Replace(tmp, level, old);
            if (Hash(Read(old)) != before || Hash(Read(level)) != after)
            {
                if (Hash(Read(level)) == after)
                    File.Replace(old, level, tmp);
                throw new IOException("File changed during replacement. Check your Steam installation.");
            }
            File.Delete(old);
        }
        finally { if (File.Exists(tmp)) File.Delete(tmp); }
    }
    static string RunCheck(string mode)
    {
        if (mode != "--status") Check(!IsGameOpen(), "BongoCat is already running");
        string build = Build();
        byte[] scene = Read(level), g = Read(globals);
        int[] pos = BongoCatLayout.Locate(scene, g);
        string before = Hash(scene);
        bool enabled = scene[pos[0]] == 1;
        string prefix = "Steam " + build + " | ";
        if (mode == "--status" || enabled == (mode != "--restore"))
            return prefix + (enabled ? "ON" : "OFF") + " | unchanged | " + before;
        byte[] next = (byte[])scene.Clone();
        next[pos[0]] = next[pos[1]] = (byte)(enabled ? 0 : 1);
        int[] confirm = BongoCatLayout.Locate(next, g);
        Check(pos[0] == confirm[0] && pos[1] == confirm[1], "Layout validation failed");
        string after = Hash(next);
        if (enabled) Check(HasOriginal(after), "No exact original backup for this scene");
        else Backup(scene, build, before);
        Replace(next, before, after, build, Hash(g));
        return prefix + (enabled ? "OFF | restored" : "ON | repaired") + " | " + after;
    }

    // Windows CommandLineToArgvW quoting. Never pass game arguments through a shell.
    internal static string Quote(string value)
    {
        var result = new StringBuilder("\"");
        int slashes = 0;
        foreach (char c in value)
        {
            if (c == '\\') { ++slashes; continue; }
            result.Append('\\', c == '"' ? slashes * 2 + 1 : slashes);
            result.Append(c);
            slashes = 0;
        }
        return result.Append('\\', slashes * 2).Append('"').ToString();
    }
    static void Log(string msg)
    {
#if MSIX && !TESTING
        try {
            Directory.CreateDirectory(Home);
            string path = Path.Combine(Home, "store-status.txt");
            if ((File.GetAttributes(Home) & FileAttributes.ReparsePoint) != 0 ||
                (File.Exists(path) && (File.GetAttributes(path) & FileAttributes.ReparsePoint) != 0)) return;
            File.WriteAllText(path, DateTime.Now.ToString("s") + " | MSIX | " + msg + Environment.NewLine, Encoding.UTF8);
        }
#else
        try { File.WriteAllText(Path.Combine(Home, "status.txt"), DateTime.Now.ToString("s") +
              " | v2.4 | " + msg + Environment.NewLine, Encoding.UTF8); }
#endif
        catch (IOException) { }
        catch (UnauthorizedAccessException) { }
    }
    static void SetPaths(string apps)
    {
        Check(Regex.IsMatch(apps, @"^[a-zA-Z]:[\\/]"), "Invalid Steam library path");
        apps = Path.GetFullPath(apps);
        manifest = Path.Combine(apps, "appmanifest_3419430.acf");
        string dir = Path.Combine(apps, "common", "BongoCat");
        game = Path.Combine(dir, "BongoCat.exe");
        level = Path.Combine(dir, "BongoCat_Data", "level0");
        globals = Path.Combine(dir, "BongoCat_Data", "globalgamemanagers.assets");
    }
    static bool SteamReady()
    {
#if TESTING
        return File.Exists(Path.Combine(Home, "simulated-steam.flag"));
#else
        string client = Microsoft.Win32.Registry.GetValue(
            @"HKEY_CURRENT_USER\Software\Valve\Steam", "SteamExe", null) as string;
        if (String.IsNullOrEmpty(client)) return false;
        client = Path.GetFullPath(client);
        int session;
        using (Process current = Process.GetCurrentProcess()) session = current.SessionId;
        var clients = Process.GetProcessesByName("steam");
        try
        {
            foreach (var p in clients)
            {
                try
                {
                    if (p.SessionId == session && (DateTime.UtcNow - p.StartTime.ToUniversalTime()).TotalSeconds >= 15 &&
                        String.Equals(client, p.MainModule.FileName, StringComparison.OrdinalIgnoreCase))
                        return true;
                }
                catch (InvalidOperationException) { }
                catch (System.ComponentModel.Win32Exception) { }
            }
            return false;
        }
        finally { foreach (var p in clients) p.Dispose(); }
#endif
    }
    // Never hold the edit mutex while waiting for Steam or an update.
    static bool WaitForLogin()
    {
#if TESTING
        const int timeout = 900, poll = 50;
#else
        const int timeout = 120000, poll = 1000;
#endif
        var timer = Stopwatch.StartNew();
        string reason = "Steam not ready";
        while (timer.ElapsedMilliseconds < timeout)
        {
            if (IsGameOpen()) { Log("login | already running"); return false; }
            if (SteamReady())
            {
                try { LoadPaths(); Build(); if (File.Exists(game)) return true; reason = "Game is missing"; }
                catch (InvalidDataException ex) { reason = ex.Message; }
                catch (IOException ex) { reason = ex.Message; }
            }
            Thread.Sleep(poll);
        }
        Log("login | skipped | " + reason);
        return false;
    }
    static void LoadPaths()
    {
#if MSIX && !TESTING
        SetPaths(new SetupEngine().Library());
#else
        SetPaths(File.ReadAllText(Path.Combine(Home, "steamapps.path"), Encoding.UTF8).Trim());
#endif
    }
    // The Store package contains the native tray. GitHub builds carry the same file
    // as a resource, so a standalone launch also works before Steam is configured.
#if !MSIX
    static string EnsureTray(out string digest)
    {
        const string name = "BongoCatTray.exe";
        byte[] data;
        using (var source = typeof(Launcher).Assembly.GetManifestResourceStream(name))
        {
            Check(source != null && source.Length > 0 && source.Length < 4194304, "Missing tray resource");
            using (var buffer = new MemoryStream()) { source.CopyTo(buffer); data = buffer.ToArray(); }
        }
        digest = Hash(data);
        string root = Path.Combine(Home, "Tray");
        string folder = Path.Combine(root, digest);
        foreach (string path in new[] { Home, root, folder })
        {
            Directory.CreateDirectory(path);
            Check((File.GetAttributes(path) & FileAttributes.ReparsePoint) == 0, "Unexpected tray path");
        }
        string exe = Path.Combine(folder, name);
        if (!File.Exists(exe))
        {
            string temp = Path.Combine(folder, Guid.NewGuid().ToString("N") + ".tmp");
            try
            {
                using (var f = new FileStream(temp, FileMode.CreateNew, FileAccess.Write, FileShare.None))
                    f.Write(data, 0, data.Length);
                try { File.Move(temp, exe); }
                catch (IOException) { if (!File.Exists(exe)) throw; } // simultaneous Play + Steam
            }
            finally { if (File.Exists(temp)) File.Delete(temp); }
        }
        Check((File.GetAttributes(exe) & FileAttributes.ReparsePoint) == 0, "Unexpected tray file");
        return exe;
    }
#endif
    static void StartTray(Process gameProcess)
    {
        // Optional UI must never prevent the game from starting or keep Steam waiting.
        if (gameProcess == null) return;
        try
        {
            if (gameProcess.HasExited) return;
            string args = gameProcess.Id.ToString(System.Globalization.CultureInfo.InvariantCulture) + " " +
                gameProcess.StartTime.ToFileTimeUtc().ToString(System.Globalization.CultureInfo.InvariantCulture);
#if MSIX
            string path = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "BongoCatTray.exe");
#else
            string digest;
            string path = EnsureTray(out digest);
            // Keep the file locked against replacement from verification until creation.
            using (var locked = new FileStream(path, FileMode.Open, FileAccess.Read, FileShare.Read))
            using (var algorithm = SHA256.Create())
            {
                Check(locked.Length < 4194304 && BitConverter.ToString(algorithm.ComputeHash(locked)).Replace("-", "") == digest,
                      "Unexpected tray payload");
#endif
                using (var trayProcess = Process.Start(new ProcessStartInfo(path, args)
                    { UseShellExecute = false, WorkingDirectory = Path.GetDirectoryName(path) })) { }
#if !MSIX
            }
#endif
        }
        catch (Exception) { /* No tray is safer than interrupting a successful launch. */ }
    }

#if MSIX || STANDALONE
    // A steam:// URI returns a Steam process, not the game. Match only a new
    // process at the exact checked path in this session. The native tray also
    // verifies its creation time, and a per-game mutex prevents duplicate icons.
    internal static async System.Threading.Tasks.Task PlayWithTrayAsync()
    {
        string expected = game;
        DateTime start = DateTime.UtcNow;
        using (Process client = Process.Start(new ProcessStartInfo("steam://rungameid/3419430")
            { UseShellExecute = true })) { }
        await System.Threading.Tasks.Task.Run(delegate {
            int session;
            using (var current = Process.GetCurrentProcess()) session = current.SessionId;
            var wait = Stopwatch.StartNew();
            while (wait.ElapsedMilliseconds < 60000)
            {
                Process[] candidates = Process.GetProcessesByName("BongoCat");
                try
                {
                    foreach (var p in candidates)
                    {
                        try
                        {
                            if (p.SessionId != session || p.StartTime.ToUniversalTime() < start ||
                                !String.Equals(p.MainModule.FileName, expected, StringComparison.OrdinalIgnoreCase)) continue;
                            StartTray(p);
                            return;
                        }
                        catch (System.ComponentModel.Win32Exception) { }
                        catch (InvalidOperationException) { }
                    }
                }
                finally { foreach (var p in candidates) p.Dispose(); }
                Thread.Sleep(500);
            }
        });
    }
#endif

    static int Execute(string[] args, bool steam, bool login)
    {
        LoadPaths();
        string dir = Path.GetDirectoryName(game);
        if (steam)
        {
            Check(args.Length >= 2 && File.Exists(game) &&
                  String.Equals(Path.GetFullPath(args[1]), game, StringComparison.OrdinalIgnoreCase),
                  "Expected the installed BongoCat.exe. Check the Steam launch options.");
        }
        bool launch = steam || login;
        if (launch && IsGameOpen()) { Log("Already running. Skipped duplicate launch."); return 0; }
        string readyBuild = login ? Build() : null;
        var sw = Stopwatch.StartNew();
        string status;
        try { status = RunCheck(args[0]); }
        catch (Exception ex)
        {
            if (!launch) throw;
            // Unknown update layouts must not block use of the unmodified game.
            status = "SKIPPED | " + ex.Message;
        }
        status += " | check=" + sw.ElapsedMilliseconds + "ms";
        if (!launch) { Console.WriteLine(status); return 0; }
        if (login)
        {
            status = "login | " + status;
            Check(SteamReady() && Build() == readyBuild && File.Exists(game), "Steam state changed before launch");
        }
        if (IsGameOpen()) { Log(status + " | already running"); return 0; }
        var tail = new StringBuilder();
        for (int i = 2; i < args.Length; ++i) tail.Append(Quote(args[i])).Append(' ');
        var info = new ProcessStartInfo(game, tail.ToString()) { WorkingDirectory = dir, UseShellExecute = false };
        Process child;
        try
        {
#if TESTING
            if (File.Exists(Path.Combine(Home, "simulated-740.flag")))
                throw new System.ComponentModel.Win32Exception(740);
#endif
            child = Process.Start(info);
        }
        catch (System.ComponentModel.Win32Exception ex)
        {
            if (ex.NativeErrorCode != 740) throw;
            // Do not repeat the launch with elevated privileges.
            const string reason = "ERROR 740 | Open BongoCat.exe > Properties > Compatibility and clear Run this program as an administrator.";
            Log(status + " | " + reason);
#if !TESTING
            if (!login)
                MessageBox.Show(System.Globalization.CultureInfo.CurrentUICulture.TwoLetterISOLanguageName == "zh"
                    ? "错误 740。请在 BongoCat.exe 的属性 → 兼容性中取消勾选“以管理员身份运行此程序”，然后重试。"
                    : reason, "Bongo Cat Hover", MessageBoxButtons.OK, MessageBoxIcon.Warning);
#endif
            return 740;
        }
        StartTray(child);
        if (child != null) child.Dispose();
        Log(status + " | launched");
        return 0;
    }
    [STAThread]
    static int Main(string[] args)
    {
#if LOGIN_ONLY
        if (args.Length != 0) return 2;
        args = new string[] { "--login" };
#endif
        bool steam = args.Length > 0 && args[0] == "--steam";
        bool login = args.Length == 1 && args[0] == "--login";
#if MSIX && !TESTING && !LOGIN_ONLY
        if (!steam) return StoreEntry(args);
#endif
        if (!steam && !login && (args.Length != 1 || (args[0] != "--status" && args[0] != "--enable" && args[0] != "--restore")))
            return 2;
        try
        {
            if (login && !WaitForLogin()) return IsGameOpen() ? 0 : 4;
#if TESTING
            string lockName = @"Local\BongoCatHover.Tests." + Hash(Encoding.UTF8.GetBytes(Home));
#else
            const string lockName = @"Local\BongoCatHover3419430.Edit";
#endif
            using (var gate = new Mutex(false, lockName))
            {
                try { if (!gate.WaitOne(5000)) return 3; }
                catch (AbandonedMutexException) { }
                try { return Execute(args, steam, login); }
                finally { gate.ReleaseMutex(); }
            }
        }
        catch (Exception ex)
        {
            if (login) Log("login | ERROR | " + ex.Message);
            else if (!steam) Console.WriteLine("ERROR | " + ex.Message);
            else
            {
                Log("ERROR | " + ex.Message);
#if !TESTING
                MessageBox.Show(ex.Message + "\n\nPlease check Bongo Cat's Steam launch options.",
                                "Bongo Cat Hover", MessageBoxButtons.OK, MessageBoxIcon.Warning);
#endif
            }
            return 1;
        }
    }
}
