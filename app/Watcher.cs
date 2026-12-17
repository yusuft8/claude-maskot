using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Text.Json;

namespace ClaudeMaskot;

public sealed record ChatSession(string Id, string Name, string Status, string? WaitingFor, string? DesktopId, long UpdatedAt)
{
    public bool CanOpen => DesktopId != null;
    public string DeepLink => "claude://code/continue?session=" + Uri.EscapeDataString(DesktopId ?? "");
}

public sealed record Limit(double Percent, DateTimeOffset? ResetsAt);

// Reads what Claude Code itself writes: ~/.claude/sessions/<pid>.json for every live
// session (status busy / idle / waiting), and the bridge mod's ~/.claude/maskot-usage.json.
public sealed class Watcher
{
    static readonly string ClaudeFolder = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.UserProfile), ".claude");
    static readonly string SessionsFolder = Path.Combine(ClaudeFolder, "sessions");
    static readonly string UsageFile = Path.Combine(ClaudeFolder, "maskot-usage.json");

    readonly Dictionary<string, string> lastStatus = new();
    bool primed;

    public event Action<ChatSession>? Done;
    public event Action<ChatSession>? Question;

    public List<ChatSession> ReadSessions()
    {
        var list = new List<ChatSession>();
        // A terminal session that sent its work to the background names that job; the job is the same chat.
        var parked = new HashSet<string>();
        var jobs = new Dictionary<ChatSession, string>();
        if (!Directory.Exists(SessionsFolder)) return list;
        foreach (string file in Directory.GetFiles(SessionsFolder, "*.json"))
        {
            try
            {
                using var doc = JsonDocument.Parse(File.ReadAllText(file));
                var root = doc.RootElement;
                if (Bool(root, "spare")) continue;
                int pid = root.GetProperty("pid").GetInt32();
                if (!IsAlive(pid, Text(root, "procStart"))) continue;
                string id = Text(root, "sessionId") ?? file;
                string cwd = Text(root, "cwd") ?? "";
                string? name = Text(root, "name");
                // Unnamed sessions are called by their folder.
                if (string.IsNullOrWhiteSpace(name) || name == id[..Math.Min(8, id.Length)]) name = Path.GetFileName(cwd.TrimEnd('\\', '/'));
                string? host = Text(root, "hostSessionId");
                var chat = new ChatSession(id, name ?? L.T("Sohbet", "Chat"), Text(root, "status") ?? "idle", Text(root, "waitingFor"),
                    host != null && host.StartsWith("local_", StringComparison.Ordinal) ? host : null,
                    root.TryGetProperty("updatedAt", out var u) && u.TryGetInt64(out long t) ? t : 0);
                list.Add(chat);
                if (Text(root, "parkedJobId") is string p) parked.Add(p);
                if (Text(root, "kind") == "bg" && Text(root, "jobId") is string j) jobs[chat] = j;
            }
            catch (Exception) { }
        }
        list.RemoveAll(c => jobs.TryGetValue(c, out string? j) && parked.Contains(j));
        Raise(list);
        // Waiting for you first, then working, then the rest by last activity.
        return list.OrderBy(s => s.Status == "waiting" ? 0 : s.Status == "busy" ? 1 : 2).ThenByDescending(s => s.UpdatedAt).ToList();
    }

    void Raise(List<ChatSession> sessions)
    {
        foreach (var s in sessions)
        {
            lastStatus.TryGetValue(s.Id, out string? before);
            if (primed && before != null && before != s.Status)
            {
                if (s.Status == "waiting") Question?.Invoke(s);
                else if (before == "busy" && s.Status == "idle") Done?.Invoke(s);
            }
            lastStatus[s.Id] = s.Status;
        }
        primed = true;
    }

    // A session file can outlive its process; the pid must still be the same process.
    static bool IsAlive(int pid, string? procStart)
    {
        try
        {
            using var process = Process.GetProcessById(pid);
            if (procStart == null) return true;
            return process.StartTime.ToFileTimeUtc().ToString(CultureInfo.InvariantCulture) == procStart;
        }
        catch (Exception) { return false; }
    }

    public static (Limit? FiveHour, Limit? Week) ReadUsage()
    {
        try
        {
            if (!File.Exists(UsageFile)) return (null, null);
            using var doc = JsonDocument.Parse(File.ReadAllText(UsageFile));
            return (ReadLimit(doc.RootElement, "five_hour"), ReadLimit(doc.RootElement, "seven_day"));
        }
        catch (Exception) { return (null, null); }
    }

    static Limit? ReadLimit(JsonElement root, string key)
    {
        if (!root.TryGetProperty(key, out var item) || item.ValueKind != JsonValueKind.Object) return null;
        DateTimeOffset? resets = null;
        if (item.TryGetProperty("resetsAt", out var r) && r.ValueKind == JsonValueKind.String &&
            DateTimeOffset.TryParse(r.GetString(), CultureInfo.InvariantCulture, DateTimeStyles.None, out var parsed)) resets = parsed;
        double percent = item.GetProperty("percent").GetDouble();
        // A window that has reset since the last reading starts again from zero.
        if (resets != null && resets < DateTimeOffset.Now) { percent = 0; resets = null; }
        return new Limit(percent, resets);
    }

    static string? Text(JsonElement e, string key) =>
        e.TryGetProperty(key, out var v) && v.ValueKind == JsonValueKind.String ? v.GetString() : null;
    static bool Bool(JsonElement e, string key) => e.TryGetProperty(key, out var v) && v.ValueKind == JsonValueKind.True;
}
