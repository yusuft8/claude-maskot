using System;
using System.IO;
using System.Text.Json;

namespace Perch;

// The look the perch-theme plugin (mod/theme) gives Claude Code sessions in the Claude desktop app.
// The plugin polls ~/.claude/perch-theme.json; the slugs match mod/theme/hooks/palettes.ts.
public static class ClaudeTheme
{
    public sealed record Look(string Slug, string Turkish, string English, string Page, string Card, string Accent, bool DarkOnly);

    // Swatches are each look's dark surfaces and accent, as the settings page is dark.
    public static readonly Look[] All =
    [
        new("", "Claude'un kendi görünümü", "Claude's own look", "#262624", "#30302E", "#D97757", false),
        new("turuncu", "Turuncu Claude", "Claude orange", "#1F1915", "#302722", "#C96442", false),
        new("gece", "Gece mavisi", "Midnight blue", "#0F1626", "#1B2439", "#3B7BD4", false),
        new("orman", "Orman", "Forest", "#121A14", "#1E2920", "#3F8C5E", false),
        new("gunbatimi", "Gün batımı", "Sunset", "#1D1325", "#2B1D37", "#E8875A", true),
    ];

    static readonly string FilePath = Path.Combine(
        Environment.GetFolderPath(Environment.SpecialFolder.UserProfile), ".claude", "perch-theme.json");

    public static string Current()
    {
        try
        {
            if (!File.Exists(FilePath)) return "";
            using var doc = JsonDocument.Parse(File.ReadAllText(FilePath));
            return doc.RootElement.TryGetProperty("theme", out var t) && t.ValueKind == JsonValueKind.String ? t.GetString() ?? "" : "";
        }
        catch (Exception) { return ""; }
    }

    public static void Set(string slug)
    {
        try
        {
            Directory.CreateDirectory(Path.GetDirectoryName(FilePath)!);
            string temporary = FilePath + ".tmp";
            File.WriteAllText(temporary, JsonSerializer.Serialize(new { theme = slug }));
            File.Move(temporary, FilePath, true);
        }
        catch (Exception) { }
    }
}
