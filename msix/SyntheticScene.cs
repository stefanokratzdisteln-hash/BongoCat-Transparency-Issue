// CI-only input for BongoCatLayout.Locate. No game files are read or embedded.
// These sparse records model just the fields inspected by the locator. They
// cannot be played in Unity and must never be shipped in the application.
using System;
using System.IO;
using System.Text;

internal static class SyntheticScene
{
    const string HoverId = "B294CC0DE49E75C12BE5BA4305EEB4D3";
    const string HoverSchema = "203FD4BB2E811307FD5616246A700EB4";
    const string ToggleId = "659B5B91A198AEB8D2B809F4AD74561C";
    const string ToggleSchema = "97284146EA3C43B942F8476B7C16F9A1";
    const string DropdownId = "A047E318B5F150166CF2C724A3DBF5CD";
    const string ObjectSchema = "86E34EB8EE7642B089FB98C9D81DD9B0";
    const string ScriptSchema = "1EF11ACA485740F58970222CE928D7E9";
    const string Setting = "TranslucentOnHoverSetting";
    const string Toggle = "ToggleGameObject";
    const string Globals = "globalgamemanagers.assets";

    // Arbitrary IDs for this fixture only. Scene IDs and script IDs are independent.
    const long Parent = 19, Hover = 27, Mark = 35, Switch = 48, Menu = 56;
    const long SettingScript = 102, ToggleScript = 107;

