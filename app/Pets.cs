using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text.Json;
using System.Windows;
using System.Windows.Media.Imaging;

namespace ClaudeMaskot;

public sealed record Pet(string Slug, string Name, string SheetPath);

// Sprite sheets are 8 columns x 11 rows of 192x208 cells.
public static class Pets
{
    public const int CellWidth = 192;
    public const int CellHeight = 208;
    // Rows used: 0 idle, 1/2 carried right/left, 5 sad, 6 waiting, 7 working, 8 celebrate.
    public static readonly Dictionary<int, int> FrameCounts = new() { [0] = 6, [1] = 8, [2] = 8, [5] = 8, [6] = 6, [7] = 6, [8] = 6 };

    public static readonly string Folder = Path.Combine(AppContext.BaseDirectory, "pets");
    // A decoded sheet takes about 14 MB, so only the mascot on screen keeps its own.
    static (string Path, BitmapSource Image)? current;
    static readonly Dictionary<string, BitmapSource> portraits = new();

    public static List<Pet> All()
    {
        var pets = new List<Pet>();
        if (!Directory.Exists(Folder)) return pets;
        foreach (string dir in Directory.GetDirectories(Folder))
        {
            try
            {
                using var doc = JsonDocument.Parse(File.ReadAllText(Path.Combine(dir, "pet.json")));
                string name = doc.RootElement.GetProperty("displayName").GetString() ?? Path.GetFileName(dir);
                string sheet = Path.Combine(dir, doc.RootElement.GetProperty("spritesheetPath").GetString() ?? "spritesheet.png");
                if (File.Exists(sheet)) pets.Add(new Pet(Path.GetFileName(dir), name, sheet));
            }
            catch (Exception) { }
        }
        return pets.OrderBy(p => p.Name, StringComparer.CurrentCulture).ToList();
    }

    static BitmapSource Load(Pet pet)
    {
        var bitmap = new BitmapImage();
        bitmap.BeginInit();
        bitmap.CacheOption = BitmapCacheOption.OnLoad;
        bitmap.UriSource = new Uri(pet.SheetPath, UriKind.Absolute);
        bitmap.EndInit();
        bitmap.Freeze();
        return bitmap;
    }

    public static BitmapSource Frame(Pet pet, int row, int column)
    {
        if (current?.Path != pet.SheetPath) current = (pet.SheetPath, Load(pet));
        var frame = new CroppedBitmap(current.Value.Image, new Int32Rect(column * CellWidth, row * CellHeight, CellWidth, CellHeight));
        frame.Freeze();
        return frame;
    }

    // The first idle frame, copied out so that its sheet can be freed.
    public static BitmapSource Portrait(Pet pet)
    {
        if (portraits.TryGetValue(pet.SheetPath, out var hit)) return hit;
        var copy = new WriteableBitmap(new CroppedBitmap(Load(pet), new Int32Rect(0, 0, CellWidth, CellHeight)));
        copy.Freeze();
        return portraits[pet.SheetPath] = copy;
    }
}
