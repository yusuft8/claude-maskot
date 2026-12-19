using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;
using Microsoft.Win32;

namespace Perch;

public partial class SettingsWindow : Window
{
    readonly List<Pet> pets;
    string page = "pets";
    List<RegistryPack>? registry;
    // The sound card opened on a sound page; null shows all the cards.
    string? openCard;
    Point dragStart;
    readonly HashSet<string> busy = new();

    public SettingsWindow(List<Pet> pets)
    {
        InitializeComponent();
        this.pets = pets;
        Volume.Value = App.Prefs.Volume;
        Volume.ValueChanged += (_, _) => { App.Prefs.Volume = Volume.Value; App.Prefs.Save(); };
        NavPets.Checked += (_, _) => ShowPage("pets");
        NavDone.Checked += (_, _) => ShowPage("done");
        NavAsk.Checked += (_, _) => ShowPage("ask");
        NavPacks.Checked += (_, _) => ShowPage("packs");
        NavTheme.Checked += (_, _) => ShowPage("theme");
        PackFilter.TextChanged += (_, _) => { if (page == "packs") ShowPacks(); };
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
        if (page != which) openCard = null;
        page = which;
        Items.Children.Clear();
        var current = pets.FirstOrDefault(p => p.Slug == App.Prefs.Pet) ?? pets[0];
        Avatar.Source = Pets.Portrait(current);
        SoundActions.Visibility = which is "done" or "ask" ? Visibility.Visible : Visibility.Collapsed;
        ViewPanel.Visibility = which == "pets" ? Visibility.Visible : Visibility.Collapsed;
        PackBar.Visibility = which == "packs" ? Visibility.Visible : Visibility.Collapsed;
        if (which == "pets")
        {
            PageTitle.Text = L.T("Maskotlar", "Mascots");
            PageHint.Text = L.T("Ekranın kenarında duracak karakteri seç. Seçim hemen uygulanır.", "Pick the character that stands at the edge of your screen. It changes right away.");
            var wrap = new WrapPanel();
            foreach (var p in pets) wrap.Children.Add(PetCard(p));
            Items.Children.Add(wrap);
            return;
        }
        if (which == "theme")
        {
            PageTitle.Text = L.T("Claude teması", "Claude theme");
            PageHint.Text = L.T("Claude masaüstü uygulamasının Code sekmesindeki oturumların renklerini ve arka planını değiştirir. Açık oturumlara birkaç saniye içinde, yenilere açılışta uygulanır. Sohbet sekmesinde ve terminalde görünmez.",
                "Changes the colors and backdrop of Claude Code sessions in the Code tab of the Claude desktop app. Open sessions pick it up within a few seconds, new ones as they start. The Chat tab and the terminal show no theme.");
            var themes = new WrapPanel();
            string chosen = ClaudeTheme.Current();
            foreach (var look in ClaudeTheme.All) themes.Children.Add(ThemeCard(look, chosen));
            Items.Children.Add(themes);
            return;
        }
        if (which == "packs")
        {
            PageTitle.Text = L.T("Ses paketleri", "Sound packs");
            PageHint.Text = L.T("peon-ping paket listesinden ses paketi ekle. Eklenen paketin sesleri, görev ve soru sesi sayfalarında kendi başlığıyla çıkar.",
                "Add sound packs from the peon-ping registry. A pack's sounds then show under its own heading on the task and question pages.");
            ShowPacks();
            return;
        }
        bool done = which == "done";
        PageTitle.Text = done ? L.T("Görev bitince sesi", "Task finished sound") : L.T("Soru / seçim sesi", "Question sound");
        PageHint.Text = done
            ? L.T("Bir sohbette Claude işini bitirdiğinde çalar.", "Plays when Claude finishes working in a chat.")
            : L.T("Claude sana bir soru sorduğunda, seçim ya da izin beklediğinde çalar.", "Plays when Claude asks you a question or waits for a choice or permission.");
        ShowSounds(done);
    }

