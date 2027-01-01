#requires -Version 5.1
# Capture the actual WinForms screens. Run on a desktop >= 150% scaling with a compatible local install.
[CmdletBinding()]
param([Parameter(Mandatory)][string]$BuildFolder,[Parameter(Mandatory)][string]$Destination)
$ErrorActionPreference='Stop'
$exe=@(Get-ChildItem -Path "$BuildFolder\build-*\unpacked\HoverTransparencyHelper.exe")
if ($exe.Count -ne 1) {throw 'Use an output directory from a single MSIX build.'}
$src=@'
using System;
using System.IO;
using System.Drawing;
using System.Reflection;
using System.Windows.Forms;
using System.Diagnostics;
public static class Capture {
    [STAThread] public static int Main(string[] args) {
        Application.EnableVisualStyles();
        Application.SetCompatibleTextRenderingDefault(false);
        var assembly=Assembly.LoadFile(args[0]);
        var type=assembly.GetType("StoreWindow",true);
        const BindingFlags flags=BindingFlags.Instance|BindingFlags.NonPublic;
        var ctor=type.GetConstructor(flags,null,new[]{typeof(bool)},null);
        var ready=type.GetProperty("Ready",flags);
        var page=type.GetMethod("ChangePage",flags);
        var signIn=type.GetMethod("ShowSignIn",flags);
        foreach(bool zh in new[]{false,true}) {
            using(var w=(Form)ctor.Invoke(new object[]{zh})) {
                w.StartPosition=FormStartPosition.Manual;
                w.Location=new Point(-20000,-20000);
                w.ShowInTaskbar=false;
                w.Show();
                var timer=Stopwatch.StartNew();
                while(!(bool)ready.GetValue(w,null)){
                    Application.DoEvents();
                    System.Threading.Thread.Sleep(15);
                    if(timer.ElapsedMilliseconds>30000) throw new Exception("Scan timed out");
                }
                foreach (string screen in new[]{"Overview","Steam","SignIn"}) {
                    if (screen=="SignIn") signIn.Invoke(w,null);
                    else page.Invoke(w,new object[]{screen=="Steam"});
                    w.PerformLayout();
                    w.Refresh();
                    Application.DoEvents();
                    string name=(zh?"zh-CN":"en-US")+"-"+screen+".png";
                    using(var b=new Bitmap(w.ClientSize.Width,w.ClientSize.Height)){
                        using(var full=new Bitmap(w.Width,w.Height)){
                            w.DrawToBitmap(full,new Rectangle(Point.Empty,w.Size));
                            var offset=Point.Subtract(w.PointToScreen(Point.Empty),new Size(w.Left,w.Top));
                            using(var g=Graphics.FromImage(b))g.DrawImageUnscaled(full,-offset.X,-offset.Y);
                        }
                        b.Save(Path.Combine(args[1],name),System.Drawing.Imaging.ImageFormat.Png);
                        Console.WriteLine("{0} {1} x {2}",name,b.Width,b.Height);
                        if(b.Width<1366 || b.Height<768) return 3;
                    }
                }
                w.Close();
            }
        }
        return 0;
    }
}
'@
$dest=[IO.Directory]::CreateDirectory($ExecutionContext.SessionState.Path.GetUnresolvedProviderPathFromPSPath($Destination)).FullName
$dir=$exe[0].Directory.Parent.FullName
[IO.File]::WriteAllText("$dir\Capture.cs",$src)
& "$env:WINDIR\Microsoft.NET\Framework64\v4.0.30319\csc.exe" /nologo /target:exe /platform:x64 /reference:System.Drawing.dll /reference:System.Windows.Forms.dll `
    "/out:$dir\Capture.exe" "/win32manifest:$PSScriptRoot\Desktop.manifest" "$dir\Capture.cs"
if ($LASTEXITCODE) {throw 'Capture compilation failed.'}
& "$dir\Capture.exe" $exe[0].FullName $dest
if ($LASTEXITCODE) {throw 'Capture failed. Verify DPI, working area and the local build.'}
