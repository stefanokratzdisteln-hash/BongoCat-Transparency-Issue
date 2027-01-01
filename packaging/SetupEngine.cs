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

#if !MSIX
using System.Runtime.InteropServices;
using System.Runtime.InteropServices.ComTypes;

// Keep every .lnk field in UTF-16, including when a user folder contains
// characters outside the system ANSI code page. Never resolve or open a target.
internal sealed class SetupShortcut
{
    [ComImport, Guid("00021401-0000-0000-C000-000000000046")]
    class ShellLink { }

    [ComImport, Guid("000214F9-0000-0000-C000-000000000046"), InterfaceType(ComInterfaceType.InterfaceIsIUnknown)]
    interface IShellLinkW
    {
        void GetPath([Out, MarshalAs(UnmanagedType.LPWStr)] StringBuilder path, int size, IntPtr data, uint flags);
        void GetIDList(out IntPtr list);
        void SetIDList(IntPtr list);
        void GetDescription([Out, MarshalAs(UnmanagedType.LPWStr)] StringBuilder text, int size);
        void SetDescription([MarshalAs(UnmanagedType.LPWStr)] string text);
        void GetWorkingDirectory([Out, MarshalAs(UnmanagedType.LPWStr)] StringBuilder path, int size);
        void SetWorkingDirectory([MarshalAs(UnmanagedType.LPWStr)] string path);
        void GetArguments([Out, MarshalAs(UnmanagedType.LPWStr)] StringBuilder arguments, int size);
        void SetArguments([MarshalAs(UnmanagedType.LPWStr)] string arguments);
        void GetHotkey(out ushort key);
        void SetHotkey(ushort key);
        void GetShowCmd(out int command);
        void SetShowCmd(int command);
        void GetIconLocation([Out, MarshalAs(UnmanagedType.LPWStr)] StringBuilder path, int size, out int index);
        void SetIconLocation([MarshalAs(UnmanagedType.LPWStr)] string path, int index);
        void SetRelativePath([MarshalAs(UnmanagedType.LPWStr)] string path, uint reserved);
        void Resolve(IntPtr window, uint flags);
        void SetPath([MarshalAs(UnmanagedType.LPWStr)] string path);
    }

    internal string TargetPath, Arguments, WorkingDirectory, Description;

    internal static SetupShortcut Read(string file)
    {
        var link = (IShellLinkW)new ShellLink();
        try
        {
            ((IPersistFile)link).Load(file, 0); // STGM_READ
            var result = new SetupShortcut();
            const uint rawPath = 4; // SLGP_RAWPATH
            var text = new StringBuilder(32768);
            link.GetPath(text, text.Capacity, IntPtr.Zero, rawPath);
            result.TargetPath = text.ToString();
            link.GetArguments(text.Clear(), text.Capacity);
            result.Arguments = text.ToString();
            link.GetWorkingDirectory(text.Clear(), text.Capacity);
            result.WorkingDirectory = text.ToString();
            link.GetDescription(text.Clear(), text.Capacity);
            result.Description = text.ToString();
            return result;
        }
        finally { Marshal.ReleaseComObject(link); }
    }

    internal static void Create(string file, string target, string arguments, string workingDirectory, string description)
    {
        if (File.Exists(file)) throw new IOException("Shortcut already exists.");
        var link = (IShellLinkW)new ShellLink();
        try
        {
            link.SetPath(target);
            link.SetArguments(arguments);
            link.SetWorkingDirectory(workingDirectory);
            link.SetDescription(description);
            ((IPersistFile)link).Save(file, true);
        }
        finally { Marshal.ReleaseComObject(link); }
    }
}
#endif