    // One card for your own sounds and one per sound pack, in the order you dragged them into.
    // Opening a card shows the sounds made for this moment first, then the rest.
    void ShowSounds(bool done)
    {
        string selected = done ? App.Prefs.DoneSound : App.Prefs.QuestionSound;
        string category = done ? "task.complete" : "input.required";
        var groups = new List<(string Key, string Title, List<(string Path, string Label)> Main, List<(string Path, string Label)> Others)>();

        var own = new List<(string Path, string Label)> { ("", Sounds.DisplayName("")) };
        foreach (string f in App.Prefs.CustomSounds.Where(File.Exists))
            if (!f.StartsWith(SoundPacks.Folder, StringComparison.OrdinalIgnoreCase)) own.Add((f, Sounds.DisplayName(f)));
        var packs = SoundPacks.Installed();
        bool inPack = packs.Any(p => p.Sounds.Any(x => Same(x.Path, selected)));
        // A Windows sound, or one whose pack was removed, stays visible while it is the chosen one.
        if (selected != "" && !inPack && !own.Any(o => Same(o.Path, selected))) own.Add((selected, Sounds.DisplayName(selected)));
        groups.Add(("own", L.T("Senin seslerin", "Your sounds"), own, new()));
        // Favorites keep their pack label; a favorite whose file is gone is left out.
        var labels = new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase);
        foreach (var (path, label) in own) labels.TryAdd(path, label);
        foreach (var x in packs.SelectMany(p => p.Sounds)) labels.TryAdd(x.Path, x.Label);
        var favorites = App.Prefs.FavoriteSounds.Where(f => labels.ContainsKey(f)).Select(f => (f, labels[f])).ToList();
        if (favorites.Count > 0) groups.Add(("fav", "★ " + L.T("Favoriler", "Favorites"), favorites, new()));
        foreach (var pack in packs)
        {
            var main = pack.Sounds.Where(x => x.Category == category).Select(x => (x.Path, x.Label)).DistinctBy(x => x.Path, StringComparer.OrdinalIgnoreCase).ToList();
            var rest = pack.Sounds.Where(x => x.Category != category && !main.Any(m => Same(m.Path, x.Path))).Select(x => (x.Path, x.Label))
                .DistinctBy(x => x.Path, StringComparer.OrdinalIgnoreCase).ToList();
            if (main.Count + rest.Count > 0) groups.Add((pack.Name, pack.Title, main, rest));
        }
        var order = App.Prefs.SoundCardOrder;
        // A card never moved goes last, except Favorites, which starts at the top.
        groups = groups.OrderBy(g => order.IndexOf(g.Key) is int k && k >= 0 ? k : g.Key == "fav" ? -1 : int.MaxValue).ToList();

        var open = groups.FirstOrDefault(g => g.Key == openCard);
        if (open.Key != null)
        {
            var back = new Button { Style = (Style)FindResource("Btn"), Content = L.T("← Tüm sesler", "← All sounds"), HorizontalAlignment = HorizontalAlignment.Left };
            back.Click += (_, _) => { openCard = null; ShowPage(page); };
            Items.Children.Add(back);
            Items.Children.Add(new TextBlock { Text = open.Title, FontSize = 16, FontWeight = FontWeights.SemiBold, Margin = new Thickness(0, 16, 0, 10) });
            AddSection(open.Key is "own" or "fav" ? null : L.T("Bu an için", "For this moment"), open.Main, selected, done);
            AddSection(L.T("Diğer sesler", "Other sounds"), open.Others, selected, done);
            return;
        }

