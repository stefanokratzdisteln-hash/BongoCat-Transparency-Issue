#if !STANDALONE || MSIX
#error This entry point is for the standalone installer only.
#endif
using System;
using System.Drawing;
using System.Globalization;
using System.IO;
using System.Reflection;
using System.Runtime.InteropServices;
using System.Threading;
using System.Threading.Tasks;
using System.Windows.Forms;

[assembly: AssemblyTitle("Bongo Cat Hover Setup")]
[assembly: AssemblyProduct("Bongo Cat Hover")]
[assembly: AssemblyDescription("Install or restore the unofficial Steam hover setting for Windows")]
[assembly: AssemblyVersion("2.4.0.0")]
[assembly: AssemblyFileVersion("2.4.0.0")]

internal static class DesktopSetup
{
    internal const string Title = "Bongo Cat Hover · v2.4";
    [STAThread]
    static void Main()
    {
        Application.EnableVisualStyles();
        Application.SetCompatibleTextRenderingDefault(false);
        bool created;
        using (var single = new Mutex(true, @"Local\BongoCatHover3419430.Setup", out created))
        {
            if (!created) { MessageBox.Show("Setup is already open. / 安装程序已打开。"); return; }
            Application.Run(new StoreWindow(CultureInfo.CurrentUICulture.TwoLetterISOLanguageName == "zh"));
        }
    }
}

// The standalone edition owns a checked .lnk file in the current user's
// Startup folder. It never registers a packaged task or an app execution alias.
internal enum StartupTaskState { Disabled, Enabled, DisabledByUser, DisabledByPolicy, EnabledByPolicy }

internal sealed partial class SetupEngine
{
    internal bool IsConfigured()
    {
        return Directory.Exists(steam) && SteamOptions.Read(Profile()) == Option;
    }

    internal StartupTaskState LoginState()
    {
        if (!File.Exists(login)) return StartupTaskState.Disabled;
        return OwnLoginLink(login) ? StartupTaskState.Enabled : StartupTaskState.DisabledByUser;
    }
}

internal static class DesktopLogin
{
    internal static Task<StartupTaskState> Read()
    {
        return Task.Run(() => new SetupEngine().LoginState());
    }
    internal static Task<StartupTaskState> Change(bool enable)
    {
        return Task.Run(delegate {
            var setup = new SetupEngine();
            setup.Apply(enable ? "login-on" : "login-off");
            return setup.LoginState();
        });
    }
}

// One-shot checks use the built-in game validator and the same lock and
// Documents backup location as the installed launcher. No installation on scan.
internal static partial class Launcher
{
    internal static string DesktopCheck(SetupEngine setup, string mode)
    {
        Check(mode == "--status" || mode == "--enable", "Unknown action");
        Check(String.Equals(Home, setup.Home, StringComparison.OrdinalIgnoreCase), "Unexpected Documents folder");
        using (var gate = new Mutex(false, @"Local\BongoCatHover3419430.Edit"))
        {
            try { if (!gate.WaitOne(5000)) throw new IOException(SetupEngine.T("Another check is in progress.", "正在进行其他检查。")); }
            catch (AbandonedMutexException) { }
            try
            {
                SetPaths(setup.Library());
                return RunCheck(mode);
            }
            finally { gate.ReleaseMutex(); }
        }
    }
}

internal sealed partial class StoreWindow
{
    string TrayHelp()
    {
        return T("The tray icon runs only while the game is open. Right-click it and choose Exit Bongo Cat to quit. To hide the taskbar button, clear Settings → System → Taskbar Icon in the game.",
            "托盘图标仅在游戏运行时显示。右键点击图标，选择“退出 Bongo Cat”即可退出游戏。要隐藏任务栏按钮，请在游戏的“设置 → 系统”中取消勾选“任务栏图标”。");
    }
    void SignInHelp()
    {
        Notice(T("Install or repair the launcher in Steam setup first. Enable Steam at sign-in, then check Bongo Cat (Steam).lnk in shell:startup. Keep one sign-in option only.\r\n\r\nSee Documents\\BongoCatHover\\status.txt for the latest launch. For error 740, check BongoCat.exe → Properties → Compatibility. If your organization requires elevation, leave sign-in launch off.",
            "请先在 Steam 设置中安装或修复启动器。让 Steam 随 Windows 启动，在 shell:startup 中检查 Bongo Cat (Steam).lnk。只保留一种登录启动方式。\r\n\r\n最近的启动记录见“文档”下的 BongoCatHover\\status.txt。遇到错误 740，请检查 BongoCat.exe → 属性 → 兼容性。若组织要求管理员权限，请保持登录启动关闭。"));
    }
    void HelpText()
    {
        Notice(TrayHelp() + "\r\n\r\n" +
            T("If you cannot click the cat, focus the game and press F4.\r\n\r\nFor one launch, use Overview. For automatic checks, exit Steam and Bongo Cat and choose Steam setup → Install or repair. To keep Steam open, use Copy launch option instead.\r\n\r\nDisable the previous checker before switching editions. Keep Documents\\BongoCatHover in place. Before removal, turn off checks for every linked account and restore the original from Overview. Keep your backups.",
              "无法点击猫咪时，请选中游戏窗口并按 F4。\r\n\r\n单次启动请使用“概览”。如需自动检查，请先退出 Steam 和 Bongo Cat，再选“Steam 设置 → 安装或修复”。保持 Steam 开启时可用“复制启动选项”手动设置。\r\n\r\n切换版本前请停用旧版检查。使用期间保留“文档”下的 BongoCatHover 目录。移除工具前，请为每个已关联的账户关闭自动检查，再从“概览”还原原版。请保留备份。"));
    }
    void CopyOption() { Confirm("manual"); }
    void ShowOption(SetupEngine engine, string message)
    {
        using (var dialog = new Form { Text = Text, ClientSize = new Size(578, 238),
                FormBorderStyle = FormBorderStyle.FixedDialog, MaximizeBox = false, MinimizeBox = false,
                Font = new Font("Segoe UI", 10), StartPosition = FormStartPosition.CenterParent })
        {
            var hint = new Label { Bounds = new Rectangle(20, 15, 538, 72), Text = message + "\r\n" +
                T("Library → Bongo Cat → Properties → General → Launch Options",
                  "库 → Bongo Cat → 属性 → 通用 → 启动选项") };
            var line = new TextBox { ReadOnly = true, Multiline = true, Bounds = new Rectangle(20, 90, 538, 75),
                                     ScrollBars = ScrollBars.Vertical, Text = engine.Option };
            var copy = new Button { Bounds = new Rectangle(20, 181, 180, 36), Text = T("Copy launch option", "复制启动选项") };
            copy.Click += delegate {
                try { Clipboard.SetText(engine.Option); copy.Text = T("Copied", "已复制"); }
                catch (ExternalException) { line.Focus(); line.SelectAll(); copy.Text = T("Press Ctrl+C", "请按 Ctrl+C"); }
            };
            var done = new Button { Bounds = new Rectangle(446, 181, 112, 36), Text = T("Done", "完成"),
                                    DialogResult = DialogResult.OK };
            dialog.Controls.AddRange(new Control[] { hint, line, copy, done });
            dialog.CancelButton = done;
            dialog.AutoScaleDimensions = new SizeF(96, 96);
            dialog.AutoScaleMode = AutoScaleMode.Dpi;
            dialog.ShowDialog(this);
        }
    }