    static void Align(BinaryWriter w, int boundary)
    {
        while (w.BaseStream.Position % boundary != 0) w.Write((byte)0);
    }
    static void CString(BinaryWriter w, string value)
    {
        w.Write(Encoding.ASCII.GetBytes(value));
        w.Write((byte)0);
    }
    static void Text(BinaryWriter w, string value)
    {
        w.Write(value.Length);
        w.Write(Encoding.ASCII.GetBytes(value));
        Align(w, 4);
    }
    static void Hex(BinaryWriter w, string value)
    {
        for (int i = 0; i < value.Length; i += 2)
            w.Write(Convert.ToByte(value.Substring(i, 2), 16));
    }
    static void Schema(BinaryWriter w, int type, short index, string id, string hash)
    {
        w.Write(type);
        w.Write((byte)0);
        w.Write(index);
        if (id != null) Hex(w, id);
        Hex(w, hash);
    }
    static void Pointer(BinaryWriter w, long id, int file = 0)
    {
        w.Write(file);
        w.Write(id);
    }
    static void Object(BinaryWriter meta, BinaryWriter data, long id, int type, Action<BinaryWriter> write)
    {
        Align(data, 8);
        long start = data.BaseStream.Position;
        write(data);
        meta.Write(id);
        meta.Write(start);
        meta.Write((int)(data.BaseStream.Position - start));
        meta.Write(type);
    }
    static void Script(BinaryWriter w, string name, string hash)
    {
        Text(w, name);
        w.Write(0);
        Hex(w, hash);
        Text(w, name);
        Text(w, "");
        Text(w, "Assembly-CSharp");
    }
    static void Owner(BinaryWriter w, long component, string name, bool active)
    {
        w.Write(1);
        Pointer(w, component);
        w.Write(0);
        Text(w, name);
        w.Write((ushort)0);
        w.Write(active);
    }
    static void Component(BinaryWriter w, long owner, long script)
    {
        Pointer(w, owner);
        w.Write(1);
        Pointer(w, script, 1);
        w.Write(0);
    }
    static void HoverFields(BinaryWriter w, bool enabled)
    {
        Component(w, Parent, SettingScript);
        Pointer(w, Switch);
        w.Write(6);
        foreach (float timeout in new float[] { 1, 2, 3, 5, 8, 10 }) w.Write(timeout);
        Pointer(w, Menu);
        w.Write(2);
        Text(w, "GUID:5316acd6001e3214c9e3fa59b81b807f");
        w.Write(23L);
        w.Write(new byte[20]);
        w.Write(enabled ? 1 : 0);
        w.Write(2);
        w.Write(0);
    }
    static void Dropdown(BinaryWriter w)
    {
        long start = w.BaseStream.Position;
        w.Write(new byte[396]);
        Pointer(w, Hover);
        Text(w, Setting + ", Assembly-CSharp");
        Text(w, "SetTranslucentDuration");
        w.Write(new byte[560 - (int)(w.BaseStream.Position - start)]);
    }
    static void BigEndian(BinaryWriter w, int value)
    {
        w.Write(System.Net.IPAddress.HostToNetworkOrder(value));
    }
    static byte[] Make(bool globals, bool enabled)
    {
        using (var file = new MemoryStream())
        using (var body = new MemoryStream())
        using (var meta = new BinaryWriter(file))
        using (var data = new BinaryWriter(body))
        {
            meta.Write(new byte[48]);
            CString(meta, "6000.0.0f1");
            meta.Write(19);
            meta.Write(false);
            if (globals)
            {
                meta.Write(1);
                Schema(meta, 115, -1, null, ScriptSchema);
                meta.Write(2);
                Align(meta, 4);
                Object(meta, data, SettingScript, 0, w => Script(w, Setting, HoverSchema));
                Object(meta, data, ToggleScript, 0, w => Script(w, Toggle, ToggleSchema));
                meta.Write(0);
                meta.Write(0);
            }
            else
            {
                meta.Write(4);
                Schema(meta, 1, -1, null, ObjectSchema);
                Schema(meta, 114, 0, HoverId, HoverSchema);
                Schema(meta, 114, 1, ToggleId, ToggleSchema);
                Schema(meta, 114, -1, DropdownId, new string('0', 32));
                meta.Write(5);
                Align(meta, 4);
                Object(meta, data, Parent, 0, w => Owner(w, Hover, "TranslucentOnHover", true));
                Object(meta, data, Hover, 1, w => HoverFields(w, enabled));
                Object(meta, data, Mark, 0, w => Owner(w, Switch, "Checkmark", enabled));
                Object(meta, data, Switch, 2, w => { Component(w, Mark, ToggleScript); w.Write(0); });
                Object(meta, data, Menu, 3, Dropdown);
                meta.Write(2);
                Pointer(meta, SettingScript, 1);
                Pointer(meta, ToggleScript, 1);
                meta.Write(1);
                CString(meta, "");
                meta.Write(new byte[20]);
                CString(meta, Globals);
            }
            meta.Write(0);
            CString(meta, "");
            int metadataSize = (int)file.Position - 48;
            Align(meta, 16);
            int start = (int)file.Position;
            meta.Write(body.ToArray());
            file.Position = 8;
            BigEndian(meta, 22);
            file.Position = 20;
            BigEndian(meta, metadataSize);
            BigEndian(meta, 0);
            BigEndian(meta, (int)file.Length);
            BigEndian(meta, 0);
            BigEndian(meta, start);
            return file.ToArray();
        }
    }
    static void Save(string dir, string name, byte[] content)
    {
        using (var file = new FileStream(Path.Combine(dir, name), FileMode.CreateNew, FileAccess.Write, FileShare.None))
            file.Write(content, 0, content.Length);
    }
    static int Main(string[] args)
    {
        try
        {
            if (args.Length != 1 || !System.Text.RegularExpressions.Regex.IsMatch(args[0], @"^[A-Za-z]:[\\/]"))
                throw new ArgumentException("Supply an absolute path to a new BongoCat_Data fixture directory.");
            var dir = new DirectoryInfo(Path.GetFullPath(args[0]).TrimEnd('\\'));
            if (!dir.Exists || dir.Name != "BongoCat_Data" ||
                (dir.Attributes & FileAttributes.ReparsePoint) != 0 || dir.GetFileSystemInfos().Length != 0)
                throw new IOException("Expected an empty BongoCat_Data fixture directory without links.");
            byte[] globals = Make(true, false), off = Make(false, false), on = Make(false, true);
            int[] a = BongoCatLayout.Locate(off, globals), b = BongoCatLayout.Locate(on, globals);
            if (a.Length != 2 || b.Length != 2 || a[0] == a[1] || a[0] != b[0] || a[1] != b[1] || off.Length != on.Length)
                throw new InvalidDataException("The synthetic scene layouts disagree.");
            for (int i = 0; i < off.Length; ++i)
                if ((i == a[0] || i == a[1]) ? (off[i] != 0 || on[i] != 1) : off[i] != on[i])
                    throw new InvalidDataException("Expected only the setting and checkmark to differ.");
            Save(dir.FullName, "level0", off);
            Save(dir.FullName, Globals, globals);
            Save(dir.FullName, "enabled.expected", on);
            Console.WriteLine("PASS synthetic disabled/enabled scenes contain exactly two located differences.");
            return 0;
        }
        catch (Exception e) { Console.Error.WriteLine(e.Message); return 1; }
    }
}
