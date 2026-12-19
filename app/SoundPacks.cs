using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Net.Http;
using System.Security.Cryptography;
using System.Text.Json;
using System.Text.RegularExpressions;
using System.Threading.Tasks;

namespace ClaudeMaskot;

public sealed record PackSound(string Path, string Label, string Category);
public sealed record InstalledPack(string Name, string Title, List<PackSound> Sounds);
public sealed record RegistryPack(string Name, string Title, string Description, string Language, string License, string Trust,
    int Count, string Repo, string Ref, string SubPath, string ManifestSha, string[] Tags);

// Sound packs from the peon-ping registry (openpeon.json packs), kept in ~/.claude/maskot/sesler/<pack>/
// with their manifest beside the sound files.
public static class SoundPacks
{
    public static readonly string Folder = Path.Combine(Prefs.Folder, "sesler");
    const string RegistryUrl = "https://peonping.github.io/registry/index.json";
    const long MaxFileBytes = 5_000_000, MaxPackBytes = 60_000_000;
    // What MediaPlayer can play; packs also ship ogg, which it cannot.
    static readonly string[] Playable = { ".wav", ".mp3", ".wma", ".m4a" };
    static readonly Regex SafeName = new("^[a-z0-9][a-z0-9_-]{0,63}$");
    static readonly HttpClient http = new() { Timeout = TimeSpan.FromSeconds(30) };

    public static bool IsPlayable(string file) => Playable.Contains(Path.GetExtension(file).ToLowerInvariant());

    public static List<InstalledPack> Installed()
    {
        var packs = new List<InstalledPack>();
        if (!Directory.Exists(Folder)) return packs;
        foreach (string dir in Directory.GetDirectories(Folder).OrderBy(d => d, StringComparer.CurrentCulture))
        {
            string name = Path.GetFileName(dir);
            if (!SafeName.IsMatch(name)) continue;
            try
            {
                using var doc = JsonDocument.Parse(File.ReadAllBytes(Path.Combine(dir, "openpeon.json")));
                var sounds = new List<PackSound>();
                foreach (var category in doc.RootElement.GetProperty("categories").EnumerateObject())
                {
                    if (!category.Value.TryGetProperty("sounds", out var list)) continue;
                    foreach (var s in list.EnumerateArray())
                    {
                        string file = Path.GetFileName(Text(s, "file") ?? "");
                        string path = Path.Combine(dir, file);
                        if (file == "" || !IsPlayable(file) || !File.Exists(path)) continue;
                        sounds.Add(new PackSound(path, Text(s, "label") ?? Path.GetFileNameWithoutExtension(file), category.Name));
                    }
                }
                packs.Add(new InstalledPack(name, Text(doc.RootElement, "display_name") ?? name, sounds));
            }
            catch (Exception) { }
        }
        return packs;
    }

    public static async Task<List<RegistryPack>> Registry()
    {
        using var doc = JsonDocument.Parse(await http.GetByteArrayAsync(RegistryUrl));
        var list = new List<RegistryPack>();
        foreach (var p in doc.RootElement.GetProperty("packs").EnumerateArray())
        {
            string? name = Text(p, "name"), repo = Text(p, "source_repo"), sha = Text(p, "manifest_sha256");
            // An entry this app cannot fetch and check safely is left out.
            if (name == null || !SafeName.IsMatch(name) || repo == null || sha == null) continue;
            string[] tags = p.TryGetProperty("tags", out var t) && t.ValueKind == JsonValueKind.Array
                ? t.EnumerateArray().Where(x => x.ValueKind == JsonValueKind.String).Select(x => x.GetString()!).ToArray() : Array.Empty<string>();
            list.Add(new RegistryPack(name, Text(p, "display_name") ?? name, Text(p, "description") ?? "", Text(p, "language") ?? "",
                Text(p, "license") ?? "?", Text(p, "trust_tier") ?? "community",
                p.TryGetProperty("sound_count", out var c) && c.TryGetInt32(out int n) ? n : 0,
                repo, Text(p, "source_ref") ?? "main", Text(p, "source_path") ?? ".", sha.ToLowerInvariant(), tags));
        }
        return list;
    }