    async void Confirm(string action)
    {
        if (busy) return;
        string message;
        switch (action)
        {
            case "play":
                message = T("Close Bongo Cat first. Back up the original if needed, enable hover transparency and launch the game through Steam? This leaves your Steam launch options unchanged.",
                    "请先关闭 Bongo Cat。是否按需备份原版、开启悬停半透明并通过 Steam 启动游戏？这不会更改 Steam 启动选项。") + "\r\n\r\n" + TrayHelp(); break;
            case "enable":
                message = T("Close Steam and Bongo Cat first. Install or repair the launcher in Documents\\BongoCatHover and enable checks for this Steam account? Each launch can back up and update two hover settings. This also retires the v1 tray watcher.",
                    "请先退出 Steam 和 Bongo Cat。是否在“文档”下的 BongoCatHover 中安装或修复启动器，为此账户启用启动检查？每次启动可以备份并更新两项悬停设置。旧版 v1 托盘程序也会停用。"); break;
            case "manual":
                message = T("Install or update the launcher in Documents\\BongoCatHover and copy its launch option? This retires the v1 watcher. Save your existing launch options before pasting in Steam.",
                    "是否在“文档”下的 BongoCatHover 中安装或更新启动器并复制启动参数？旧版 v1 托盘程序会停用。请先备份现有参数再粘贴到 Steam。"); break;
            case "disable":
                message = T("Close Steam and Bongo Cat first. Disable this account’s checks and remove this launcher’s sign-in shortcut? Game files and backups stay in place.",
                    "请先退出 Steam 和 Bongo Cat。是否停用此账户的启动检查并移除此启动器的登录快捷方式？游戏文件和备份保持不变。"); break;
            case "restore":
                message = T("Close Steam and Bongo Cat first. Remove this account’s checks and this launcher’s sign-in shortcut, then restore the game from an exact backup? Backups will be kept.",
                    "请先退出 Steam 和 Bongo Cat。是否停用此账户的启动检查、移除此启动器的登录快捷方式，然后用完全匹配的备份还原游戏？备份会保留。"); break;
            default: return;
        }
        if (MessageBox.Show(this, message, Text, MessageBoxButtons.YesNo, MessageBoxIcon.Question, MessageBoxDefaultButton.Button2) != DialogResult.Yes) return;
        busy = true;
        SetupEngine.Chinese = chinese;
        Redraw();
        try
        {
            var engine = new SetupEngine();
            string result = await Task.Run(() => action == "play" ? Launcher.DesktopCheck(engine, "--enable")
                : engine.Apply(action == "enable" ? "install" : action));
            if (action == "play")
            {
                await Launcher.PlayWithTrayAsync();
                busy = false;
                Close();
                return;
            }
            if (action == "manual")
            {
                try
                {
                    Clipboard.SetText(engine.Option);
                    Notice(T("Launcher installed. Paste the copied line in Bongo Cat → Properties → General → Launch Options in Steam.",
                        "启动器已安装。请将已复制的参数粘贴到 Steam 中 Bongo Cat → 属性 → 通用 → 启动选项。") + "\r\n\r\n" + engine.Option);
                }
                catch (ExternalException) { ShowOption(engine, result); }
            }
            else Notice(result);
        }
        catch (Exception ex)
        {
            string extra = action == "restore" ?
                T("\r\n\r\nChecks may already be disabled. Keep the backups. Check Launch Options before verifying files in Steam.",
                  "\r\n\r\n启动检查可能已停用。请保留备份，在 Steam 验证游戏文件前先检查启动选项。") : "";
            Notice(ex.Message + extra, true);
        }
        busy = false;
        Scan();
    }
}
