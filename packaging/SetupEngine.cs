using System;
using System.IO;
using System.Diagnostics;
using System.Collections.Generic;
using System.Reflection;
using System.Security.Cryptography;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading;
using Microsoft.Win32;

// Setup never ships a game file or a user-specific Steam path.
internal sealed partial class SetupEngine
{
    public static bool Chinese;
    public static string T(string en, string zh) { return Chinese ? zh : en; }
    public readonly string Home;
    readonly string steam;
#if !MSIX
    readonly string oldHome, startup;
#endif
    readonly uint active;
#if !MSIX
    public string Option { get { return "\"" + Path.Combine(Home, "BongoCatHover.exe") + "\" --steam %command%"; } }
#endif

    public SetupEngine() : this(Environment.GetFolderPath(Environment.SpecialFolder.MyDocuments),
        Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData),
        Environment.GetFolderPath(Environment.SpecialFolder.Startup),
        Convert.ToString(Registry.GetValue(@"HKEY_CURRENT_USER\Software\Valve\Steam", "SteamPath", "")),
        unchecked((uint)Convert.ToInt32(Registry.GetValue(
          @"HKEY_CURRENT_USER\Software\Valve\Steam\ActiveProcess", "ActiveUser", 0)))) {}

    internal SetupEngine(string docs, string local, string start, string steamRoot, uint user)
    {
        if (String.IsNullOrEmpty(docs) || String.IsNullOrEmpty(local) || String.IsNullOrEmpty(start))
            throw new IOException(T("Windows user folders are unavailable.", "无法访问 Windows 用户文件夹。"));
        Home = Path.Combine(docs, "BongoCatHover");
#if MSIX
        aliasRoot = Path.Combine(local, "Microsoft", "WindowsApps");
#else
        oldHome = Path.Combine(local, "BongoCatHover");
        startup = Path.Combine(start, "BongoCat Hover.lnk");
#endif
        steam = String.IsNullOrWhiteSpace(steamRoot) ? "" : Path.GetFullPath(steamRoot);
        active = user;
    }
    static bool Running(string name)
    {
#if SETUP_TEST
        return false;
#else
        Process[] ps = Process.GetProcessesByName(name);
        foreach (var p in ps) p.Dispose();
        return ps.Length > 0;
#endif
    }
    static void NeedIdle()
    {
        if (Running("steam") || Running("BongoCat"))
            throw new InvalidOperationException(T(
                "Exit Bongo Cat and Steam first. For installation with Steam open, select manual setup.",
                "请先退出 Bongo Cat 和 Steam。若要保持 Steam 运行，安装时请选择手动设置。"));
    }
    internal string Library()
    {
        var paths = new List<string>();
#if MSIX
        if (!Directory.Exists(steam)) throw new IOException(T("Install Steam and sign in once.", "请先安装 Steam 并登录一次。"));
#else
        string saved = Path.Combine(Home, "steamapps.path");
        if (File.Exists(saved)) paths.Add(File.ReadAllText(saved).Trim());
#endif
        paths.Add(Path.Combine(steam, "steamapps"));
        string list = Path.Combine(steam, "steamapps", "libraryfolders.vdf");
        if (File.Exists(list))
            foreach (Match m in Regex.Matches(File.ReadAllText(list), "(?im)^\\s*\"path\"\\s+\"([^\"]+)\""))
                paths.Add(Path.Combine(m.Groups[1].Value.Replace(@"\\", @"\"), "steamapps"));
        foreach (string p in paths)
        {
            if (Regex.IsMatch(p, @"^[A-Za-z]:[\\/]") &&
                File.Exists(Path.Combine(p, "appmanifest_3419430.acf")) &&
                File.Exists(Path.Combine(p, @"common\BongoCat\BongoCat.exe")))
                return Path.GetFullPath(p);
        }
        throw new IOException(T("Install Bongo Cat in a local Steam library and launch it once.",
                                "请在本地 Steam 库中安装 Bongo Cat，并至少启动一次。"));
    }
    string Profile()
    {
        string users = Path.Combine(steam, "userdata");
        if (active != 0)
        {
            string cfg = Path.Combine(users, active.ToString(), "config", "localconfig.vdf");
            if (File.Exists(cfg)) return cfg;
        }
        else if (Directory.Exists(users))
        {
            var found = new List<string>();
            foreach (string directory in Directory.GetDirectories(users))
            {
                if (!Regex.IsMatch(Path.GetFileName(directory), "^[1-9][0-9]{0,9}$")) continue;
                string cfg = Path.Combine(directory, "config", "localconfig.vdf");
                if (File.Exists(cfg) && Regex.IsMatch(File.ReadAllText(cfg), "\"3419430\"\\s*\\{"))
                    found.Add(cfg);
            }
            if (found.Count == 1) return found[0];
        }
        throw new IOException(T("Cannot identify one Steam account. Use manual setup for your account.",
                                "无法确定唯一的 Steam 账户，请在当前账户中手动设置。"));
    }
#if !MSIX
    static byte[] Payload()
    {
        using (Stream s = Assembly.GetExecutingAssembly().GetManifestResourceStream("BongoCatHover.exe"))
        using (var output = new MemoryStream())
        {
            if (s == null) throw new InvalidDataException("Missing v2 launcher");
            s.CopyTo(output);
            return output.ToArray();
        }
    }
    static string Hash(byte[] b)
    {
        using (var h = SHA256.Create()) return BitConverter.ToString(h.ComputeHash(b)).Replace("-", "");
    }
    static void Regular(string path)
    {
        if ((File.GetAttributes(path) & FileAttributes.ReparsePoint) != 0)
            throw new IOException(T("Unexpected link. Check the installation folder.", "检测到链接，请检查安装目录。"));
    }
    static void Write(string dest, byte[] bytes, bool preserve)
    {
        string tmp = dest + "." + Guid.NewGuid().ToString("N") + ".tmp";
        string prev = tmp + ".previous";
        try
        {
            if (File.Exists(dest))
            {
                Regular(dest);
                if (Hash(File.ReadAllBytes(dest)) == Hash(bytes)) return;
                if (preserve) throw new IOException(T("Different backup already exists.", "同名备份内容不匹配。"));
            }
            File.WriteAllBytes(tmp, bytes);
            if (Hash(File.ReadAllBytes(tmp)) != Hash(bytes)) throw new IOException("File verification failed");
            if (File.Exists(dest)) File.Move(dest, prev);
            try { File.Move(tmp, dest); }
            catch { if (File.Exists(prev) && !File.Exists(dest)) File.Move(prev, dest); throw; }
            if (File.Exists(prev)) File.Delete(prev);
        }
        finally { if (File.Exists(tmp)) File.Delete(tmp); }
    }
    void Migrate()
    {
        string store = Path.Combine(oldHome, "Backups");
        if (Directory.Exists(store))
        {
            Regular(store);
            foreach (string dir in Directory.GetDirectories(store))
            {
                string id = Path.GetFileName(dir);
                if (!Regex.IsMatch(id, "^[0-9]{1,16}$")) continue;
                Regular(dir);
                foreach (var file in new DirectoryInfo(dir).GetFiles("*.original"))
                {
                    if (!Regex.IsMatch(file.Name, @"^[0-9A-Fa-f]{64}\.original$") || file.Length > 67108864) continue;
                    Regular(file.FullName);
                    byte[] bytes = File.ReadAllBytes(file.FullName);
                    if (!String.Equals(Hash(bytes), Path.GetFileNameWithoutExtension(file.Name), StringComparison.OrdinalIgnoreCase))
                        throw new IOException(T("A v1 backup failed verification.", "v1 备份未通过校验。"));
                    string dest = Path.Combine(Home, "Backups", id);
                    Directory.CreateDirectory(dest);
                    Regular(Path.Combine(Home, "Backups"));
                    Regular(dest);
                    Write(Path.Combine(dest, file.Name), bytes, true);
                }
            }
        }
        if (File.Exists(startup))
        {
            Regular(startup);
            dynamic shell = Activator.CreateInstance(Type.GetTypeFromProgID("WScript.Shell", true));
            dynamic link = shell.CreateShortcut(startup);
            string args = link.Arguments, target = link.TargetPath;
            if (!args.Contains("\"" + Path.Combine(oldHome, "BongoCat-Hover.ps1") + "\" -Mode Watch") ||
                !String.Equals(Path.GetFileName(target), "powershell.exe", StringComparison.OrdinalIgnoreCase))
                throw new IOException(T("An unrelated startup shortcut has the same name.", "发现同名的其他启动项，已停止。"));
            File.Delete(startup);
        }
        string flag = Path.Combine(oldHome, "watch.enabled");
        if (File.Exists(flag) && File.ReadAllText(flag).Trim() == "BongoCat 3419430") File.Delete(flag);
#if !SETUP_TEST
        var timer = Stopwatch.StartNew();
        Mutex watcher;
        while (Mutex.TryOpenExisting(@"Local\BongoCatHover3419430.Tray", out watcher))
        {
            watcher.Dispose();
            if (timer.Elapsed.TotalSeconds >= 16)
                throw new IOException(T("Exit the v1 tray application and retry.", "请退出 v1 托盘程序后重试。"));
            Thread.Sleep(300);
        }
#endif
    }
    // Invoke only the packaged launcher. Never run an executable left by another install.
    static string Run(string program, string verb, byte[] payload)
    {
        if (Hash(File.ReadAllBytes(program)) != Hash(payload)) throw new IOException("Unexpected launcher");
        var start = new ProcessStartInfo(program, verb) {
            WorkingDirectory = Path.GetDirectoryName(program), UseShellExecute = false,
            CreateNoWindow = true, RedirectStandardOutput = true
        };
        using (var p = Process.Start(start))
        {
            if (!p.WaitForExit(15000)) throw new IOException("Launcher timed out");
            string result = p.StandardOutput.ReadToEnd().Trim();
            if (p.ExitCode != 0 || !result.StartsWith("Steam ", StringComparison.Ordinal))
                throw new IOException(T("Game file check failed. ", "游戏文件检查失败。") + result);
            return result;
        }
    }
    public string Apply(string action)
    {
        if (action != "install" && action != "manual" && action != "restore" && action != "disable")
            throw new ArgumentException("Unknown action");
        if (!Directory.Exists(steam)) throw new IOException(T("Steam was not found.", "找不到 Steam。"));
        bool manual = action == "manual";
        bool restore = action == "restore";
        string profile = null;
        if (!manual)
        {
            NeedIdle();
            profile = Profile();
            string current = SteamOptions.Read(profile);
            if (current.Length > 0 && !String.Equals(current, Option, StringComparison.Ordinal))
                throw new IOException(T("Different launch options already exist. No changes made.",
                                        "已有其他启动选项，未更改。"));
            if (restore || action == "disable")
            {
                SteamOptions.Set(profile, Option, false);
                if (!restore) return T("Checks disabled. The current game file is unchanged.",
                                      "已停用检查，游戏文件保持不变。");
            }
        }
        string apps = Library();
        Directory.CreateDirectory(Home);
        Regular(Home);
        byte[] launcher = Payload();
        byte[] path = new UTF8Encoding(false).GetBytes(apps);
        string dir = Path.Combine(Home, "check-" + Guid.NewGuid().ToString("N"));
        Directory.CreateDirectory(dir);
        string exe = Path.Combine(dir, "BongoCatHover.exe"), marker = Path.Combine(dir, "steamapps.path");
        try
        {
            File.WriteAllBytes(marker, path);
            File.WriteAllBytes(exe, launcher);
            Run(exe, "--status", launcher);
        }
        finally
        {
            if (File.Exists(exe)) File.Delete(exe);
            if (File.Exists(marker)) File.Delete(marker);
            if (Directory.GetFileSystemEntries(dir).Length == 0) Directory.Delete(dir);
        }
        if (!manual) NeedIdle();
        if (!restore) Migrate();
        string installed = Path.Combine(Home, "BongoCatHover.exe");
        Write(installed, launcher, false);
        Write(Path.Combine(Home, "steamapps.path"), path, false);
        if (restore)
        {
            NeedIdle();
            string result = Run(installed, "--restore", launcher);
            return T("Checks disabled. The default is off. Backups were retained.",
                     "已停用检查，默认值已关闭。备份已保留。") + "\r\n\r\n" + result;
        }
        if (manual) return T("Launcher installed. Copy the line below into Bongo Cat's Launch Options in Steam.",
                             "启动器已安装。请复制下方整行，粘贴到 Steam 中 Bongo Cat 的启动选项。");
        SteamOptions.Set(profile, Option, true);
        return T("Installed. Launch Bongo Cat from Steam to enable hover transparency.",
                 "安装完成。下次从 Steam 启动 Bongo Cat 时会自动开启悬停半透明。");
    }
#endif
}
