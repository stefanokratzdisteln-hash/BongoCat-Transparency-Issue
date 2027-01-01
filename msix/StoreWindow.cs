using System;
using System.Diagnostics;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.IO;
using System.Threading.Tasks;
using System.Windows.Forms;
using Windows.ApplicationModel;

internal sealed class StoreWindow : Form
{
    static readonly Color Ink = Color.FromArgb(19, 43, 74);
    static readonly Color Secondary = Color.FromArgb(63, 85, 107);
    static readonly Color Accent = Color.FromArgb(0, 103, 100);
    static readonly Color Mint = Color.FromArgb(123, 242, 215);
    static readonly Color Canvas = Color.FromArgb(241, 245, 249);
    static readonly Color Line = Color.FromArgb(213, 224, 233);
    float scale;
    static float MonitorScale(float dpi, Rectangle area)
    {
        return Math.Min(dpi/96f, Math.Min((area.Width-28)/944f,(area.Height-76)/600f));
    }
    readonly Icon mark;
    bool chinese, steamPage, signInPage, busy, scanned, compatible, enabled, configured, accountKnown;
    StartupTaskState? signInState;
    string build = "";
    string T(string english, string zh) { return chinese ? zh : english; }
    int D(int value) { return (int)Math.Round(value * scale); }
    Rectangle Box(int x, int y, int w, int h) { return new Rectangle(D(x),D(y),D(w),D(h)); }
    Font Face(float size, bool bold)
    {
        return new Font(chinese ? "Microsoft YaHei UI" : "Segoe UI", size*scale, bold ? FontStyle.Bold : FontStyle.Regular, GraphicsUnit.Pixel);
    }
    Label LabelAt(string text, int x, int y, int w, int h, float size, Color color, bool bold=false)
    {
        var label = new Label { Bounds=Box(x,y,w,h), Text=text, Font=Face(size,bold), ForeColor=color,
            BackColor=Color.Transparent, UseMnemonic=false, TextAlign=ContentAlignment.MiddleLeft };
        Controls.Add(label);
        return label;
    }
    Button ActionAt(string text, int x, int y, int w, int h, Color fill, Color ink, Action action)
    {
        var b = new Button { Text=text, Bounds=Box(x,y,w,h), Font=Face(15,true), ForeColor=ink, BackColor=fill,
            UseVisualStyleBackColor=false, Cursor=Cursors.Hand, FlatStyle=FlatStyle.Flat, UseMnemonic=false, Enabled=!busy };
        b.FlatAppearance.BorderSize = fill==Color.White ? 1 : 0;
        b.FlatAppearance.BorderColor = Color.FromArgb(168,190,202);
        b.FlatAppearance.MouseOverBackColor = fill==Accent ? Color.FromArgb(0,84,82) :
            fill==Mint ? Color.FromArgb(157,253,233) : Color.FromArgb(219,239,242);
        b.Click += delegate { if (!busy) action(); };
        Controls.Add(b);
        return b;
    }
    internal StoreWindow(bool zh)
    {
        chinese = zh;
        using (var g=CreateGraphics()) scale=MonitorScale(g.DpiX, Screen.FromControl(this).WorkingArea);
        AutoScaleMode=AutoScaleMode.None;
        ClientSize=new Size(D(944),D(600));
        FormBorderStyle=FormBorderStyle.FixedSingle;
        MaximizeBox=false;
        BackColor=Canvas;
        Text=StoreIdentity.Title;
        StartPosition=FormStartPosition.CenterScreen;
        DoubleBuffered=true;
        using (var stream=typeof(StoreWindow).Assembly.GetManifestResourceStream("Hover.ico"))
        {
            mark=stream==null ? (Icon)SystemIcons.Application.Clone() : new Icon(stream,new Size(D(44),D(44)));
        }
        Icon=mark;
        FormClosing += delegate(object sender, FormClosingEventArgs e) {
            if (busy && e.CloseReason==CloseReason.UserClosing) e.Cancel=true;
        };
        Shown += delegate { Scan(); };
        Redraw();
    }
    protected override void WndProc(ref Message m)
    {
        // The UI is drawn in design pixels. Rebuild the controls at the destination DPI.
        if (m.Msg==0x02E0 && m.LParam!=IntPtr.Zero && mark!=null && !Disposing && !IsDisposed)
        {
            var r = new int[4];
            System.Runtime.InteropServices.Marshal.Copy(m.LParam,r,0,4);
            var area=Screen.FromRectangle(Rectangle.FromLTRB(r[0],r[1],r[2],r[3])).WorkingArea;
            scale=MonitorScale(m.WParam.ToInt64() & 0xffff,area);
            var size=SizeFromClientSize(new Size(D(944),D(600)));
            SetBounds(Math.Max(area.Left,Math.Min(r[0],area.Right-size.Width)),
                      Math.Max(area.Top,Math.Min(r[1],area.Bottom-size.Height)),size.Width,size.Height);
            Redraw();
            m.Result=IntPtr.Zero;
            return;
        }
        base.WndProc(ref m);
    }
    protected override void Dispose(bool disposing)
    {
        base.Dispose(disposing);
        if (disposing && mark!=null) mark.Dispose();
    }
    protected override void OnPaint(PaintEventArgs e)
    {
        base.OnPaint(e);
        var g=e.Graphics;
        g.SmoothingMode=SmoothingMode.AntiAlias;
        g.FillRectangle(Brushes.White,Box(0,0,944,82));
        g.DrawIcon(mark,Box(30,19,44,44));
        using (var fill=new SolidBrush(Ink)) g.FillRectangle(fill,Box(30,104,884,184));
        using (var pen=new Pen(Line,Math.Max(1,D(1))))
        {
            g.DrawLine(pen,0,D(82),Width,D(82));
            g.FillRectangle(Brushes.White,Box(30,308,884,216));
            g.DrawRectangle(pen,Box(30,308,884,216));
            g.DrawLine(pen,D(54),D(416),D(890),D(416));
        }
        using (var pen=new Pen(Color.FromArgb(24,76,100),D(24)))
            g.DrawEllipse(pen,Box(717,120,132,132));
        using (var pen=new Pen(Color.FromArgb(33,109,125),D(14)))
            g.DrawEllipse(pen,Box(777,164,100,100));
    }
    void Row(bool second,string title,string note,string button,Action action)
    {
        int y=second ? 416 : 308;
        LabelAt(title,56,y+11,592,34,19,Ink,true);
        LabelAt(note,56,y+44,590,52,15,Secondary);
        ActionAt(button,665,y+32,221,44,Color.White,Accent,action);
    }
    internal void ChangePage(bool steam)
    {
        signInPage=false;
        steamPage=steam;
        Redraw();
    }
    internal void ShowSignIn()
    {
        steamPage=false;
        signInPage=true;
        Redraw();
    }
    void SignInControls()
    {
        bool on=signInState==StartupTaskState.Enabled || signInState==StartupTaskState.EnabledByPolicy;
        bool managed=signInState==StartupTaskState.DisabledByPolicy || signInState==StartupTaskState.EnabledByPolicy;
        bool userOff=signInState==StartupTaskState.DisabledByUser;
        string title=!signInState.HasValue ? T("Check Windows startup settings","请检查 Windows 启动设置") :
            on ? T("Launch at sign-in is on","已启用登录启动") : T("Launch at sign-in is off","登录启动已关闭");
        string note=managed ? T("Your organization manages this setting. Contact your administrator to change it.",
            "此设置由你的组织管理。如需更改，请联系管理员。") :
            userOff || !signInState.HasValue ? T("Open Settings → Apps → Startup. Find Hover Transparency Helper, then return here and refresh.",
            "打开 Windows 设置 → 应用 → 启动，找到 Hover Transparency Helper。更改后请返回并刷新。") :
            T("The helper checks hover transparency, starts Bongo Cat and exits. Steam launch options stay unchanged.",
            "登录后检查悬停半透明，启动 Bongo Cat，随后退出。不会改动 Steam 启动选项。");
        LabelAt(T("WINDOWS SIGN-IN","WINDOWS 登录启动"),56,115,640,29,14,Mint,true);
        LabelAt(title,54,145,653,51,32,Color.White,true);
        LabelAt(note,56,204,620,52,16,Color.FromArgb(217,232,244));
        if (signInState==StartupTaskState.Enabled || signInState==StartupTaskState.Disabled)
            ActionAt(on ? T("Disable at sign-in","停用登录启动") : T("Enable at sign-in","启用登录启动"),
                688,174,194,46,Mint,Ink,delegate { ChangeSignIn(!on); });
        else ActionAt(T("Refresh","刷新"),688,174,194,46,Mint,Ink,Scan);
        Row(false,T("Start Steam with Windows","让 Steam 随 Windows 启动"),
            T("Enable Steam in Startup apps. The helper waits up to two minutes for Steam and game updates. Disable any older Bongo Cat startup shortcut.",
            "请在“启动应用”中启用 Steam，并停用旧版 Bongo Cat 启动快捷方式。工具最多等待两分钟，让 Steam 启动或完成游戏更新。"),
            T("Windows settings","Windows 设置"),OpenStartupSettings);
        Row(true,T("Game missing after sign-in?","登录后没有看到猫咪？"),
            T("For error 740, open BongoCat.exe → Properties → Compatibility and clear “Run this program as an administrator”.",
            "遇到错误 740，请在 BongoCat.exe → 属性 → 兼容性中取消勾选“以管理员身份运行此程序”。"),
            T("Troubleshoot","排查问题"),SignInHelp);
    }
    void OpenStartupSettings()
    {
        try { Process.Start(new ProcessStartInfo("ms-settings:startupapps") { UseShellExecute=true }); }
        catch (Exception) { Notice(T("Open Windows Settings → Apps → Startup.","请打开 Windows 设置 → 应用 → 启动。"),true); }
    }
    void SignInHelp()
    {
        Notice(T("Set Steam to start with Windows and sign in. Keep only one login option for Bongo Cat. If you previously installed the GitHub version, disable its startup shortcut first.\r\n\r\nCheck Documents\\BongoCatHover\\store-status.txt for the last launch result. For error 740, browse the game files in Steam. Open BongoCat.exe → Properties → Compatibility and clear “Run this program as an administrator”. If your organization requires elevation, leave sign-in launch off.",
            "请设置 Steam 随 Windows 启动并登录。Bongo Cat 只需保留一个登录启动项。若曾使用 GitHub 版，请先停用其旧启动快捷方式。\r\n\r\n上次启动结果位于“文档”下的 BongoCatHover\\store-status.txt。遇到错误 740，请在 Steam 中浏览游戏文件，打开 BongoCat.exe → 属性 → 兼容性，取消勾选“以管理员身份运行此程序”。若组织要求管理员权限，请保持登录启动关闭。"));
    }
    async void ChangeSignIn(bool enable)
    {
        if (busy) return;
        SetupEngine.Chinese=chinese;
        if (enable && MessageBox.Show(this,T(
            "At Windows sign-in, wait for Steam, back up and enable the two hover settings in BongoCat_Data\\level0 if needed, and launch Bongo Cat? Enable Steam at sign-in separately and disable any older Bongo Cat startup shortcut.",
            "是否在 Windows 登录时等待 Steam，按需备份并开启 BongoCat_Data\\level0 中的两项半透明设置，然后启动 Bongo Cat？请单独启用 Steam 自启动并停用旧版 Bongo Cat 启动快捷方式。"),
            Text,MessageBoxButtons.YesNo,MessageBoxIcon.Question,MessageBoxDefaultButton.Button2)!=DialogResult.Yes) return;
        busy=true;
        Redraw();
        try
        {
            signInState=await SignInTask.Change(enable);
            if ((enable && signInState==StartupTaskState.Disabled) || (!enable && signInState==StartupTaskState.Enabled))
                Notice(T("Windows did not apply this change. Check Settings → Apps → Startup.",
                    "Windows 未应用更改。请检查“设置 → 应用 → 启动”。"),true);
        }
        catch (Exception ex) { Notice(ex.Message,true); }
        finally { busy=false; Redraw(); }
    }
    void Redraw()
    {
        SuspendLayout();
        while (Controls.Count>0) Controls[0].Dispose();
        LabelAt(StoreIdentity.Title,88,12,305,33,19,Ink,true);
        LabelAt(T("Unofficial utility for Bongo Cat on Steam","适用于 Steam 版 Bongo Cat 的非官方工具"),89,43,304,24,14,Secondary);
        bool overview=!steamPage && !signInPage;
        ActionAt(T("Overview","概览"),397,21,107,40,overview?Accent:Canvas,overview?Color.White:Ink,delegate { ChangePage(false); });
        ActionAt(T("Steam setup","Steam 设置"),511,21,129,40,steamPage?Accent:Canvas,steamPage?Color.White:Ink,delegate { ChangePage(true); });
        ActionAt(T("Windows sign-in","登录启动"),647,21,149,40,signInPage?Accent:Canvas,signInPage?Color.White:Ink,ShowSignIn);
        ActionAt(T("简体中文","English"),804,21,110,40,Color.White,Ink,delegate { chinese=!chinese; SetupEngine.Chinese=chinese; Redraw(); });
        if (signInPage) SignInControls();
        else GameControls();
        LabelAt(busy ? T("Working…","处理中…") : T("Can't click the cat? Focus the game and press F4.","无法点击猫咪时，请选中游戏窗口并按 F4。"),32,543,487,34,15,Secondary);
        ActionAt(T("Refresh","刷新"),535,542,116,37,Color.White,Ink,Scan);
        ActionAt(T("Backups","备份目录"),661,542,117,37,Color.White,Ink,Backups);
        ActionAt(T("Help","帮助"),788,542,126,37,Color.White,Ink,HelpText);
        ResumeLayout();
        Invalidate(true);
    }
    void GameControls()
    {
        string caption=steamPage ? T("STEAM LAUNCH OPTIONS","STEAM 启动选项") :
            T("TRANSLUCENT ON HOVER","鼠标悬停时半透明") + (build.Length>0 ? "    /    " + T("BUILD ","构建 ")+build : "");
        string headline=steamPage ?
            (accountKnown ? (configured ? T("Launch check enabled","已启用启动检查") : T("Launch check not linked","尚未关联此应用")) : T("Manual setup available","可使用手动设置")) :
            (!scanned ? T("Checking local files…","正在检查本地文件…") :
             !compatible ? T("Game files unavailable","无法识别游戏文件") :
             enabled ? T("Hover transparency is on","悬停半透明已开启") : T("Hover transparency is off","悬停半透明已关闭"));
        string note=steamPage ? T("Checks once per Steam launch. Remove this option before uninstalling.","每次从 Steam 启动前检查一次。卸载本工具前，请先移除此启动选项。") :
            !compatible && scanned ? T("Install Bongo Cat in Steam, finish updates and run the game once.","请在 Steam 中安装 Bongo Cat，完成更新后先运行一次游戏。") :
            T("Checks two scene settings, saves a backup before changes and opens Steam.","检查两项场景设置，在修改前备份原文件，然后通过 Steam 启动游戏。");
        LabelAt(caption,56,115,640,29,14,Mint,true);
        LabelAt(headline,54,145,653,51,32,Color.White,true);
        LabelAt(note,56,204,620,52,16,Color.FromArgb(217,232,244));
        if (steamPage)
        {
            ActionAt(T("Enable checks","启用启动检查"),688,174,194,46,Mint,Ink,delegate { Confirm("enable"); });
            Row(false,T("Set up manually","手动设置"),T("With Steam open, paste the copied line into Bongo Cat → Properties → Launch Options. Save any previous options first.","保持 Steam 打开，将整行粘贴到 Bongo Cat → 属性 → 启动选项。请先保存原有参数。"),T("Copy launch option","复制启动选项"),CopyOption);
            Row(true,T("Disable before uninstalling","卸载前停用"),T("Close Steam and the game. Remove only this app’s launch option. To undo the file change, use Restore original in Overview.","关闭 Steam 和游戏后，仅移除本工具的启动选项。若要撤销文件修改，请在概览中还原原版。"),T("Disable checks","停用启动检查"),delegate { Confirm("disable"); });
        }
        else
        {
            if (scanned && !compatible)
                ActionAt(T("Check details","查看详情"),688,174,194,46,Mint,Ink,Details);
            else ActionAt(T("Check and play","检查并启动"),688,174,194,46,Mint,Ink,delegate { Confirm("play"); });
            Row(false,T("Check on every Steam launch","每次从 Steam 启动前检查"),T("Use the Steam library or your usual game shortcut. The helper closes after launch and does not run in the background.","通过 Steam 库或原有游戏快捷方式启动。检查完成后工具随即退出，无需后台常驻。"),T("Steam setup","Steam 设置"),delegate { ChangePage(true); });
            Row(true,T("Restore original","还原原版"),T("Close the game first. Restore only if the original matches a verified backup. Your backups will be kept.","请先关闭游戏。仅在原始内容与已验证备份完全一致时还原，备份将保留。"),T("Restore original","还原原版"),delegate { Confirm("restore"); });
        }
    }
    internal bool Ready { get { return scanned && !busy; } }
    void Notice(string msg,bool warning=false)
    {
        MessageBox.Show(this,msg,StoreIdentity.Title,MessageBoxButtons.OK,warning?MessageBoxIcon.Warning:MessageBoxIcon.Information);
    }
    string problem="";
    async void Scan()
    {
        if (busy) return;
        busy=true;
        SetupEngine.Chinese=chinese;
        Redraw();
        try
        {
            try { signInState=await SignInTask.Read(); }
            catch (Exception) { signInState=null; }
            await Task.Run(delegate {
                accountKnown=configured=compatible=false;
                build=problem="";
                var setup=new SetupEngine();
                try { configured=setup.IsConfigured(); accountKnown=true; } catch (Exception) { accountKnown=false; }
                var status=Launcher.StoreCheck(setup,"--status");
                enabled=status.Contains(" | ON | ");
                build=status.Split(' ')[1];
                compatible=true;
            });
        }
        catch (Exception ex) { problem=ex.Message; }
        finally { scanned=true; busy=false; Redraw(); }
    }
    void Details() { Notice(problem + "\r\n\r\n" + T("No changes were made. Check Steam updates, then refresh. Unknown game layouts require a compatible update.","未作更改。请在 Steam 更新完成后刷新。若游戏结构改变，需等待适配版本。"),true); }
    void CopyOption()
    {
        try {
            var setup=new SetupEngine();
            Launcher.StoreCheck(setup,"--status");
            Clipboard.SetText(setup.RequireAlias());
            Notice(T("Paste this into Bongo Cat's Steam launch options only. Remove it before uninstalling or the game may not start.",
                "请仅粘贴到 Bongo Cat 的 Steam 启动选项。卸载前须移除，否则游戏可能无法启动。") + "\r\n\r\n"+setup.Option);
        } catch (Exception ex) { Notice(ex.Message,true); }
    }
    void Backups()
    {
        try {
            string dir=Path.Combine(new SetupEngine().Home,"Backups");
            if (Directory.Exists(dir)) Process.Start(new ProcessStartInfo(
                Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.Windows),"explorer.exe"),
                "\""+dir+"\""){UseShellExecute=true});
            else Notice(T("The first change creates a backup in Documents\\BongoCatHover\\Backups.","首次修改时会在“文档”下的 BongoCatHover\\Backups 创建备份。"));
        } catch (Exception ex) { Notice(ex.Message,true); }
    }
    void HelpText()
    {
        Notice(T("Use only with a local Steam installation of Bongo Cat. You need write access to its data folder. No telemetry is collected.\r\n\r\nIf you already use v1 or v2, disable the previous checker before linking this app. Keep your backups. To remove this app, disable its launch option for each linked Steam account, restore the original, then uninstall in Windows Settings.\r\n\r\nIf the app was removed first, clear only the HoverTransparencyHelper.exe entry in Bongo Cat’s Steam launch options. Verify game files in Steam if needed.",
            "仅适用于本机 Steam 版 Bongo Cat。需能写入游戏数据目录。工具不收集遥测数据。\r\n\r\n若已使用 v1 或 v2，请先停用旧检查器再关联本应用。请保留备份。卸载时，请先逐一停用各 Steam 账户的启动检查，还原原版，再从 Windows 设置中卸载。\r\n\r\n若已先卸载，请在 Bongo Cat 的 Steam 启动选项中仅移除 HoverTransparencyHelper.exe 对应的参数。必要时使用 Steam 验证游戏文件。"));
    }
    async void Confirm(string action)
    {
        if (busy) return;
        string msg;
        switch(action)
        {
            case "play":
                msg=T("Close Bongo Cat first. Back up the original if needed and enable the two hover settings in BongoCat_Data\\level0, then start the game through Steam? This will not change Steam options.",
                    "请先关闭 Bongo Cat。是否在需要时备份原版、开启 BongoCat_Data\\level0 中的两项悬停设置，然后通过 Steam 启动游戏？不会更改 Steam 参数。"); break;
            case "restore":
                msg=T("Restore the original level0 if an exact backup is available? Disable all launch checks first or the next launch may turn the effect back on.",
                    "是否在有完全匹配的备份时还原原始 level0？请先停用所有启动检查，否则下次启动可能再次开启。"); break;
            case "enable":
                msg=T("Close Steam and Bongo Cat first. Add this app to Bongo Cat's launch options for this Steam account? Each launch can back up and change two local level0 settings. Disable this option before removing the app or the game may not start.",
                    "请先退出 Steam 与 Bongo Cat。是否仅为此 Steam 账户的 Bongo Cat 添加启动选项？每次启动可自动备份并修改本机 level0 的两项设置。卸载本应用前须先停用，否则游戏可能无法启动。"); break;
            default:
                msg=T("Close Steam and Bongo Cat first. Remove this app’s launch option for this account? Game files and backups will be kept.",
                    "请先退出 Steam 与 Bongo Cat。是否从当前账户移除本工具的启动选项？游戏文件及备份保持不变。"); break;
        }
        if (MessageBox.Show(this,msg,StoreIdentity.Title,MessageBoxButtons.YesNo,MessageBoxIcon.Question,MessageBoxDefaultButton.Button2)!=DialogResult.Yes) return;
        busy=true;
        Redraw();
        try
        {
            string result=await Task.Run(delegate {
                var setup=new SetupEngine();
                if (action=="enable" || action=="disable") return setup.Configure(action=="enable");
                if (action=="restore")
                {
                    Launcher.StoreCheck(setup,"--restore");
                    return T("The original setting is off. Backups are preserved.","已恢复关闭状态，备份已保留。");
                }
                Launcher.StoreCheck(setup,"--enable");
                return "";
            });
            if (action=="play")
            {
                Process.Start(new ProcessStartInfo("steam://rungameid/3419430") {UseShellExecute=true});
                busy=false;
                Close();
                return;
            }
            Notice(result);
        }
        catch (Exception ex) { Notice(ex.Message,true); }
        busy=false;
        Scan();
    }
}
