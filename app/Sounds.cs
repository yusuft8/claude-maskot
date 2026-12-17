using System;
using System.IO;
using System.Windows.Media;

namespace ClaudeMaskot;

public static class Sounds
{
    public static readonly string MediaFolder = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.Windows), "Media");

    // MediaPlayer plays wav, mp3, wma and m4a; it must stay referenced while it plays.
    static readonly MediaPlayer player = new();
    static DateTime last = DateTime.MinValue;

    public static void Play(string path, double volume, bool force = false)
    {
        if (string.IsNullOrEmpty(path) || !File.Exists(path)) return;
        // Several sessions finishing together should ring once.
        if (!force && (DateTime.UtcNow - last).TotalSeconds < 1.5) return;
        last = DateTime.UtcNow;
        try
        {
            player.Stop();
            player.Open(new Uri(path, UriKind.Absolute));
            player.Volume = Math.Clamp(volume, 0, 1);
            player.Play();
        }
        catch (Exception) { }
    }

    public static string DisplayName(string path) =>
        string.IsNullOrEmpty(path) ? L.T("Sessiz", "Silent") : Path.GetFileNameWithoutExtension(path);
}
