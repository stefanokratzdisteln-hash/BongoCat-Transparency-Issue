// Read-only locator for the known Bongo Cat Unity 6 player data layout.
// No hard-coded file offsets, object IDs, writes or loaded game code.
using System;
using System.Collections.Generic;
using System.IO;
using System.Text;

public static class BongoCatLayout
{
    // Unity script IDs and serialized schema hashes, in on-disk byte order.
    const string Hover = "B294CC0DE49E75C12BE5BA4305EEB4D3";
    const string HoverHash = "203FD4BB2E811307FD5616246A700EB4";
    const string Toggle = "659B5B91A198AEB8D2B809F4AD74561C";
    const string ToggleHash = "97284146EA3C43B942F8476B7C16F9A1";
    const string GameObjectHash = "86E34EB8EE7642B089FB98C9D81DD9B0";
    const string MonoScriptHash = "1EF11ACA485740F58970222CE928D7E9";

    static void Require(bool ok, string field)
    {
        if (!ok) throw new InvalidDataException("Unknown or ambiguous Bongo Cat layout: " + field);
    }

    sealed class Schema
    {
        public int Class, Index;
        public string Id, Hash;
    }

    sealed class Obj
    {
        public long Id;
        public int At, Size;
        public Schema Type;
    }

    // SerializedFile v22, little-endian Windows player, no embedded type tree.
    sealed class Data
    {
        public readonly byte[] B;
        public readonly Dictionary<long, Obj> Objects = new Dictionary<long, Obj>();
        public readonly string Version;
        readonly int scripts, scriptCount, globalsId;

        public int I(int p) { return BitConverter.ToInt32(B, p); }
        public long L(int p) { return BitConverter.ToInt64(B, p); }
        public string Hex(int p) { return BitConverter.ToString(B, p, 16).Replace("-", ""); }
        int Big(int p)
        {
            return (B[p] << 24) | (B[p+1] << 16) | (B[p+2] << 8) | B[p+3];
        }
        string CString(ref int p, int end)
        {
            int start = p;
            while (p < end && B[p] != 0) ++p;
            Require(p < end && p - start < 1024, "metadata string");
            return Encoding.ASCII.GetString(B, start, p++ - start);
        }
        public void Expect(ref int p, string value)
        {
            Require(I(p) == value.Length && Encoding.ASCII.GetString(B, p+4, value.Length) == value, value);
            p += 4 + ((value.Length + 3) & ~3);
        }

        public Data(byte[] bytes)
        {
            B = bytes;
            Require(BitConverter.IsLittleEndian && B != null && B.Length >= 80 &&
                    Big(8) == 22 && Big(16) == 0 && Big(24) == 0 && Big(28) == B.Length &&
                    Big(32) == 0, "file header");
            int data = Big(36), size = Big(20);
            Require(size > 0 && data > 48 && data < B.Length && size <= data - 48, "metadata size");
            int end = 48 + size, p = 48;
            Version = CString(ref p, end);
            Require(Version.StartsWith("6000.", StringComparison.Ordinal) && I(p) == 19 && B[p+4] == 0,
                    "engine, platform or type tree");
            p += 5;
            int count = I(p); p += 4;
            Require(count > 0 && count <= 8192 && count <= (end-p)/23, "type count");
            Schema[] types = new Schema[count];
            var known = new HashSet<string>();
            for (int i = 0; i < count; ++i)
            {
                Schema s = new Schema { Class = I(p), Index = BitConverter.ToInt16(B, p+5) };
                Require(s.Class >= 0 && B[p+4] == 0, "stripped or unknown type");
                p += 7;
                if (s.Class == 114) { s.Id = Hex(p); p += 16; }
                s.Hash = Hex(p); p += 16;
                Require(p <= end, "type table");
                if (s.Id == Hover || s.Id == Toggle)
                    Require(known.Add(s.Id) && s.Hash == (s.Id == Hover ? HoverHash : ToggleHash),
                            "duplicated or changed component schema");
                types[i] = s;
            }
            int n = I(p); p = (p + 7) & ~3;
            Require(n > 0 && n <= 500000 && n <= (end-p)/24, "object count");
            var spans = new List<Obj>(n);
            for (int i = 0; i < n; ++i, p += 24)
            {
                long id = L(p), rel = L(p+8);
                int length = I(p+16), t = I(p+20);
                Require(id > 0 && !Objects.ContainsKey(id) && rel >= 0 && (rel&7) == 0 &&
                        length > 0 && rel <= B.Length-data-length && t >= 0 && t < count, "object record");
                Obj obj = new Obj { Id = id, At = data + (int)rel, Size = length, Type = types[t] };
                Objects.Add(id, obj);
                spans.Add(obj);
            }
            spans.Sort(delegate(Obj a, Obj b) { return a.At.CompareTo(b.At); });
            int prev = data;
            foreach (Obj o in spans) { Require(o.At >= prev, "overlap"); prev = o.At + o.Size; }
            scriptCount = I(p); scripts = p + 4;
            Require(scriptCount >= 0 && scriptCount <= (end-scripts)/12, "script table");
            p = scripts + scriptCount*12;
            int refs = I(p); p += 4;
            Require(refs >= 0 && refs <= 4096, "external file count");
            for (int i = 1; i <= refs; ++i)
            {
                CString(ref p, end); p += 20;
                if (CString(ref p, end) == "globalgamemanagers.assets")
                {
                    Require(globalsId == 0, "duplicate global file");
                    globalsId = i;
                }
            }
            Require(p <= end, "external file table");
        }

