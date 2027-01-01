#if !MSIX
#error Store-only entry points
#endif
using System;
using System.IO;
using System.Diagnostics;
using System.Drawing;
using System.Runtime.InteropServices;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using System.Windows.Forms;
using Windows.ApplicationModel;
using Windows.Foundation;

// Windows owns this registration, its per-user consent, and cleanup on uninstall.
internal static class SignInTask
{
    // The .NET Framework compiler uses the OS WinMetadata files rather than a
    // separate SDK projection. Bridge the WinRT completion event to a Task.
    static Task<T> Complete<T>(IAsyncOperation<T> operation)
    {
        var result = new TaskCompletionSource<T>();
        operation.Completed = delegate(IAsyncOperation<T> sender, AsyncStatus state) {
            try { result.TrySetResult(sender.GetResults()); }
            catch (Exception ex) { result.TrySetException(ex); }
        };
        return result.Task;
    }
    static Task<StartupTask> GetTask()
    {
        if (SetupEngine.PackageFamily().Length == 0)
            throw new InvalidOperationException(SetupEngine.T(
                "Install the app from Microsoft Store to use sign-in launch.",
                "请先从 Microsoft Store 安装本应用，再设置登录启动。"));
        return Complete(StartupTask.GetAsync("HoverLogin"));
    }
    internal static async Task<StartupTaskState> Read()
    {
        StartupTask task = await GetTask();
        return task.State;
    }
    internal static async Task<StartupTaskState> Change(bool enable)
    {
        StartupTask task = await GetTask();
        // Recheck the state in case Settings or Task Manager changed it while the dialog was open.
        if (enable && task.State == StartupTaskState.Disabled)
        {
            string game = Path.Combine(new SetupEngine().Library(), @"common\BongoCat\BongoCat.exe");
            string issue = LoginCompatibility.Problem(game, SetupEngine.Chinese);
            if (!String.IsNullOrEmpty(issue)) throw new InvalidOperationException(issue);
            return await Complete(task.RequestEnableAsync());
        }
        if (!enable && task.State == StartupTaskState.Enabled) task.Disable();
        return task.State;
    }
}

