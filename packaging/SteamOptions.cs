using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.IO;
using System.Text;
using System.Text.RegularExpressions;

// Edit only the direct LaunchOptions value of the target app. Do not reserialize VDF.
internal static class SteamOptions
{
    static readonly UTF8Encoding Utf8 = new UTF8Encoding(false, true);
    static readonly string[] Keys = { "UserLocalConfigStore", "Software", "Valve", "Steam", "apps", "3419430" };
    static readonly Regex Tokens = new Regex(@"\G(?:""(?:[^""\\\r\n]|\\[^\r\n])*""|[{}]|[ \t\r\n]+|//[^\r\n]*|\A\uFEFF)");

    sealed class Slot
    {
        public int Close = -1, Start;
        public Match Value;
        public string Raw = "";
    }

    static Slot Locate(string text)
    {
        var slot = new Slot();
        var path = new Stack<bool>();
        var seen = new bool[Keys.Length];
        Match key = null;
        int end = 0;
        for (Match t = Tokens.Match(text); t.Success; t = t.NextMatch())
        {
            end = t.Index + t.Length;
            char c = text[t.Index];
            if (c != '"' && c != '{' && c != '}') continue;
            int depth = path.Count;
            bool parent = depth == 0 || path.Peek();
            if (c == '}')
            {
                if (key != null || depth == 0) throw new InvalidDataException("Unexpected VDF closing brace.");
                if (parent && depth == Keys.Length) slot.Close = t.Index;
                path.Pop();
            }
            else if (key == null)
            {
                if (c != '"') throw new InvalidDataException("Missing VDF key.");
                key = t;
            }
            else
            {
                string name = text.Substring(key.Index + 1, key.Length - 2);
                bool branch = parent && depth < Keys.Length && name.Equals(Keys[depth], StringComparison.OrdinalIgnoreCase);
                if (branch)
                {
                    if (c != '{' || seen[depth]) throw new InvalidDataException("Ambiguous Steam app hierarchy.");
                    seen[depth] = true;
                }
                if (parent && depth == Keys.Length && name.Equals("LaunchOptions", StringComparison.OrdinalIgnoreCase))
                {
                    if (c == '{' || slot.Value != null) throw new InvalidDataException("Ambiguous LaunchOptions.");
                    slot.Start = key.Index;
                    slot.Value = t;
                    slot.Raw = Regex.Replace(text.Substring(t.Index + 1, t.Length - 2), @"\\([\\""])", "$1");
                }
                if (c == '{') path.Push(branch);
                key = null;
            }
        }
        if (end != text.Length || path.Count != 0 || key != null || slot.Close < 0)
            throw new InvalidDataException("Invalid Steam configuration or missing Bongo Cat app block.");
        return slot;
    }

    static string Edit(string text, Slot slot, string option, bool install)
    {
        int pos = install ? slot.Close : slot.Start;
        int line = text.LastIndexOf('\n', pos) + 1;
        string indent = text.Substring(line, pos - line);
        bool ownLine = line > 0 && Regex.IsMatch(indent, @"^[ \t]*$");
        if (!install)
        {
            int end = slot.Value.Index + slot.Value.Length;
            Match tail = Regex.Match(text.Substring(end), @"^[ \t]*\r?\n");
            if (ownLine && tail.Success) return text.Remove(line, end + tail.Length - line);
            if (end + 1 == slot.Close && text[end] == ' ') ++end;
            return text.Remove(pos, end - pos);
        }
        string quoted = "\"" + option.Replace("\\", "\\\\").Replace("\"", "\\\"") + "\"";
        if (slot.Value != null)
            return text.Remove(slot.Value.Index, slot.Value.Length).Insert(slot.Value.Index, quoted);
        string pair = "\"LaunchOptions\"\t\t" + quoted;
        string nl = line >= 2 && text[line - 2] == '\r' ? "\r\n" : "\n";
        return ownLine ? text.Insert(line, indent + "\t" + pair + nl) : text.Insert(pos, pair + " ");
    }

    static void RequireIdle()
    {
#if !SETUP_TEST
        foreach (string name in new[] { "steam", "BongoCat" })
        {
            Process[] processes = Process.GetProcessesByName(name);
            foreach (var p in processes) p.Dispose();
            if (processes.Length != 0) throw new InvalidOperationException("Exit Steam and Bongo Cat before changing launch options.");
        }
#endif
    }

    static string Load(string path)
    {
        if (!Path.GetFileName(path).Equals("localconfig.vdf", StringComparison.OrdinalIgnoreCase) ||
            (File.GetAttributes(path) & (FileAttributes.Directory | FileAttributes.ReparsePoint)) != 0)
            throw new InvalidDataException("Expected a regular localconfig.vdf.");
        // Reading raw bytes keeps an optional BOM as part of the original string.
        try { return Utf8.GetString(File.ReadAllBytes(path)); }
        catch (DecoderFallbackException ex) { throw new InvalidDataException("Expected a UTF-8 Steam configuration.", ex); }
    }

    public static string Read(string path) { return Locate(Load(path)).Raw; }

    public static bool Set(string path, string expectedOption, bool install)
    {
        if (String.IsNullOrWhiteSpace(expectedOption) || Regex.IsMatch(expectedOption, @"[\x00-\x1F]"))
            throw new ArgumentException("Invalid launch option.");
        path = Path.GetFullPath(path);
        string before = Load(path);
        Slot slot = Locate(before);
        if (slot.Raw.Length != 0 && slot.Raw != expectedOption)
            throw new InvalidOperationException("Existing Steam launch options differ. No changes made.");
        if (install == (slot.Raw.Length != 0)) return false;
        RequireIdle();
        string after = Edit(before, slot, expectedOption, install);
        if (Locate(after).Raw != (install ? expectedOption : ""))
            throw new InvalidDataException("Launch option verification failed.");
        string tmp = path + "." + Guid.NewGuid().ToString("N") + ".tmp";
        string backup = tmp + ".previous";
        try
        {
            byte[] data = Utf8.GetBytes(after);
            using (var fs = new FileStream(tmp, FileMode.CreateNew, FileAccess.Write, FileShare.None))
            {
                fs.Write(data, 0, data.Length);
                fs.Flush(true);
            }
            RequireIdle();
            if (Load(path) != before || Utf8.GetString(File.ReadAllBytes(tmp)) != after)
                throw new IOException("Steam configuration changed during preparation. Please retry.");
            File.Replace(tmp, path, backup);
            if (Load(path) != after)
                throw new IOException("Concurrent write after replacement. Previous file retained at " + backup);
            if (Utf8.GetString(File.ReadAllBytes(backup)) != before)
            {
                File.Replace(backup, path, tmp);
                throw new IOException("Concurrent write detected. Previous configuration restored.");
            }
            File.Delete(backup);
            return true;
        }
        finally { if (File.Exists(tmp)) File.Delete(tmp); }
    }
}