    // Downloads a pack at the version the registry names and keeps only files whose hash matches the manifest.
    // Returns how many sounds were saved and how many could not be played here.
    public static async Task<(int Saved, int Skipped)> Install(RegistryPack pack)
    {
        if (!SafeName.IsMatch(pack.Name)) throw new InvalidOperationException("Bad pack name");
        string sub = pack.SubPath.Trim('/', '.', ' ');
        string root = "https://raw.githubusercontent.com/" + string.Join("/", pack.Repo.Split('/').Select(Uri.EscapeDataString)) + "/"
            + Uri.EscapeDataString(pack.Ref) + "/" + (sub == "" ? "" : string.Join("/", sub.Split('/').Select(Uri.EscapeDataString)) + "/");
        byte[] manifest = await http.GetByteArrayAsync(root + "openpeon.json");
        if (Hash(manifest) != pack.ManifestSha) throw new InvalidOperationException(L.T("Paket listesi ile paket uyuşmuyor.", "The pack does not match the registry."));

        string target = Path.Combine(Folder, pack.Name);
        string temporary = target + ".indiriliyor";
        if (Directory.Exists(temporary)) Directory.Delete(temporary, true);
        Directory.CreateDirectory(temporary);
        try
        {
            using var doc = JsonDocument.Parse(manifest);
            var files = new Dictionary<string, (string Source, string Sha)>(StringComparer.OrdinalIgnoreCase);
            int skipped = 0;
            foreach (var category in doc.RootElement.GetProperty("categories").EnumerateObject())
            {
                if (!category.Value.TryGetProperty("sounds", out var list)) continue;
                foreach (var s in list.EnumerateArray())
                {
                    string source = Text(s, "file") ?? "", sha = Text(s, "sha256") ?? "", file = Path.GetFileName(source);
                    if (file == "" || files.ContainsKey(file)) continue;
                    if (!IsPlayable(file) || source.Contains("..")) { skipped++; continue; }
                    files[file] = (source, sha.ToLowerInvariant());
                }
            }
            long total = 0;
            foreach (var (file, (source, sha)) in files)
            {
                string path = Path.GetFullPath(Path.Combine(temporary, file));
                if (!path.StartsWith(Path.GetFullPath(temporary) + Path.DirectorySeparatorChar, StringComparison.OrdinalIgnoreCase)) { skipped++; continue; }
                byte[] bytes = await http.GetByteArrayAsync(root + string.Join("/", source.TrimStart('/').Split('/').Select(Uri.EscapeDataString)));
                total += bytes.Length;
                // Many packs list no hash per file; the manifest is still checked against the registry, and the file must at least be audio.
                if (bytes.Length > MaxFileBytes || total > MaxPackBytes || (sha != "" ? Hash(bytes) != sha : !LooksLikeAudio(bytes, file))) { skipped++; continue; }
                await File.WriteAllBytesAsync(path, bytes);
            }
            await File.WriteAllBytesAsync(Path.Combine(temporary, "openpeon.json"), manifest);
            if (Directory.Exists(target)) Directory.Delete(target, true);
            Directory.Move(temporary, target);
            // Everything in the folder but the manifest is a sound that passed its check.
            return (Directory.GetFiles(target).Length - 1, skipped);
        }
        catch
        {
            if (Directory.Exists(temporary)) Directory.Delete(temporary, true);
            throw;
        }
    }

    public static void Remove(string name)
    {
        if (!SafeName.IsMatch(name)) return;
        string dir = Path.Combine(Folder, name);
        if (Directory.Exists(dir)) Directory.Delete(dir, true);
    }

    static bool LooksLikeAudio(byte[] b, string file)
    {
        bool At(int i, string ascii) => b.Length >= i + ascii.Length && System.Text.Encoding.ASCII.GetString(b, i, ascii.Length) == ascii;
        return Path.GetExtension(file).ToLowerInvariant() switch
        {
            ".wav" => At(0, "RIFF") && At(8, "WAVE"),
            ".mp3" => At(0, "ID3") || (b.Length > 1 && b[0] == 0xFF && (b[1] & 0xE0) == 0xE0),
            ".m4a" => At(4, "ftyp"),
            ".wma" => b.Length > 3 && b[0] == 0x30 && b[1] == 0x26 && b[2] == 0xB2 && b[3] == 0x75,
            _ => false,
        };
    }

    static string Hash(byte[] bytes) => Convert.ToHexString(SHA256.HashData(bytes)).ToLowerInvariant();
    static string? Text(JsonElement e, string key) =>
        e.TryGetProperty(key, out var v) && v.ValueKind == JsonValueKind.String ? v.GetString() : null;
}
