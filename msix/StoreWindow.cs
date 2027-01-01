using System;
using System.Diagnostics;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.IO;
using System.Threading.Tasks;
using System.Windows.Forms;
#if STANDALONE
using StoreIdentity = DesktopSetup;
using SignInTask = DesktopLogin;
#else
using Windows.ApplicationModel;
#endif

internal sealed partial class StoreWindow : Form
{
    static readonly Color Secondary=PaintKit.Muted, Canvas=PaintKit.Rgb(0x0c0d10);
    static readonly Color Good=PaintKit.Rgb(0x66e6a0), Neutral=PaintKit.Rgb(0xc7cbd6), Warning=PaintKit.Rgb(0xffc478);
    StoreType type;
    Bitmap background;
    readonly PawLight light;
    readonly StoreRipple water;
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
    StoreLabel TextAt(string text,int x,int y,int w,int h,float size,Color color,bool bold=false,bool wrap=false,bool center=false)
    {
        var label=new StoreLabel { Type=type, Bounds=Box(x,y,w,h), Text=text, SizePx=size,
            Font=type.Get(size,bold,chinese), Heavy=bold, ForeColor=color, BackColor=Color.Transparent,
            UseMnemonic=false, AutoSize=false, Wrap=wrap, Center=center, AccessibleName=text };
        Controls.Add(label);
        return label;
    }
    StoreButton ActionAt(string text,int x,int y,int w,int h,Kind look,Symbol glyph,Action action)
    {
        var button=new StoreButton {
            Bounds=Box(x,y,w,h), Text=text, AccessibleName=text, Look=look, Glyph=glyph,
            ScaleFactor=scale, Type=type, Font=type.Get(15,true,chinese), Enabled=scanned && !busy, TabIndex=Controls.Count
        };
        button.Click+=delegate { if(!busy) action(); };
        Controls.Add(button);
        return button;
    }
    internal StoreWindow(bool zh)
    {
        chinese = zh;
        light=new PawLight(this);
        water=new StoreRipple(this);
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
    [System.Runtime.InteropServices.DllImport("dwmapi.dll")]
    static extern int DwmSetWindowAttribute(IntPtr handle,int attribute,ref int value,int size);
    protected override void OnHandleCreated(EventArgs e)
    {
        base.OnHandleCreated(e);
        if(SystemInformation.HighContrast || Environment.OSVersion.Version.Build<22000)return;
        int dark=1, caption=0x00100d0c; // DWM uses COLORREF (BGR).
        DwmSetWindowAttribute(Handle,20,ref dark,4);
        DwmSetWindowAttribute(Handle,35,ref caption,4);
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
        if(!disposing)return;
        light.Dispose();
        water.Dispose();
        if(mark!=null) mark.Dispose();
        if(type!=null) type.Dispose();
        if(background!=null) background.Dispose();
    }
    protected override void OnPaintBackground(PaintEventArgs e)
    {
        if(background==null) base.OnPaintBackground(e);
        else PaintSurface(e.Graphics,e.ClipRectangle);
    }
    // Use identical window coordinates in WM_PAINT, WM_PRINT and each button's
    // private buffer. Only copy the source pixels needed for this paint.
    internal void PaintButtonBase(Graphics g,Rectangle bounds)
    {
        if(background==null) {g.Clear(Canvas);return;}
        var saved=g.Save();
        g.TranslateTransform(-bounds.X,-bounds.Y);
        PaintSurface(g,bounds);
        g.Restore(saved);
    }
    void PaintSurface(Graphics g,Rectangle region)
    {
        region.Intersect(ClientRectangle);
        if(region.Width<=0 || region.Height<=0) return;
        g.DrawImage(background,region,region,GraphicsUnit.Pixel);
    }
    // The transparent labels and native buttons share this cached surface.
    // A repaint of a hovered button never needs to regenerate the gradients.
    void DrawSurface()
    {
        if(background!=null) background.Dispose();
        background=new Bitmap(D(944),D(600),System.Drawing.Imaging.PixelFormat.Format32bppPArgb);
        using(var g=Graphics.FromImage(background))
        {
            g.Clear(Canvas);
            g.SmoothingMode=SmoothingMode.AntiAlias;
            g.ScaleTransform(scale,scale);
            // Leave the main content on one surface. The light is confined to the preview.
            using(var cloud=new GraphicsPath())
            {
                cloud.AddEllipse(414,-157,712,684);
                using(var ambient=new PathGradientBrush(cloud))
                {
                    ambient.CenterColor=Color.FromArgb(115,116,138,178);
                    ambient.SurroundColors=new[]{Color.FromArgb(0,Canvas)};
                    g.FillPath(ambient,cloud);
                }
            }
            using(var fill=new LinearGradientBrush(new Rectangle(0,0,224,600),
                PaintKit.Rgb(0x202126),PaintKit.Rgb(0x141519),78f))g.FillRectangle(fill,0,0,224,600);
            using(var line=new Pen(Color.FromArgb(20,255,255,255),1))
            {
                g.DrawLine(line,223,0,223,600);
                g.DrawLine(line,24,512,200,512);
            }
            var panel=PawLight.Panel;
            PaintKit.Gradient(g,PaintKit.Rgb(0x222328),PaintKit.Rgb(0x1a1b1f),panel.Left,panel.Top,panel.Width,panel.Height,24,35);
            PaintKit.Outline(g,Color.FromArgb(21,255,255,255),panel.Left,panel.Top,panel.Width,panel.Height,24,1);
            PaintKit.Grain(g,background.Size);
            using(var p=new Pen(PaintKit.Rgb(0x37383d),1))g.DrawLine(p,332,436,880,436);
            PaintKit.Icon(g,signInPage?Symbol.Settings:steamPage?Symbol.Copy:Symbol.Steam,Secondary,288,378,24);
            PaintKit.Icon(g,signInPage?Symbol.Tools:steamPage?Symbol.Login:Symbol.Undo,Secondary,288,470,24);
        }
        light.Reset(scale,background);
        water.Reset(scale,background);
    }
    void Row(bool second,string title,string note,string button,Action action)
    {
        int rowHeight=PawLight.Panel.Height/2;
        int y=PawLight.Panel.Top+(second?rowHeight:0);
        bool overview=!steamPage && !signInPage;
        int width=overview?(chinese?160:184):(chinese?128:164);
        int height=overview?48:36;
        var b=ActionAt(button,880-width,y+(rowHeight-height)/2,width,height,
            overview?Kind.OverviewAction:Kind.Row,Symbol.None,action);
        b.Name=second?"row2":"row1";
        var heading=new StoreHeading(type,scale,title,note,b) {
            Bounds=Box(332,y+8,532-width,77),Name=b.Name+"Heading" };
        Controls.Add(heading);
        b.Light=light;
        light.Track(b);
        light.Track(heading);
    }
    void Hero(string state,Color color,string title,string note,string button,Action action,Symbol symbol,
        bool? toggle=null,bool keepNote=false)
    {
        string status=busy?T("Working…","处理中…"):state;
        bool message=keepNote || !scanned || busy || (steamPage && !accountKnown);
        var b=ActionAt(button,toggle.HasValue?262:272,message?240:218,chinese?160:192,44,
            toggle.HasValue?Kind.Toggle:Kind.Primary,symbol,action);
        b.Name="hero";
        if(toggle.HasValue)
        {
            b.On=toggle.Value;
            b.Text=signInPage?T("Automatic launch","自动启动"):T("Automatic checks","自动检查");
        }
        var heading=new StoreHeading(type,scale,title,note,b,status,busy?Neutral:color,!busy && keepNote) {
            Bounds=Box(271,96,376,message?136:120),Name="heroHeading",ShowMessage=message };
        Controls.Add(heading);
        Symbol page=signInPage?Symbol.Login:steamPage?Symbol.Steam:Symbol.Overview;
        var art=new StoreArt(Box(651,84,266,228),page,page==Symbol.Overview?
            T("Move the pointer here to preview transparency","将鼠标移到这里预览半透明效果"):title);
        Controls.Add(art);
        water.Track(heading);
        water.Track(art);
    }
    internal void ChangePage(bool steam)
    {
        signInPage=false;
        steamPage=steam;
        Redraw();
        ActiveControl=Controls[steam?"steam":"home"];
    }
    internal void ShowSignIn()
    {
        steamPage=false;
        signInPage=true;
        Redraw();
        ActiveControl=Controls["login"];
    }
    void SignInControls()
    {
        bool on=signInState==StartupTaskState.Enabled || signInState==StartupTaskState.EnabledByPolicy;
        bool managed=signInState==StartupTaskState.DisabledByPolicy || signInState==StartupTaskState.EnabledByPolicy;
        bool available=signInState==StartupTaskState.Enabled || signInState==StartupTaskState.Disabled;
        string status=managed ? (on?T("On · Managed","已开启 · 由组织管理"):T("Off · Managed","已关闭 · 由组织管理")) : !signInState.HasValue ?
            T("Check Windows settings","请检查系统设置") : on?T("On","已开启"):T("Off","已关闭");
        string note=managed ? T("Your organization manages this setting. Contact your administrator to change it.",
            "此项由你的组织管理。如需更改，请联系管理员。") :
            !available ? T("Check this app in Windows Startup apps, then return here and refresh.",
            "请在 Windows 启动应用中检查本工具，\n然后返回这里刷新。") :
            T("Check the hover setting and start the game without changing Steam launch options.",
            "登录后检查悬停设置并启动游戏。不会改动 Steam 启动选项。");
#if STANDALONE
        if(signInState==StartupTaskState.DisabledByUser)
        {
            status=T("Different startup shortcut","已有其他启动快捷方式");
            note=T("Check Bongo Cat (Steam).lnk in shell:startup. It won't be replaced.",
                "请检查 shell:startup 中的 Bongo Cat (Steam).lnk。工具将保留原文件。");
        }
#endif
        Hero(status,on?Good:available?Neutral:Warning,T("Launch at sign-in","登录时启动 Bongo Cat"),note,
            !available?T("Refresh","刷新"):on?T("Disable at sign-in","停用登录启动"):T("Enable at sign-in","启用登录启动"),
            delegate {if(available)ChangeSignIn(!on);else Scan();},available?Symbol.None:Symbol.Refresh,
            available?(bool?)on:null,keepNote:!available);
        Row(false,T("Start Steam with Windows","让 Steam 随 Windows 启动"),
            T("Enable Steam and turn off any older Bongo Cat shortcut. The helper waits up to two minutes.",
            "启用 Steam，停用旧的猫咪启动项。工具最多等待两分钟。"),
            T("Windows settings","Windows 设置"),OpenStartupSettings);
        Row(true,T("Missing after sign-in?","登录后没看到猫咪？"),
            T("For error 740, check whether BongoCat.exe requires administrator access.",
            "若出现错误 740，请检查游戏是否要求管理员权限。"),
            T("Troubleshoot","排查问题"),SignInHelp);
    }
    void OpenStartupSettings()
    {
        try { Process.Start(new ProcessStartInfo("ms-settings:startupapps") { UseShellExecute=true }); }
        catch (Exception) { Notice(T("Open Windows Settings → Apps → Startup.","请打开 Windows 设置 → 应用 → 启动。"),true); }
    }
#if !STANDALONE
    void SignInHelp()
    {
        Notice(T("Set Steam to start with Windows and sign in. Keep only one login option for Bongo Cat. If you previously installed the GitHub version, disable its startup shortcut first.\r\n\r\nCheck Documents\\BongoCatHover\\store-status.txt for the last launch result. For error 740, browse the game files in Steam. Open BongoCat.exe → Properties → Compatibility and clear “Run this program as an administrator”. If your organization requires elevation, leave sign-in launch off.",
            "请设置 Steam 随 Windows 启动并登录。Bongo Cat 只需保留一个登录启动项。若曾使用 GitHub 版，请先停用其旧启动快捷方式。\r\n\r\n上次启动结果位于“文档”下的 BongoCatHover\\store-status.txt。遇到错误 740，请在 Steam 中浏览游戏文件，打开 BongoCat.exe → 属性 → 兼容性，取消勾选“以管理员身份运行此程序”。若组织要求管理员权限，请保持登录启动关闭。"));
    }
#endif
    async void ChangeSignIn(bool enable)
    {
        if (busy) return;
        SetupEngine.Chinese=chinese;
        if (enable && MessageBox.Show(this,T(
            "At Windows sign-in, wait for Steam, back up and enable the two hover settings in BongoCat_Data\\level0 if needed, and launch Bongo Cat? The tray menu closes with the game. Enable Steam at sign-in separately and disable any older Bongo Cat startup shortcut.",
            "是否在 Windows 登录时等待 Steam，按需备份并开启 BongoCat_Data\\level0 中的两项半透明设置，然后启动 Bongo Cat？托盘菜单随游戏退出。请单独启用 Steam 自启动并停用旧版 Bongo Cat 启动快捷方式。"),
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
    static void RevealOnFocus(StoreButton button,StoreLabel text)
    {
        text.Visible=false;
        button.MouseEnter+=delegate { text.Visible=true; };
        button.MouseLeave+=delegate { text.Visible=button.KeyboardFocus; };
        button.GotFocus+=delegate { text.Visible=button.KeyboardFocus; };
        button.LostFocus+=delegate { text.Visible=false; };
    }
    string lastFocus;
    void Redraw()
    {
        bool overview=!steamPage && !signInPage;
        if(ActiveControl!=null && !busy) lastFocus=ActiveControl.Name;
        SuspendLayout();
        try
        {
            while(Controls.Count>0) Controls[0].Dispose();
            if(type!=null)type.Dispose();
            type=new StoreType(scale);
            string home=T("Overview","概览"), steam=T("Steam setup","Steam 设置"), login=T("Windows sign-in","登录启动");
            ActionAt(home,16,19,192,58,overview?Kind.Selected:Kind.Nav,Symbol.Overview,delegate { ChangePage(false); }).Name="home";
            ActionAt(steam,16,83,192,58,steamPage?Kind.Selected:Kind.Nav,Symbol.Steam,delegate { ChangePage(true); }).Name="steam";
            ActionAt(login,16,147,192,58,signInPage?Kind.Selected:Kind.Nav,Symbol.Login,ShowSignIn).Name="login";
            if(!signInPage || signInState==StartupTaskState.Enabled || signInState==StartupTaskState.Disabled)
            {
                var refresh=ActionAt(T("Refresh","刷新"),854,19,58,58,Kind.Refresh,Symbol.Refresh,Scan);
                refresh.Name="refresh";
                // Use the system hover delay. Passing over the button never flashes a label.
                string description=T("Refresh status","刷新状态");
                refresh.AccessibleDescription=description;
                int width=chinese?80:110;
                var tip=TextAt(description,883-width/2,77,width,28,13,
                    SystemInformation.HighContrast?SystemColors.InfoText:PaintKit.Ink,false,false,true);
                tip.Name="refreshTip";
                tip.Tooltip=true;
                tip.Visible=false;
                tip.AccessibleRole=AccessibleRole.ToolTip;
                refresh.MouseHover+=delegate {tip.Visible=refresh.Enabled;};
                refresh.MouseLeave+=delegate {tip.Visible=refresh.KeyboardFocus;};
                refresh.GotFocus+=delegate {tip.Visible=refresh.KeyboardFocus;};
                refresh.LostFocus+=delegate {tip.Visible=false;};
            }
            if(signInPage) SignInControls();
            else GameControls();
            ActionAt(T("Backups","备份目录"),16,400,192,44,Kind.Utility,Symbol.Folder,Backups).Name="backups";
            var help=ActionAt(T("Help","帮助"),16,452,192,44,Kind.Utility,Symbol.Help,HelpText);
            help.Name="help";
            ActionAt(T("简体中文","English"),16,528,192,44,Kind.Utility,Symbol.Language,delegate {
                chinese=!chinese; SetupEngine.Chinese=chinese; Redraw();
            }).Name="language";
            string hint=T("Can't click the cat? Focus the game and press F4.","无法点击猫咪？请选中游戏窗口并按 F4。");
            help.AccessibleDescription=hint;
            RevealOnFocus(help,TextAt(hint,264,545,455,33,14,Secondary));
            if(build.Length>0)
                RevealOnFocus(help,TextAt(T("Build ","构建 ")+build,733,545,171,33,13,Secondary,false,false,true));
            DrawSurface();
            if(!busy && !String.IsNullOrEmpty(lastFocus) && Controls.ContainsKey(lastFocus))
                ActiveControl=Controls[lastFocus];
        }
        finally { ResumeLayout(); }
        Invalidate(true);
    }
    void GameControls()
    {
        if(steamPage)
        {
            bool linked=accountKnown && configured;
            string status=!accountKnown?T("Manual setup","可手动设置"):linked?T("Linked","已关联"):T("Not linked","未关联");
            Hero(status,linked?Good:Neutral,T("Check before launch","启动前检查"),
                T("Check before each Steam launch. A tray icon stays until Bongo Cat exits.",
                  "每次从 Steam 启动前检查悬停设置，托盘图标随游戏退出。"),
                linked?T("Disable checks","停用启动检查"):T("Enable checks","启用启动检查"),
                delegate {Confirm(linked?"disable":"enable");},Symbol.None,accountKnown?(bool?)linked:null);
            Row(false,T("Set up manually","手动设置"),
                T("Save your current launch options. Paste the copied line into Bongo Cat’s Launch Options.",
                "先保存原参数，再粘贴到游戏属性的“启动选项”。"),
                T("Copy launch option","复制启动选项"),CopyOption);
#if STANDALONE
            Row(true,T("Automatic setup","自动设置"),
                T("Close Steam and the game. Installs or updates the launcher for this account.",
                    "退出 Steam 和游戏后，为此账户安装或更新启动器。"),
                T("Install or repair","安装或修复"),delegate { Confirm("enable"); });
#else
            if(accountKnown)
                Row(true,T("Before uninstalling","卸载前准备"),
                    T("Disable checks for each account first. Restore your game files from Overview.",
                      "先为每个账户停用启动检查，再回到概览还原游戏文件。"),
                    T("Overview","概览"),delegate { ChangePage(false); });
            else
                Row(true,T("Disable before uninstalling","卸载前停用"),
                    T("Close Steam and the game. This removes only the helper’s launch option and keeps backups.",
                      "关闭 Steam 和游戏后，只移除本工具的启动选项。"),
                    T("Disable checks","停用启动检查"),delegate { Confirm("disable"); });
#endif
        }
        else
        {
            bool missing=scanned && !compatible;
            string status=!scanned?T("Checking…","检查中…"):missing?T("Game unavailable","游戏不可用"):
                enabled?T("On","已开启"):T("Off","已关闭");
            Hero(status,missing?Warning:enabled?Good:Neutral,T("Hover transparency","鼠标悬停时半透明"),
                missing?T("Install Bongo Cat in Steam, finish updates and run it once. Then refresh here.",
                    "请在 Steam 中完成安装和更新，运行一次游戏后再刷新。"):
                T("Hover over the paw to see how the cat fades.\nMove away to restore full opacity.",
                    "鼠标悬停时猫咪变淡，移开后恢复。\n试试将鼠标移到右侧猫爪上。"),
                missing?T("Check details","查看详情"):scanned && !enabled?T("Enable and play","开启并启动"):T("Check and play","检查并启动"),
                delegate {if(missing)Details();else Confirm("play");},missing?Symbol.Info:Symbol.Play,keepNote:missing);
            Row(false,T("Check before launch","启动前检查"),
                T("Check on each Steam launch and add a tray menu while Bongo Cat runs.",
                    "从 Steam 启动时检查设置，游戏运行期间提供托盘菜单。"),
                T("Steam setup","Steam 设置"),delegate { ChangePage(true); });
            Row(true,T("Game files","游戏文件"),
                T("Close the game first. Restore the matching original and keep the backup.",
                    "请先关闭游戏。仅还原匹配的原始文件，保留备份。"),
                T("Restore original","还原原版"),delegate { Confirm("restore"); });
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
        // The first screen already has the checking message and disabled actions.
        if(scanned) Redraw();
        try
        {
            try { signInState=await SignInTask.Read(); }
            catch (Exception) { signInState=null; }
            await Task.Run(delegate {
                accountKnown=configured=compatible=false;
                build=problem="";
                var setup=new SetupEngine();
                try { configured=setup.IsConfigured(); accountKnown=true; } catch (Exception) { accountKnown=false; }
#if STANDALONE
                var status=Launcher.DesktopCheck(setup,"--status");
#else
                var status=Launcher.StoreCheck(setup,"--status");
#endif
                enabled=status.Contains(" | ON | ");
                build=status.Split(' ')[1];
                compatible=true;
            });
        }
        catch (Exception ex) { problem=ex.Message; }
        finally { scanned=true; busy=false; Redraw(); }
    }
    void Details() { Notice(problem + "\r\n\r\n" + T("No changes were made. Check Steam updates, then refresh. Unknown game layouts require a compatible update.","未作更改。请在 Steam 更新完成后刷新。若游戏结构改变，需等待适配版本。"),true); }
#if !STANDALONE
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
#endif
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
#if !STANDALONE
    void HelpText()
    {
        Notice(T("Right-click the tray icon and choose Exit Bongo Cat to quit. To hide the taskbar button, turn off Taskbar Icon in the game’s Settings → System. To temporarily disable hover, focus the game and press F4.\r\n\r\nUse only with a local Steam installation of Bongo Cat. You need write access to its data folder. No telemetry is collected.\r\n\r\nIf you already use v1 or v2, disable the previous checker before linking this app. Keep your backups. To remove this app, disable its launch option for each linked Steam account, restore the original, then uninstall in Windows Settings.\r\n\r\nIf the app was removed first, clear only the HoverTransparencyHelper.exe entry in Bongo Cat’s Steam launch options. Verify game files in Steam if needed.",
            "右键单击托盘图标，选择「退出 Bongo Cat」即可关闭游戏。如需隐藏任务栏按钮，请在游戏内的「设置 → 系统」取消勾选「任务栏图标」。选中游戏窗口并按 F4 可暂时关闭悬停半透明。\r\n\r\n仅适用于本机 Steam 版 Bongo Cat。需能写入游戏数据目录。工具不收集遥测数据。\r\n\r\n若已使用 v1 或 v2，请先停用旧检查器再关联本应用。请保留备份。卸载时，请先逐一停用各 Steam 账户的启动检查，还原原版，再从 Windows 设置中卸载。\r\n\r\n若已先卸载，请在 Bongo Cat 的 Steam 启动选项中仅移除 HoverTransparencyHelper.exe 对应的参数。必要时使用 Steam 验证游戏文件。"));
    }
    async void Confirm(string action)
    {
        if (busy) return;
        string msg;
        switch(action)
        {
            case "play":
                msg=T("Close Bongo Cat first. Back up and enable the two hover settings in BongoCat_Data\\level0 if needed, then start through Steam? A tray menu stays until the game closes. Steam options stay unchanged.",
                    "请先关闭 Bongo Cat。是否在需要时备份原版、开启 BongoCat_Data\\level0 中的两项悬停设置，然后通过 Steam 启动游戏？托盘菜单随游戏退出。不会更改 Steam 参数。"); break;
            case "restore":
                msg=T("Restore the original level0 if an exact backup is available? Disable all launch checks first or the next launch may turn the effect back on.",
                    "是否在有完全匹配的备份时还原原始 level0？请先停用所有启动检查，否则下次启动可能再次开启。"); break;
            case "enable":
                msg=T("Close Steam and Bongo Cat first. Add launch checks and the in-game tray menu to Bongo Cat for this Steam account? Each launch can back up and change two local level0 settings. Disable this option before removing the app or the game may not start.",
                    "请先退出 Steam 与 Bongo Cat。是否仅为此 Steam 账户的 Bongo Cat 添加启动检查和托盘菜单？每次启动可自动备份并修改本机 level0 的两项设置。卸载本应用前须先停用，否则游戏可能无法启动。"); break;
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
                await Launcher.PlayWithTrayAsync();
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
#endif
}
