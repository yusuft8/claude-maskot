using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;
using Microsoft.Win32;

namespace ClaudeMaskot;

public partial class SettingsWindow : Window
{
    readonly List<Pet> pets;
    string page = "pets";

    public SettingsWindow(List<Pet> pets)
    {
        InitializeComponent();
        this.pets = pets;
        Volume.Value = App.Prefs.Volume;
        Volume.ValueChanged += (_, _) => { App.Prefs.Volume = Volume.Value; App.Prefs.Save(); };
        NavPets.Checked += (_, _) => ShowPage("pets");
        NavDone.Checked += (_, _) => ShowPage("done");
        NavAsk.Checked += (_, _) => ShowPage("ask");
        PickFile.Click += (_, _) => PickSoundFile();
        TryIt.Click += (_, _) => { if (page == "done") App.Mascot?.Celebrate(); else App.Mascot?.AskPreview(); };

        SizeSlider.Minimum = MascotWindow.MinScale;
        SizeSlider.Maximum = MascotWindow.MaxScale;
        SyncView();
        SizeSlider.ValueChanged += (_, _) =>
        {
            App.Mascot?.SetScale(SizeSlider.Value);
            SizeValue.Text = L.Percent(Math.Round(SizeSlider.Value * 100));
        };
        FoldChats.Click += (_, _) => { App.Prefs.ChatsCollapsed = FoldChats.IsChecked == true; App.Prefs.Save(); App.Mascot?.ApplyLayout(); };
        FoldBars.Click += (_, _) => { App.Prefs.BarsCollapsed = FoldBars.IsChecked == true; App.Prefs.Save(); App.Mascot?.ApplyLayout(); };
        // The parts can also be folded on the mascot itself; show their state when coming back here.
        Activated += (_, _) => SyncView();
        ShowPage("pets");
    }

    void SyncView()
    {
        SizeSlider.Value = App.Prefs.Scale;
        SizeValue.Text = L.Percent(Math.Round(App.Prefs.Scale * 100));
        FoldChats.IsChecked = App.Prefs.ChatsCollapsed;
        FoldBars.IsChecked = App.Prefs.BarsCollapsed;
    }

    void ShowPage(string which)
    {
        page = which;
        Items.Children.Clear();
        var current = pets.FirstOrDefault(p => p.Slug == App.Prefs.Pet) ?? pets[0];
        Avatar.Source = Pets.Portrait(current);
        SoundActions.Visibility = which == "pets" ? Visibility.Collapsed : Visibility.Visible;
        ViewPanel.Visibility = which == "pets" ? Visibility.Visible : Visibility.Collapsed;
        if (which == "pets")
        {
            PageTitle.Text = L.T("Maskotlar", "Mascots");
            PageHint.Text = L.T("Ekranın kenarında duracak karakteri seç. Seçim hemen uygulanır.", "Pick the character that stands at the edge of your screen. It changes right away.");
            foreach (var p in pets) Items.Children.Add(PetCard(p));
            return;
        }
        bool done = which == "done";
        PageTitle.Text = done ? L.T("Görev bitince sesi", "Task finished sound") : L.T("Soru / seçim sesi", "Question sound");
        PageHint.Text = done
            ? L.T("Bir sohbette Claude işini bitirdiğinde çalar.", "Plays when Claude finishes working in a chat.")
            : L.T("Claude sana bir soru sorduğunda, seçim ya da izin beklediğinde çalar.", "Plays when Claude asks you a question or waits for a choice or permission.");
        string selected = done ? App.Prefs.DoneSound : App.Prefs.QuestionSound;
        foreach (string path in SoundChoices(selected)) Items.Children.Add(SoundCard(path, selected, done));
    }

