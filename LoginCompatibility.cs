using System;
using System.IO;
using System.Management;
using System.Security;
using System.Text.RegularExpressions;
using Microsoft.Win32;

// Read only the compatibility flags of the selected game's executable.
// A packaged setup window and Explorer can see different HKCU values.
internal static class LoginCompatibility
{
    const string Layers = @"Software\Microsoft\Windows NT\CurrentVersion\AppCompatFlags\Layers";

    internal static bool RequiresAdmin(string value)
    {
        return !String.IsNullOrEmpty(value) &&
            Regex.IsMatch(value, @"(?:^|\s)RUNASADMIN(?:$|\s)", RegexOptions.IgnoreCase | RegexOptions.CultureInvariant);
    }

    static bool DesktopRequiresAdmin(string game)
    {
        try
        {
            using (var provider = new ManagementClass(@"root\default:StdRegProv"))
            using (var query = provider.GetMethodParameters("GetStringValue"))
            {
                query["hDefKey"] = 0x80000001u; // Current user
                query["sSubKeyName"] = Layers;
                query["sValueName"] = game;
                var options = new InvokeMethodOptions { Timeout = TimeSpan.FromSeconds(3) };
                using (var result = provider.InvokeMethod("GetStringValue", query, options))
                    return Convert.ToUInt32(result["ReturnValue"]) == 0 && RequiresAdmin(result["sValue"] as string);
            }
        }
        catch (ManagementException) { }
        catch (System.Runtime.InteropServices.COMException) { }
        catch (UnauthorizedAccessException) { }
        catch (SecurityException) { }
        // If WMI is unavailable, the regular registry checks and Windows launch policy still apply.
        return false;
    }

    internal static string Problem(string gamePath, bool chinese)
    {
        if (String.IsNullOrEmpty(gamePath) || !Path.IsPathRooted(gamePath) ||
            !String.Equals(Path.GetFileName(gamePath), "BongoCat.exe", StringComparison.OrdinalIgnoreCase) ||
            !File.Exists(gamePath))
            return chinese ? "未找到 BongoCat.exe。请检查 Steam 安装目录。" : "BongoCat.exe is missing. Check the game's Steam library.";
        string game = Path.GetFullPath(gamePath);
        if (RequiresAdmin(Registry.GetValue(@"HKEY_LOCAL_MACHINE\" + Layers, game, null) as string) ||
            RequiresAdmin(Registry.GetValue(@"HKEY_CURRENT_USER\" + Layers, game, null) as string) ||
            DesktopRequiresAdmin(game))
            return chinese
                ? "游戏要求管理员权限，登录启动会失败（740）。请在 Steam 中浏览本地文件，右键 BongoCat.exe → 属性 → 兼容性，取消勾选“以管理员身份运行此程序”，再重试。请保留 Windows 用户账户控制。"
                : "The game requires elevation (740). In Steam, browse local files. Right-click BongoCat.exe, select Properties > Compatibility and clear Run this program as an administrator. Keep Windows User Account Control on.";
        return "";
    }
}