internal sealed partial class SetupEngine
{
    readonly string aliasRoot;
    const string AliasName = "HoverTransparencyHelper.exe";
    [DllImport("kernel32.dll", CharSet=CharSet.Unicode, ExactSpelling=true)]
    static extern int GetCurrentPackageFamilyName(ref uint length, StringBuilder name);
    internal static string PackageFamily()
    {
        uint size = 0;
        if (GetCurrentPackageFamilyName(ref size, null) != 122 || size < 2 || size > 256) return "";
        var name = new StringBuilder((int)size);
        return GetCurrentPackageFamilyName(ref size, name) == 0 ? name.ToString() : "";
    }
    // Steam cannot use a versioned WindowsApps install directory. Use the registered execution alias.
    internal string Option { get { return "\"" + AliasPath + "\" --steam %command%"; } }
    internal string AliasPath { get { return Path.Combine(aliasRoot, AliasName); } }
    internal string RequireAlias()
    {
        bool good = File.Exists(AliasPath);
#if !SETUP_TEST
        string family = PackageFamily();
        good = good && family.Length > 0 && (File.GetAttributes(AliasPath) & FileAttributes.ReparsePoint) != 0;
        // A disabled alias may have been reassigned to another package.
        if (good) good = VerifyAliasOwner(AliasPath, family);
#endif
        if (!good) throw new IOException(T(
            "Enable Hover Transparency Helper in Windows Settings > Apps > App execution aliases, or use Check and play.",
            "请在 Windows 设置的“应用执行别名”中启用 Hover Transparency Helper，或使用“检查并启动”。"));
        return Option;
    }
#if !SETUP_TEST
    [DllImport("kernel32.dll", CharSet=CharSet.Unicode, SetLastError=true)]
    static extern Microsoft.Win32.SafeHandles.SafeFileHandle CreateFile(string file, uint access, uint share,
        IntPtr security, uint disposition, uint flags, IntPtr template);
    [DllImport("kernel32.dll", SetLastError=true)]
    static extern bool DeviceIoControl(Microsoft.Win32.SafeHandles.SafeFileHandle file, uint code,
        IntPtr input, int inputSize, byte[] output, int size, out int used, IntPtr overlapped);
    static bool VerifyAliasOwner(string file, string family)
    {
        // Read only the link itself, never run an unknown executable during setup.
        using (var handle = CreateFile(file, 0, 7, IntPtr.Zero, 3, 0x00200000, IntPtr.Zero))
        {
            byte[] data = new byte[16384];
            int used;
            if (handle.IsInvalid || !DeviceIoControl(handle, 0x900A8, IntPtr.Zero, 0, data, data.Length,
                out used, IntPtr.Zero) || used < 14 || BitConverter.ToUInt32(data, 0) != 0x8000001B) return false;
            string[] fields = Encoding.Unicode.GetString(data, 12, used - 12).Split('\0');
            return Array.Exists(fields, s => s.Equals(family, StringComparison.OrdinalIgnoreCase) ||
                s.Equals(family + "!HoverHelper", StringComparison.OrdinalIgnoreCase));
        }
    }
#endif
    internal string Configure(bool enable)
    {
        NeedIdle();
        if (!Directory.Exists(steam)) throw new IOException(T("Steam is missing.", "找不到 Steam。"));
        var profile = Profile();
        string existing = SteamOptions.Read(profile);
        if (existing.Length > 0 && existing != Option)
            throw new IOException(T("Other launch options are present. Keep a copy and resolve them in Steam. No settings changed.",
                "已有其他启动选项。请先在 Steam 中备份并处理已有参数。未作更改。"));
        if (enable)
        {
            RequireAlias();
            Launcher.StoreCheck(this, "--status");
        }
        NeedIdle();
        SteamOptions.Set(profile, Option, enable);
        return enable ? T("Ready. Start Bongo Cat from Steam to check the setting before each launch.",
            "已启用。下次从 Steam 启动 Bongo Cat 时会自动检查。") :
            T("This account's launch check is off. The game file has not changed.",
            "已停用此账户的启动检查。游戏文件保持不变。");
    }
    internal bool IsConfigured()
    {
        if (!Directory.Exists(steam)) return false;
        return SteamOptions.Read(Profile()) == Option;
    }
}

internal static partial class Launcher
{
    internal static string StoreCheck(SetupEngine setup, string mode)
    {
        Check(mode == "--status" || mode == "--enable" || mode == "--restore", "Unknown action");
#if TESTING
        string name = @"Local\BongoCatHover.Tests." + Hash(Encoding.UTF8.GetBytes(Home));
#else
        const string name = @"Local\BongoCatHover3419430.Edit";
#endif
        using (var gate = new Mutex(false, name))
        {
            try { if (!gate.WaitOne(5000)) throw new IOException("Another check is in progress."); }
            catch (AbandonedMutexException) { }
            try
            {
                SetPaths(setup.Library());
                return RunCheck(mode);
            }
            finally { gate.ReleaseMutex(); }
        }
    }

    internal static int StoreEntry(string[] args)
    {
        if (args.Length == 1 && args[0] == "--self-test")
        {
            try
            {
                string family = SetupEngine.PackageFamily();
                if (family.Length == 0) return 4;
                new SetupEngine().RequireAlias();
                // Read but never opt a user in during package checks.
                var state = Task.Run(() => SignInTask.Read());
                if (!state.Wait(10000)) return 7;
                Console.WriteLine("Sign-in registration: " + state.Result);
                using (var window = new StoreWindow(false)) { window.CreateControl(); }
                Directory.CreateDirectory(Home);
                string marker = Path.Combine(Home, "store-selftest.txt");
                if ((File.GetAttributes(Home) & FileAttributes.ReparsePoint) != 0) return 5;
                using (var output = new StreamWriter(new FileStream(marker, FileMode.CreateNew, FileAccess.Write)))
                    output.WriteLine("PASS " + family);
                return 0;
            }
            catch (Exception ex) { Console.Error.WriteLine(ex.Message); return 6; }
        }
        if (args.Length != 0) return 2;
        Application.EnableVisualStyles();
        Application.SetCompatibleTextRenderingDefault(false);
        Application.Run(new StoreWindow(System.Globalization.CultureInfo.CurrentUICulture.TwoLetterISOLanguageName == "zh"));
        return 0;
    }
}