    UIElement PetCard(Pet p)
    {
        var body = new StackPanel { Width = 108 };
        body.Children.Add(new Image { Source = Pets.Portrait(p), Width = 96, Height = 104, HorizontalAlignment = HorizontalAlignment.Center });
        body.Children.Add(new TextBlock
        {
            Text = p.Name, FontSize = 12, TextAlignment = TextAlignment.Center, TextWrapping = TextWrapping.Wrap,
            Margin = new Thickness(0, 6, 0, 0), Height = 32,
        });
        var card = new RadioButton
        {
            Style = (Style)FindResource("Pick"), GroupName = "pet", Content = body, Padding = new Thickness(8),
            Margin = new Thickness(0, 0, 12, 12), IsChecked = p.Slug == App.Prefs.Pet, ToolTip = p.Name,
        };
        card.Checked += (_, _) =>
        {
            App.Mascot?.SetPet(p.Slug);
            Avatar.Source = Pets.Portrait(p);
        };
        return card;
    }

    // Silent, the Windows sounds, then files the user picked before.
    static IEnumerable<string> SoundChoices(string selected)
    {
        var list = new List<string> { "" };
        try { list.AddRange(Directory.GetFiles(Sounds.MediaFolder, "*.wav").OrderBy(f => f, StringComparer.CurrentCulture)); }
        catch (Exception) { }
        list.AddRange(App.Prefs.CustomSounds.Where(File.Exists));
        if (selected != "" && !list.Contains(selected, StringComparer.OrdinalIgnoreCase)) list.Add(selected);
        return list.Distinct(StringComparer.OrdinalIgnoreCase);
    }

    UIElement SoundCard(string path, string selected, bool done)
    {
        bool custom = path != "" && !path.StartsWith(Sounds.MediaFolder, StringComparison.OrdinalIgnoreCase);
        var play = new Button
        {
            Style = (Style)FindResource("Btn"), Content = "▶", Padding = new Thickness(9, 4, 9, 4), FontSize = 11,
            ToolTip = L.T("Dinle", "Listen"), Visibility = path == "" ? Visibility.Hidden : Visibility.Visible, Margin = new Thickness(8, 0, 0, 0),
        };
        play.Click += (_, e) => { Sounds.Play(path, App.Prefs.Volume, force: true); e.Handled = true; };
        var name = new StackPanel { VerticalAlignment = VerticalAlignment.Center };
        name.Children.Add(new TextBlock { Text = Sounds.DisplayName(path), FontSize = 12.5, TextTrimming = TextTrimming.CharacterEllipsis });
        if (custom) name.Children.Add(new TextBlock { Text = L.T("Senin dosyan", "Your file"), FontSize = 10.5, Foreground = (Brush)FindResource("Accent") });
        var line = new DockPanel { Width = 214 };
        DockPanel.SetDock(play, Dock.Right);
        line.Children.Add(play);
        line.Children.Add(name);
        var card = new RadioButton
        {
            Style = (Style)FindResource("Pick"), GroupName = "sound", Content = line, Padding = new Thickness(12, 8, 8, 8),
            Margin = new Thickness(0, 0, 10, 10), IsChecked = string.Equals(path, selected, StringComparison.OrdinalIgnoreCase), ToolTip = path == "" ? L.T("Ses çalmaz", "Plays nothing") : path,
        };
        card.Checked += (_, _) =>
        {
            if (done) App.Prefs.DoneSound = path; else App.Prefs.QuestionSound = path;
            App.Prefs.Save();
            Sounds.Play(path, App.Prefs.Volume, force: true);
        };
        return card;
    }

    void PickSoundFile()
    {
        var dialog = new OpenFileDialog
        {
            Title = L.T("Ses dosyası seç", "Choose a sound file"),
            Filter = L.T("Ses dosyaları (*.wav;*.mp3;*.wma;*.m4a)|*.wav;*.mp3;*.wma;*.m4a|Tüm dosyalar (*.*)|*.*", "Sound files (*.wav;*.mp3;*.wma;*.m4a)|*.wav;*.mp3;*.wma;*.m4a|All files (*.*)|*.*"),
        };
        if (dialog.ShowDialog(this) != true) return;
        string path = dialog.FileName;
        if (!App.Prefs.CustomSounds.Contains(path, StringComparer.OrdinalIgnoreCase)) App.Prefs.CustomSounds.Add(path);
        if (page == "done") App.Prefs.DoneSound = path; else App.Prefs.QuestionSound = path;
        App.Prefs.Save();
        ShowPage(page);
        Sounds.Play(path, App.Prefs.Volume, force: true);
    }
}
