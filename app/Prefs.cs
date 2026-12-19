using System;
using System.Collections.Generic;
using System.IO;
using System.Text.Json;

namespace ClaudeMaskot;

// Saved choices: character, the two sounds, volume and where the mascot sits.
public sealed class Prefs
{
    public static readonly string Folder = Path.Combine(
        Environment.GetFolderPath(Environment.SpecialFolder.UserProfile), ".claude", "maskot");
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

    public static Prefs Load()
    {
        try
        {
            if (File.Exists(FilePath)) return JsonSerializer.Deserialize<Prefs>(File.ReadAllText(FilePath)) ?? new Prefs();
        }
        catch (Exception) { }
        return new Prefs();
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