        Items.Children.Add(new TextBlock
        {
            Text = L.T("Bir karta tıkla, sesleri açılsın. Kartları sürükleyerek ya da Alt + ← → ile yerini değiştirebilirsin. Bir sesi ☆ ile favorilere ekle.",
                "Click a card to open its sounds. Drag the cards, or use Alt + ← →, to change their order. Star a sound with ☆ to add it to Favorites."),
            FontSize = 12, Foreground = (Brush)FindResource("Dim"), Margin = new Thickness(0, 0, 0, 12), TextWrapping = TextWrapping.Wrap,
        });
        var wrap = new WrapPanel();
        var keys = groups.Select(g => g.Key).ToList();
        foreach (var g in groups)
        {
            var chosen = g.Main.Concat(g.Others).FirstOrDefault(x => Same(x.Path, selected));
            wrap.Children.Add(GroupCard(g.Key, g.Title, g.Main.Count, g.Main.Count + g.Others.Count, chosen.Label, keys));
        }
        Items.Children.Add(wrap);
        if (packs.Count == 0)
            Items.Children.Add(new TextBlock
            {
                Text = L.T("Daha fazla ses için soldaki Ses paketleri bölümünden paket ekleyebilirsin.", "Add more sounds from Sound packs on the left."),
                Foreground = (Brush)FindResource("Dim"), FontSize = 12.5, Margin = new Thickness(0, 6, 0, 0),
            });
    }

    static bool Same(string a, string b) => string.Equals(a, b, StringComparison.OrdinalIgnoreCase);

    void AddSection(string? title, List<(string Path, string Label)> sounds, string selected, bool done)
    {
        if (sounds.Count == 0) return;
        if (title != null)
            Items.Children.Add(new TextBlock { Text = title, FontSize = 12.5, Foreground = (Brush)FindResource("Dim"), Margin = new Thickness(0, 4, 0, 8) });
        var wrap = new WrapPanel { Margin = new Thickness(0, 0, 0, 8) };
        foreach (var (path, label) in sounds) wrap.Children.Add(SoundCard(path, label, selected, done));
        Items.Children.Add(wrap);
    }

    UIElement GroupCard(string key, string title, int forNow, int total, string? chosen, List<string> keys)
    {
        var body = new StackPanel { Width = 196 };
        body.Children.Add(new TextBlock { Text = title, FontSize = 13.5, FontWeight = FontWeights.SemiBold, TextTrimming = TextTrimming.CharacterEllipsis });
        body.Children.Add(new TextBlock
        {
            Text = key is "own" or "fav" ? L.T($"{total} ses", $"{total} sounds") : L.T($"{total} ses · {forNow} tanesi bu an için", $"{total} sounds · {forNow} for this moment"),
            FontSize = 11.5, Foreground = (Brush)FindResource("Dim"), Margin = new Thickness(0, 3, 0, 0),
        });
        body.Children.Add(new TextBlock
        {
            Text = chosen != null ? "✓ " + chosen : " ", FontSize = 11.5, Foreground = (Brush)FindResource("Accent"),
            TextTrimming = TextTrimming.CharacterEllipsis, Margin = new Thickness(0, 6, 0, 0),
        });
        var card = new RadioButton
        {
            Style = (Style)FindResource("Pick"), GroupName = "card", Content = body, Padding = new Thickness(14, 12, 12, 12),
            Margin = new Thickness(0, 0, 10, 10), IsChecked = chosen != null, AllowDrop = true, ToolTip = title,
        };
        card.Click += (_, _) => { openCard = key; ShowPage(page); };
        card.PreviewMouseLeftButtonDown += (_, e) => dragStart = e.GetPosition(this);
        card.PreviewMouseMove += (_, e) =>
        {
            if (e.LeftButton != System.Windows.Input.MouseButtonState.Pressed) return;
            var moved = e.GetPosition(this) - dragStart;
            if (Math.Abs(moved.X) < SystemParameters.MinimumHorizontalDragDistance && Math.Abs(moved.Y) < SystemParameters.MinimumVerticalDragDistance) return;
            DragDrop.DoDragDrop(card, key, DragDropEffects.Move);
            e.Handled = true;
        };
        card.Drop += (_, e) =>
        {
            if (e.Data.GetData(typeof(string)) is string from && from != key) MoveCard(keys, from, keys.IndexOf(key));
        };
        card.PreviewKeyDown += (_, e) =>
        {
            if (System.Windows.Input.Keyboard.Modifiers != System.Windows.Input.ModifierKeys.Alt) return;
            int at = keys.IndexOf(key), step = e.SystemKey == System.Windows.Input.Key.Left ? -1 : e.SystemKey == System.Windows.Input.Key.Right ? 1 : 0;
            if (step == 0 || at + step < 0 || at + step >= keys.Count) return;
            MoveCard(keys, key, at + step);
            e.Handled = true;
            // Keep the moved card under the keyboard.
            Dispatcher.BeginInvoke(() => (Items.Children.OfType<WrapPanel>().FirstOrDefault()?.Children[at + step] as UIElement)?.Focus(),
                System.Windows.Threading.DispatcherPriority.Input);
        };
        return card;
    }

    void MoveCard(List<string> keys, string key, int to)
    {
        keys.Remove(key);
        keys.Insert(Math.Clamp(to, 0, keys.Count), key);
        App.Prefs.SoundCardOrder = keys.ToList();
        App.Prefs.Save();
        ShowPage(page);
    }

    // The registry list, filtered by the search box; added packs first.
    async void ShowPacks()
    {
        Items.Children.Clear();
        if (registry == null)
        {
            PackStatus.Text = L.T("Liste yükleniyor…", "Loading the list…");
            try { registry = await SoundPacks.Registry(); }
            catch (Exception)
            {
                PackStatus.Text = L.T("Liste alınamadı. İnternet bağlantını kontrol et.", "Could not load the list. Check your connection.");
                return;
            }
            if (page != "packs") return;
            Items.Children.Clear();
        }
        var have = SoundPacks.Installed().Select(p => p.Name).ToHashSet();
        string q = PackFilter.Text.Trim();
        var match = registry.Where(p => q == "" || p.Name.Contains(q, StringComparison.OrdinalIgnoreCase) || p.Title.Contains(q, StringComparison.OrdinalIgnoreCase)
                || p.Description.Contains(q, StringComparison.OrdinalIgnoreCase) || p.Language.StartsWith(q, StringComparison.OrdinalIgnoreCase)
                || p.Tags.Any(t => t.Contains(q, StringComparison.OrdinalIgnoreCase)))
            .OrderByDescending(p => have.Contains(p.Name)).ThenBy(p => p.Trust switch { "official" => 0, "verified" => 1, _ => 2 }).ThenBy(p => p.Title, StringComparer.CurrentCulture)
            .ToList();
        const int limit = 60;
        PackStatus.Text = match.Count > limit ? L.T($"{match.Count} paketten ilk {limit}", $"First {limit} of {match.Count}") : L.T($"{match.Count} paket", $"{match.Count} packs");
        foreach (var p in match.Take(limit)) Items.Children.Add(PackRow(p, have.Contains(p.Name)));
    }

    UIElement PackRow(RegistryPack p, bool installed)
    {
        var button = new Button
        {
            Style = (Style)FindResource(installed ? "Btn" : "AccentBtn"), MinWidth = 86, VerticalAlignment = VerticalAlignment.Center,
            Content = busy.Contains(p.Name) ? L.T("İndiriliyor…", "Downloading…") : installed ? L.T("Kaldır", "Remove") : L.T("Ekle", "Add"),
            IsEnabled = !busy.Contains(p.Name),
        };
        button.Click += async (_, _) =>
        {
            if (installed) { SoundPacks.Remove(p.Name); ShowPacks(); return; }
            busy.Add(p.Name);
            button.Content = L.T("İndiriliyor…", "Downloading…");
            button.IsEnabled = false;
            try
            {
                var (saved, skipped) = await SoundPacks.Install(p);
                PackStatus.Text = skipped == 0 ? L.T($"{p.Title}: {saved} ses eklendi", $"{p.Title}: {saved} sounds added")
                    : L.T($"{p.Title}: {saved} ses eklendi, çalınamayan {skipped} ses atlandı", $"{p.Title}: {saved} sounds added, {skipped} unplayable skipped");
            }
            catch (Exception)
            {
                PackStatus.Text = L.T($"{p.Title} indirilemedi.", $"Could not download {p.Title}.");
            }
            busy.Remove(p.Name);
            if (page == "packs") { string status = PackStatus.Text; ShowPacks(); PackStatus.Text = status; }
        };
        var text = new StackPanel { VerticalAlignment = VerticalAlignment.Center, Margin = new Thickness(0, 0, 12, 0) };
        text.Children.Add(new TextBlock { Text = p.Title, FontSize = 13.5, FontWeight = FontWeights.SemiBold, TextTrimming = TextTrimming.CharacterEllipsis });
        string trust = p.Trust switch { "official" => L.T("resmi", "official"), "verified" => L.T("doğrulanmış", "verified"), _ => L.T("topluluk", "community") };
        text.Children.Add(new TextBlock
        {
            Text = $"{p.Language} · {L.T($"{p.Count} ses", $"{p.Count} sounds")} · {trust} · {p.License}" + (installed ? "  ·  " + L.T("ekli", "added") : ""),
            FontSize = 11.5, Foreground = (Brush)FindResource(installed ? "Accent" : "Dim"), Margin = new Thickness(0, 2, 0, 0),
        });
        if (p.Description != "")
            text.Children.Add(new TextBlock { Text = p.Description, FontSize = 11.5, Foreground = (Brush)FindResource("Dim"), TextTrimming = TextTrimming.CharacterEllipsis, Margin = new Thickness(0, 2, 0, 0) });
        var line = new DockPanel();
        DockPanel.SetDock(button, Dock.Right);
        line.Children.Add(button);
        line.Children.Add(text);
        return new Border
        {
            Background = (Brush)FindResource("Panel"), BorderBrush = (Brush)FindResource("Line"), BorderThickness = new Thickness(1),
            CornerRadius = new CornerRadius(10), Padding = new Thickness(14, 10, 12, 10), Margin = new Thickness(0, 0, 0, 8), Child = line,
        };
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

    UIElement ThemeCard(ClaudeTheme.Look look, string current)
    {
        Brush Paint(string hex) => (Brush)new BrushConverter().ConvertFromString(hex)!;
        var swatch = new Grid { Width = 150, Height = 84 };
        swatch.Children.Add(new Border { Background = Paint(look.Page), CornerRadius = new CornerRadius(8) });
        swatch.Children.Add(new Border
        {
            Background = Paint(look.Card), CornerRadius = new CornerRadius(6), Margin = new Thickness(14, 14, 40, 30),
        });
        swatch.Children.Add(new Border
        {
            Background = Paint(look.Accent), CornerRadius = new CornerRadius(6), Width = 26, Height = 26,
            HorizontalAlignment = HorizontalAlignment.Right, VerticalAlignment = VerticalAlignment.Bottom, Margin = new Thickness(0, 0, 10, 10),
        });
        string name = L.T(look.Turkish, look.English);
        var body = new StackPanel { Width = 150 };
        body.Children.Add(swatch);
        body.Children.Add(new TextBlock { Text = name, FontSize = 12.5, FontWeight = FontWeights.SemiBold, Margin = new Thickness(0, 8, 0, 0) });
        body.Children.Add(new TextBlock
        {
            Text = look.Slug == "" ? L.T("Tema yok", "No theme") : look.DarkOnly ? L.T("Yalnızca koyu, hareketli arka plan", "Dark only, moving backdrop") : L.T("Açık ve koyu, hareketli arka plan", "Light and dark, moving backdrop"),
            FontSize = 11.5, Foreground = (Brush)FindResource("Dim"), TextWrapping = TextWrapping.Wrap, Margin = new Thickness(0, 2, 0, 0),
        });
        var card = new RadioButton
        {
            Style = (Style)FindResource("Pick"), GroupName = "theme", Content = body, Padding = new Thickness(8),
            Margin = new Thickness(0, 0, 12, 12), IsChecked = look.Slug == current, ToolTip = name,
        };
        System.Windows.Automation.AutomationProperties.SetName(card, name);
        card.Checked += (_, _) => ClaudeTheme.Set(look.Slug);
        return card;
    }

    UIElement SoundCard(string path, string label, string selected, bool done)
    {
        var play = new Button
        {
            Style = (Style)FindResource("Btn"), Content = "▶", Padding = new Thickness(9, 4, 9, 4), FontSize = 11,
            ToolTip = L.T("Dinle", "Listen"), Visibility = path == "" ? Visibility.Hidden : Visibility.Visible, Margin = new Thickness(8, 0, 0, 0),
        };
        play.Click += (_, e) => { Sounds.Play(path, App.Prefs.Volume, force: true); e.Handled = true; };
        bool favorite = App.Prefs.FavoriteSounds.Contains(path, StringComparer.OrdinalIgnoreCase);
        var star = new Button
        {
            Style = (Style)FindResource("Btn"), Content = favorite ? "★" : "☆", Padding = new Thickness(8, 4, 8, 4), FontSize = 12,
            Foreground = (Brush)FindResource(favorite ? "Accent" : "Dim"), Margin = new Thickness(6, 0, 0, 0),
            ToolTip = favorite ? L.T("Favorilerden çıkar", "Remove from favorites") : L.T("Favorilere ekle", "Add to favorites"),
            Visibility = path == "" ? Visibility.Collapsed : Visibility.Visible,
        };
        System.Windows.Automation.AutomationProperties.SetName(star, (string)star.ToolTip);
        star.Click += (_, e) =>
        {
            e.Handled = true;
            if (favorite) App.Prefs.FavoriteSounds.RemoveAll(f => Same(f, path)); else App.Prefs.FavoriteSounds.Add(path);
            App.Prefs.Save();
            ShowPage(page);
        };
        var name = new TextBlock { Text = label, FontSize = 12.5, TextTrimming = TextTrimming.CharacterEllipsis, VerticalAlignment = VerticalAlignment.Center };
        var line = new DockPanel { Width = 214 };
        DockPanel.SetDock(play, Dock.Right);
        DockPanel.SetDock(star, Dock.Right);
        line.Children.Add(play);
        line.Children.Add(star);
        line.Children.Add(name);
        var card = new RadioButton
        {
            Style = (Style)FindResource("Pick"), GroupName = "sound", Content = line, Padding = new Thickness(12, 8, 8, 8),
            Margin = new Thickness(0, 0, 10, 10), IsChecked = string.Equals(path, selected, StringComparison.OrdinalIgnoreCase),
            ToolTip = path == "" ? L.T("Ses çalmaz", "Plays nothing") : label + "\n" + path,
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