        public Obj Find(long id)
        {
            Obj result;
            Require(Objects.TryGetValue(id, out result), "missing object");
            return result;
        }
        public Obj Local(int p)
        {
            Require(I(p) == 0, "nonlocal pointer");
            return Find(L(p+4));
        }
        public void Component(Data globals, Obj o, string id, string name, int length)
        {
            int ix = o.Type.Index, pos = o.At;
            Require(o.Type.Id == id && o.Size == length && I(pos+12) == 1 && I(pos+28) == 0 &&
                    globalsId > 0 && ix >= 0 && ix < scriptCount, name);
            int entry = scripts + 12*ix;
            Require(I(entry) == globalsId && I(pos+16) == globalsId &&
                    L(entry+4) == L(pos+20), "script pointer");
            Obj ms = globals.Find(L(entry+4));
            Require(ms.Type.Class == 115 && ms.Type.Hash == MonoScriptHash, "MonoScript");
            int p = ms.At;
            globals.Expect(ref p, name);
            p += 4; // execution order
            Require(globals.Hex(p) == o.Type.Hash, "script schema"); p += 16;
            globals.Expect(ref p, name);
            globals.Expect(ref p, "");
            globals.Expect(ref p, "Assembly-CSharp");
            Require(p == ms.At + ms.Size, "script size");
        }
        public int Owner(Obj component, string name)
        {
            Obj go = Local(component.At);
            int p = go.At, count = I(p); p += 4;
            Require(go.Type.Class == 1 && go.Type.Hash == GameObjectHash && count > 0 &&
                    count <= 128 && count <= (go.Size-16)/12, "game object");
            int matches = 0;
            for (int i = 0; i < count; ++i, p += 12)
                if (Local(p).Id == component.Id) ++matches;
            Require(matches == 1, "component owner");
            p += 4; // layer
            Expect(ref p, name);
            p += 2; // tag
            Require(p == go.At + go.Size - 1 && B[p] <= 1, "active flag");
            return p;
        }
    }

    // Result order: SettingEnabled byte, Checkmark.m_IsActive byte.
    public static int[] Locate(byte[] scene, byte[] globals)
    {
        Data s = new Data(scene), g = new Data(globals);
        Require(s.Version == g.Version, "mixed engine versions");
        Obj setting = null;
        foreach (Obj o in s.Objects.Values)
            if (o.Type.Id == Hover)
            {
                Require(setting == null, "multiple hover settings");
                setting = o;
            }
        Require(setting != null, "missing hover setting");
        s.Component(g, setting, Hover, "TranslucentOnHoverSetting", 172);
        Require(scene[s.Owner(setting, "TranslucentOnHover")] == 1, "disabled owner");
        int p = setting.At;
        Obj check = s.Local(p+32);
        s.Component(g, check, Toggle, "ToggleGameObject", 36);
        int mark = s.Owner(check, "Checkmark");

        Require(s.I(p+44) == 6 && s.I(p+84) == 2, "timeout array");
        int[] seconds = { 1, 2, 3, 5, 8, 10 };
        for (int i = 0; i < seconds.Length; ++i)
            Require(BitConverter.ToSingle(scene, p+48+4*i) == seconds[i], "timeout options");
        Obj dropdown = s.Local(p+72);
        Require(dropdown.Type.Id == "A047E318B5F150166CF2C724A3DBF5CD" &&
                dropdown.Size == 560 && s.Local(dropdown.At+396).Id == setting.Id, "dropdown target");
        int eventName = dropdown.At+408;
        s.Expect(ref eventName, "TranslucentOnHoverSetting, Assembly-CSharp");
        s.Expect(ref eventName, "SetTranslucentDuration");

        // LocalizedString is 68 bytes. Its empty managed-reference registry
        // follows BOTH aligned booleans and must never be used as a flag.
        int message = p+88;
        s.Expect(ref message, "GUID:5316acd6001e3214c9e3fa59b81b807f");
        Require(message == p+132 && s.L(message) != 0 && s.I(p+140) == 0 &&
                s.I(p+144) == 0 && s.I(p+148) == 0 && s.I(p+152) == 0 &&
                s.I(p+156) == 0 && s.I(p+164) == 2 && s.I(p+168) == 0, "localized payload");
        Require(s.I(p+160) == scene[mark], "hover state differs from checkmark");
        return new int[] { p+160, mark };
    }
}
