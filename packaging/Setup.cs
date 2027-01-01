using System;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Globalization;
using System.Reflection;
using System.Runtime.InteropServices;
using System.Threading;
using System.Threading.Tasks;
using System.Windows.Forms;

[assembly: AssemblyTitle("Bongo Cat Hover Setup")]
[assembly: AssemblyProduct("Bongo Cat Hover")]
[assembly: AssemblyDescription("Install or restore the unofficial Steam hover setting for Windows")]
[assembly: AssemblyVersion("2.2.0.0")]
[assembly: AssemblyFileVersion("2.2.0.0")]

internal sealed class SetupWindow : Form
{
    static readonly Color Ink = Color.FromArgb(26, 39, 63);
    static readonly Color Muted = Color.FromArgb(67, 83, 106);
    static readonly Color Accent = Color.FromArgb(32, 83, 177);
    readonly Button language, go, cancel, signIn;
    readonly Label introduction, note;
    readonly RadioButton install, manual, disable, restore;
    readonly Label[] detail = new Label[4];
    readonly RadioButton[] choices = new RadioButton[4];
    bool working, completed;
    string T(string en, string zh) { return SetupEngine.T(en, zh); }
    Label Caption(string text, int x, int y, int w, int h, float size, Color color, bool bold)
    {
        var l = new Label { Text = text, Location = new Point(x, y), Size = new Size(w, h),
            Font = new Font("Segoe UI", size, bold ? FontStyle.Bold : FontStyle.Regular),
            ForeColor = color, TextAlign = ContentAlignment.MiddleLeft, UseMnemonic = false };
        Controls.Add(l);
        return l;
    }
    Button ButtonAt(int x, int y, int w, bool primary)
    {
        var b = new Button { Location = new Point(x, y), Size = new Size(w, 36),
            FlatStyle = FlatStyle.Flat, BackColor = primary ? Accent : Color.White,
            ForeColor = primary ? Color.White : Ink, Cursor = Cursors.Hand,
            Font = new Font("Segoe UI", 10, primary ? FontStyle.Bold : FontStyle.Regular) };
        b.FlatAppearance.BorderColor = primary ? Accent : Color.FromArgb(194, 205, 221);
        Controls.Add(b);
        return b;
    }
    RadioButton Choice(int i)
    {
        int y = 129 + i * 66;
        var r = new RadioButton { Location = new Point(32, y), Size = new Size(560, 27),
            Font = new Font("Segoe UI", 10.5f, FontStyle.Bold), Cursor = Cursors.Hand };
        Controls.Add(r);
        choices[i] = r;
        detail[i] = Caption("", 50, y + 25, 550, 26, 9.5f, Muted, false);
        detail[i].Click += delegate { r.Checked = true; };
        detail[i].Cursor = Cursors.Hand;
        r.CheckedChanged += delegate { if (r.Checked) UpdateLabels(); };
        return r;
    }
    internal SetupWindow(bool chinese)
    {
        SetupEngine.Chinese = chinese;
        ClientSize = new Size(632, 522);
        FormBorderStyle = FormBorderStyle.FixedDialog;
        MaximizeBox = false;
        StartPosition = FormStartPosition.CenterScreen;
        BackColor = Color.White;
        ForeColor = Ink;
        Icon = Icon.ExtractAssociatedIcon(Application.ExecutablePath);
        SuspendLayout();
        var logo = new PictureBox { Location = new Point(31, 27), Size = new Size(42, 42),
            SizeMode = PictureBoxSizeMode.Zoom, Image = Icon.ToBitmap() };
        Controls.Add(logo);
        Caption("Bongo Cat Hover", 82, 22, 260, 48, 19, Ink, true);
        Caption("v2.2", 342, 28, 75, 40, 12, Accent, true);
        language = ButtonAt(483, 28, 117, false);
        language.Click += delegate { SetupEngine.Chinese = !SetupEngine.Chinese; UpdateLabels(); };
        introduction = Caption("", 29, 75, 578, 44, 10, Muted, false);
        install = Choice(0);
        manual = Choice(1);
        disable = Choice(2);
        restore = Choice(3);
        note = Caption("", 30, 393, 574, 49, 9.5f, Muted, false);
        Controls.Add(new Panel { BackColor = Color.FromArgb(221, 227, 236), Location = new Point(0, 448),
                                 Size = new Size(632, 1) });
        signIn = ButtonAt(31, 466, 207, false);
        signIn.Click += delegate { ManageLogin(); };
        cancel = ButtonAt(274, 466, 106, false);
        go = ButtonAt(394, 466, 206, true);
        cancel.Click += delegate { Close(); };
        go.Click += delegate { Run(); };
        FormClosing += delegate(object sender, FormClosingEventArgs e) {
            if (working && e.CloseReason == CloseReason.UserClosing) e.Cancel = true;
        };
        CancelButton = cancel;
        AcceptButton = go;
        install.Checked = true;
        AutoScaleDimensions = new SizeF(96, 96);
        AutoScaleMode = AutoScaleMode.Dpi;
        ResumeLayout();
        AutoScroll = true;
        MaximumSize = Screen.FromPoint(Cursor.Position).WorkingArea.Size;
    }
    void UpdateLabels()
    {
        Text = T("Bongo Cat Hover · Setup", "Bongo Cat Hover · 安装与还原");
        language.Text = T("简体中文", "English");
        introduction.Text = T("An unofficial tool for Bongo Cat on Steam. At launch it backs up the original game file, enables hover transparency if needed and exits.",
            "适用于 Steam 版 Bongo Cat 的非官方工具。启动时按需备份并修改游戏文件，开启悬停半透明后立即退出。");
        install.Text = T("Install or repair", "安装或修复");
        detail[0].Text = T("Set the launch option for Bongo Cat automatically. Exit Steam and the game first.",
            "自动设置 Bongo Cat 的启动选项。请先退出游戏和 Steam。");
        manual.Text = T("Set up manually", "手动设置");
        detail[1].Text = T("Keep Steam open. Install the launcher and copy the option into Steam yourself.",
            "保持 Steam 运行。安装启动器后，手动复制启动选项到游戏属性。");
        disable.Text = T("Disable checks", "停用检查");
        detail[2].Text = T("Remove this tool’s Steam option and sign-in shortcut. Keep the hover setting.",
            "移除本工具的 Steam 启动选项和登录快捷方式，保留当前悬停设置。");
        restore.Text = T("Restore original", "还原原版");
        detail[3].Text = T("Disable checks and restore the game file using a matching backup.",
            "停用检查，并使用校验匹配的备份还原游戏文件。");
        note.Text = manual.Checked ?
            T("Keep any existing launch options. The tool never closes Steam or your games.",
              "请保留已有启动参数。工具不会关闭 Steam 或任何游戏。") :
            T("Exit Bongo Cat and Steam before continuing. Other games’ launch options stay unchanged. Keep the backups in Documents.",
              "继续前请退出 Bongo Cat 和 Steam。其他游戏的启动选项保持不变。请保留“文档”中的备份。");
        signIn.Text = T("Windows sign-in…", "Windows 登录启动…");
        cancel.Text = completed ? T("Done", "完成") : T("Cancel", "取消");
        go.Text = install.Checked ? T("Install or repair", "安装或修复") :
                  manual.Checked ? T("Install launcher", "安装启动器") :
                  disable.Checked ? T("Disable checks", "停用检查") : T("Restore original", "还原原版");
    }
    void ManageLogin()
    {
        if (working) return;
        using (var dialog = new Form {
            Text = T("Windows sign-in", "Windows 登录启动"), ClientSize = new Size(572, 296),
            StartPosition = FormStartPosition.CenterParent, FormBorderStyle = FormBorderStyle.FixedDialog,
            MaximizeBox = false, MinimizeBox = false, BackColor = Color.White, ForeColor = Ink })
        {
            var title = new Label { Bounds = new Rectangle(22, 19, 530, 36),
                Font = new Font("Segoe UI", 13, FontStyle.Bold),
                Text = T("Start Bongo Cat when you sign in", "登录 Windows 后启动 Bongo Cat") };
            var help = new Label { Bounds = new Rectangle(23, 63, 526, 164),
                Font = new Font("Segoe UI", 10), ForeColor = Muted,
                Text = T("Install this version and set Steam to start with Windows. The shortcut waits for Steam, checks hover transparency, starts the game and exits.\r\n\r\nRight-click BongoCat.exe and open Properties → Compatibility. Clear “Run this program as an administrator”. Removing the shortcut keeps your Steam launch options.",
                         "请先安装此版本，并将 Steam 设为随 Windows 启动。启用后会为当前账户添加快捷方式，登录时等待 Steam 启动，检查悬停半透明设置，启动游戏后退出。\r\n\r\n请在 BongoCat.exe 的“属性 → 兼容性”中取消勾选“以管理员身份运行此程序”。移除登录快捷方式会保留 Steam 启动选项。") };
            var enable = new Button { Bounds = new Rectangle(23, 238, 161, 36), Text = T("Enable", "启用"),
                Font = new Font("Segoe UI", 10, FontStyle.Bold), FlatStyle = FlatStyle.Flat,
                ForeColor = Color.White, BackColor = Accent, DialogResult = DialogResult.Yes };
            var remove = new Button { Bounds = new Rectangle(194, 238, 200, 36), Text = T("Remove shortcut", "移除登录快捷方式"),
                Font = new Font("Segoe UI", 10), DialogResult = DialogResult.No };
            var back = new Button { Bounds = new Rectangle(424, 238, 125, 36), Text = T("Cancel", "取消"),
                Font = new Font("Segoe UI", 10), DialogResult = DialogResult.Cancel };
            dialog.Controls.AddRange(new Control[] { title, help, back, enable, remove });
            dialog.CancelButton = back;
            dialog.AutoScaleDimensions = new SizeF(96, 96);
            dialog.AutoScaleMode = AutoScaleMode.Dpi;
            DialogResult answer = dialog.ShowDialog(this);
            if (answer == DialogResult.Yes || answer == DialogResult.No)
                Run(answer == DialogResult.Yes ? "login-on" : "login-off");
        }
    }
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
    async void Run(string loginAction = null)
    {
        if (working) return;
        string action = loginAction ?? (install.Checked ? "install" : manual.Checked ? "manual" : disable.Checked ? "disable" : "restore");
        if (action == "restore" && MessageBox.Show(this,
            T("Remove this tool’s Steam option and sign-in shortcut, and restore the original game file?",
              "是否移除本工具的 Steam 启动选项和登录快捷方式，并还原原版游戏文件？"),
            Text, MessageBoxButtons.OKCancel, MessageBoxIcon.Question) != DialogResult.OK) return;
        working = true;
        foreach (var r in choices) r.Enabled = false;
        foreach (var l in detail) l.Enabled = false;
        go.Enabled = cancel.Enabled = language.Enabled = signIn.Enabled = false;
        go.Text = T("Working…", "正在处理…");
        try
        {
            var engine = new SetupEngine();
            string result = await Task.Run(() => engine.Apply(action));
            if (action == "manual") ShowOption(engine, result);
            else MessageBox.Show(this, result + (loginAction == null ? "\r\n\r\n" + engine.Home : ""),
                                 Text, MessageBoxButtons.OK, MessageBoxIcon.Information);
            completed = true;
        }
        catch (Exception ex)
        {
            string extra = action == "restore" ?
                T("\r\n\r\nChecks may already be disabled. Keep the backups. Check Launch Options before verifying files in Steam.",
                  "\r\n\r\n启动检查可能已停用。请保留备份，在 Steam 验证游戏文件前先检查启动选项。") : "";
            MessageBox.Show(this, ex.Message + extra, Text, MessageBoxButtons.OK, MessageBoxIcon.Warning);
        }
        finally
        {
            working = false;
            foreach (var r in choices) r.Enabled = true;
            foreach (var l in detail) l.Enabled = true;
            go.Enabled = cancel.Enabled = language.Enabled = signIn.Enabled = true;
            UpdateLabels();
            if (completed) { AcceptButton = cancel; cancel.Focus(); }
        }
    }
    [STAThread]
    static void Main()
    {
        Application.EnableVisualStyles();
        Application.SetCompatibleTextRenderingDefault(false);
        bool created;
        using (var single = new Mutex(true, @"Local\BongoCatHover3419430.Setup", out created))
        {
            if (!created) { MessageBox.Show("Setup is already open. / 安装程序已打开。"); return; }
            Application.Run(new SetupWindow(CultureInfo.CurrentUICulture.TwoLetterISOLanguageName == "zh"));
        }
    }
}