// Setup never ships a game file or a user-specific Steam path.
internal sealed partial class SetupEngine
{
    public static bool Chinese;
    public static string T(string en, string zh) { return Chinese ? zh : en; }
    public readonly string Home;
    readonly string steam;
#if !MSIX
    readonly string oldHome, startup, login;
    const string LoginDescription = "Bongo Cat Hover - Windows sign-in (3419430)";
#if SETUP_TEST
    internal string TestLoginProblem = "";
#endif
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
        login = Path.Combine(start, "Bongo Cat (Steam).lnk");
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
            var link = SetupShortcut.Read(startup);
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
    // Only claim the shortcut created by this installer. A previous standalone
    // login helper can have the same filename and must be left alone.
    bool OwnLoginLink(string file)
    {
        Regular(file);
        if (new FileInfo(file).Length > 1048576) return false;
        byte[] link = File.ReadAllBytes(file);
        if (link.Length < 76 || BitConverter.ToUInt32(link, 0) != 76 ||
            (BitConverter.ToUInt32(link, 20) & 0x2000) != 0) return false;
        SetupShortcut shortcut;
        try { shortcut = SetupShortcut.Read(file); }
        catch (COMException) { return false; }
        return String.Equals(shortcut.TargetPath, Path.Combine(Home, "BongoCatHover.exe"), StringComparison.OrdinalIgnoreCase)
            && shortcut.Arguments == "--login"
            && String.Equals(shortcut.WorkingDirectory, Home, StringComparison.OrdinalIgnoreCase)
            && shortcut.Description == LoginDescription;
    }
    static string LoginConflict()
    {
        return T("Another sign-in shortcut already exists. It was left untouched. Check Bongo Cat (Steam).lnk in shell:startup before switching.",
                 "已有其他登录快捷方式，已保留原文件。切换前请在 shell:startup 中检查 Bongo Cat (Steam).lnk。");
    }
    string DisableLogin(bool standalone)
    {
        if (!File.Exists(login)) return standalone ? T("No sign-in shortcut to remove.", "没有需要移除的登录快捷方式。") : "";
        if (!OwnLoginLink(login))
        {
            if (standalone) throw new IOException(LoginConflict());
            return "\r\n\r\n" + LoginConflict();
        }
        File.Delete(login);
        return (standalone ? "" : "\r\n\r\n") + T("Windows sign-in shortcut removed.", "已移除 Windows 登录快捷方式。");
    }
    string EnableLogin()
    {
        string installed = Path.Combine(Home, "BongoCatHover.exe");
        string saved = Path.Combine(Home, "steamapps.path");
        if (File.Exists(login) && !OwnLoginLink(login)) throw new IOException(LoginConflict());
        string installFirst = T("Install this version first. Choose Install or repair, or Set up manually to keep Steam open.",
            "请先安装此版本。选择“安装或修复”，或选择“手动设置”以保持 Steam 运行。");
        if (!File.Exists(installed) || !File.Exists(saved)) throw new IOException(installFirst);
        Regular(Home);
        Regular(installed);
        Regular(saved);
        byte[] payload = Payload();
        if (new FileInfo(installed).Length != payload.Length || Hash(File.ReadAllBytes(installed)) != Hash(payload))
            throw new IOException(installFirst);
        string apps = Library();
        if (!String.Equals(Path.GetFullPath(File.ReadAllText(saved).Trim()), apps, StringComparison.OrdinalIgnoreCase))
            throw new IOException(T("The Steam library has moved. Repair the installation first.", "Steam 库已移动。请先修复安装。"));
#if SETUP_TEST
        string problem = TestLoginProblem;
#else
        string problem = LoginCompatibility.Problem(Path.Combine(apps, @"common\BongoCat\BongoCat.exe"), Chinese);
#endif
        if (!String.IsNullOrEmpty(problem)) throw new IOException(problem);
        if (File.Exists(login)) return T("The shortcut already exists. Check Startup apps in Windows Settings if it is disabled.",
            "登录快捷方式已存在。若已禁用，请在 Windows 设置的“启动应用”中检查。");
        // Save and validate outside Startup. File.Move refuses to overwrite a new conflict.
        string tmp = Path.Combine(Home, Guid.NewGuid().ToString("N") + ".lnk");
        try
        {
            SetupShortcut.Create(tmp, installed, "--login", Home, LoginDescription);
            if (!OwnLoginLink(tmp)) throw new IOException(T("Shortcut verification failed.", "快捷方式验证失败。"));
            File.Move(tmp, login);
        }
        finally { if (File.Exists(tmp)) File.Delete(tmp); }
        return T("Sign-in shortcut added. Keep Steam enabled in Windows Startup apps.",
                 "已添加登录快捷方式。请在 Windows 启动应用中保持 Steam 启用。");
    }
    public string Apply(string action)
    {
        if (action == "login-off") return DisableLogin(true);
        if (action == "login-on") return EnableLogin();
        if (action != "install" && action != "manual" && action != "restore" && action != "disable")
            throw new ArgumentException("Unknown action");
        if (!Directory.Exists(steam)) throw new IOException(T("Steam was not found.", "找不到 Steam。"));
        bool manual = action == "manual";
        bool restore = action == "restore";
        string profile = null, loginResult = "";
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
                loginResult = DisableLogin(false);
                if (!restore) return T("Checks disabled. The current game file is unchanged.",
                                      "已停用检查，游戏文件保持不变。") + loginResult;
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
                     "已停用检查，默认值已关闭。备份已保留。") + "\r\n\r\n" + result + loginResult;
        }
        if (manual) return T("Launcher installed. Copy the line below into Bongo Cat's Launch Options in Steam.",
                             "启动器已安装。请复制下方整行，粘贴到 Steam 中 Bongo Cat 的启动选项。");
        SteamOptions.Set(profile, Option, true);
        return T("Installed. Launch Bongo Cat from Steam to enable hover transparency.",
                 "安装完成。下次从 Steam 启动 Bongo Cat 时会自动开启悬停半透明。");
    }
#endif
}
