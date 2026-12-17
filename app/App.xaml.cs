using System;
using System.IO;
using System.Linq;
using System.Threading;
using System.Windows;
using System.Windows.Media.Imaging;
using Forms = System.Windows.Forms;

namespace ClaudeMaskot;

public partial class App : Application
{
    public static Prefs Prefs { get; private set; } = new();
    public static MascotWindow? Mascot { get; private set; }

    Mutex? instance;
    Forms.NotifyIcon? tray;
    SettingsWindow? settings;

    protected override void OnStartup(StartupEventArgs e)
    {
        base.OnStartup(e);
        // One mascot at a time.
        instance = new Mutex(true, @"Local\ClaudeMaskot-v2", out bool first);
        if (!first) { Shutdown(); return; }

        Prefs = Prefs.Load();
        var pets = Pets.All();
        if (pets.Count == 0)
        {
            MessageBox.Show(L.T("pets klasörü bulunamadı: ", "Mascot folder not found: ") + Pets.Folder, "Claude Maskot");
            Shutdown();
            return;
        }
        Mascot = new MascotWindow(pets);
        Mascot.Show();
        CreateTray(pets);
        if (e.Args.Contains("--ayarlar")) OpenSettings();
    }

    void CreateTray(System.Collections.Generic.List<Pet> pets)
    {
        tray = new Forms.NotifyIcon { Text = "Claude Maskot", Visible = true, Icon = TrayIcon(pets) };
        var menu = new Forms.ContextMenuStrip();
        menu.Items.Add(L.T("Ayarlar", "Settings"), null, (_, _) => OpenSettings());
        menu.Items.Add(L.T("Maskotu göster / gizle", "Show / hide mascot"), null, (_, _) => Mascot?.ToggleVisible());
        menu.Items.Add(new Forms.ToolStripSeparator());
        menu.Items.Add(L.T("Çıkış", "Quit"), null, (_, _) => Quit());
        tray.ContextMenuStrip = menu;
        tray.MouseClick += (_, a) => { if (a.Button == Forms.MouseButtons.Left) OpenSettings(); };
    }

    static System.Drawing.Icon TrayIcon(System.Collections.Generic.List<Pet> pets)
    {
        try
        {
            var pet = pets.FirstOrDefault(p => p.Slug == Prefs.Pet) ?? pets[0];
            // The head of the idle frame makes the tray icon.
            var head = new CroppedBitmap(Pets.Portrait(pet), new Int32Rect(48, 10, 96, 96));
            var encoder = new PngBitmapEncoder();
            encoder.Frames.Add(BitmapFrame.Create(head));
            using var stream = new MemoryStream();
            encoder.Save(stream);
            using var bitmap = new System.Drawing.Bitmap(stream);
            return System.Drawing.Icon.FromHandle(bitmap.GetHicon());
        }
        catch (Exception) { return System.Drawing.SystemIcons.Application; }
    }

    public void OpenSettings()
    {
        if (settings == null || !settings.IsLoaded)
        {
            settings = new SettingsWindow(Pets.All());
            settings.Closed += (_, _) => settings = null;
            settings.Show();
        }
        if (settings.WindowState == WindowState.Minimized) settings.WindowState = WindowState.Normal;
        settings.Activate();
    }

    public void Quit()
    {
        Prefs.Save();
        if (tray != null) { tray.Visible = false; tray.Dispose(); }
        Shutdown();
    }
}
