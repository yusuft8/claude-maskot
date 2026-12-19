using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text.Json;

namespace Perch;

// Saved choices: character, the two sounds, volume and where the mascot sits.
public sealed class Prefs
{
    static readonly string ClaudeFolder = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.UserProfile), ".claude");
    // Before the app was called Perch its settings and sound packs lived in ~/.claude/maskot.
    static readonly string OldFolder = Path.Combine(ClaudeFolder, "maskot");
    public static readonly string Folder = PickFolder();
    static readonly string FilePath = Path.Combine(Folder, "prefs.json");

    public string Pet { get; set; } = "cha-hae-in";
    // An empty sound means silent.
    public string DoneSound { get; set; } = Path.Combine(Sounds.MediaFolder, "tada.wav");
    public string QuestionSound { get; set; } = Path.Combine(Sounds.MediaFolder, "Windows Notify System Generic.wav");
    public double Volume { get; set; } = 0.8;
    public List<string> CustomSounds { get; set; } = new();
    // Order of the cards on the sound pages: "own" for your sounds, then sound pack names.
    public List<string> SoundCardOrder { get; set; } = new();
    // Sounds starred on the sound pages, from any pack, in the order they were starred.
    public List<string> FavoriteSounds { get; set; } = new();
    public string Edge { get; set; } = "right";
    // Mascot size as a share of the 192x208 sprite cell.
    public double Scale { get; set; } = 0.66;
    public bool ChatsCollapsed { get; set; }
    public bool BarsCollapsed { get; set; }
    public double? Top { get; set; }

    // Moves the old folder over once; if that fails, keeps reading the old one so nothing is lost.
    static string PickFolder()
    {
        string folder = Path.Combine(ClaudeFolder, "perch");
        if (Directory.Exists(folder) || !Directory.Exists(OldFolder)) return folder;
        try
        {
            Directory.Move(OldFolder, folder);
            return folder;
        }
        catch (Exception) { return OldFolder; }
    }

    public static Prefs Load()
    {
        try
        {
            if (File.Exists(FilePath))
            {
                var prefs = JsonSerializer.Deserialize<Prefs>(File.ReadAllText(FilePath)) ?? new Prefs();
                if (prefs.MoveOldPaths()) prefs.Save();
                return prefs;
            }
        }
        catch (Exception) { }
        return new Prefs();
    }

    // Chosen and starred sounds from sound packs are kept as full paths: point them into the moved folder.
    bool MoveOldPaths()
    {
        if (Folder == OldFolder) return false;
        string old = OldFolder + Path.DirectorySeparatorChar;
        bool changed = false;
        string Move(string path)
        {
            if (!path.StartsWith(old, StringComparison.OrdinalIgnoreCase)) return path;
            changed = true;
            return Path.Combine(Folder, path[old.Length..]);
        }
        DoneSound = Move(DoneSound);
        QuestionSound = Move(QuestionSound);
        CustomSounds = CustomSounds.Select(Move).ToList();
        FavoriteSounds = FavoriteSounds.Select(Move).ToList();
        return changed;
    }

    public void Save()
    {
        try
        {
            Directory.CreateDirectory(Folder);
            string temporary = FilePath + ".tmp";
            File.WriteAllText(temporary, JsonSerializer.Serialize(this, new JsonSerializerOptions { WriteIndented = true }));
            File.Move(temporary, FilePath, true);
        }
        catch (Exception) { }
    }
}
