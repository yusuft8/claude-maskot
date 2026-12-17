using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Shapes;
using System.Windows.Threading;

namespace ClaudeMaskot;

public partial class MascotWindow : Window
{
    readonly List<Pet> pets;
    readonly Watcher watcher = new();
    readonly DispatcherTimer frameTimer = new() { Interval = TimeSpan.FromMilliseconds(120) };
    readonly DispatcherTimer dataTimer = new() { Interval = TimeSpan.FromSeconds(1) };

    Pet pet;
    int frame;
    int row;
    int ticks;
    string mood = "idle";
    int burstRow;
    DateTime burstUntil = DateTime.MinValue;
    bool dragging;
    double dragLastLeft;
    string chatKey = "";

    public MascotWindow(List<Pet> pets)
    {
        InitializeComponent();
        this.pets = pets;
        pet = pets.FirstOrDefault(p => p.Slug == App.Prefs.Pet) ?? pets[0];

        watcher.Done += s => Celebrate();
        watcher.Question += s => { Burst(6, 2); Sounds.Play(App.Prefs.QuestionSound, App.Prefs.Volume); };

        Sprite.MouseLeftButtonDown += OnSpriteDown;
        LocationChanged += (_, _) => OnMoved();
        // The chat list grows and shrinks; keep the window on screen. Before Loaded, Top is not set yet.
        SizeChanged += (_, _) => { if (IsLoaded && !dragging) Dock(App.Prefs.Edge, Top); };
        ContextMenu = BuildMenu();
        ChatHeaderBar.MouseLeftButtonUp += (_, _) => { App.Prefs.ChatsCollapsed = !App.Prefs.ChatsCollapsed; App.Prefs.Save(); ApplyLayout(); };
        BarsCard.MouseLeftButtonUp += (_, _) => { App.Prefs.BarsCollapsed = !App.Prefs.BarsCollapsed; App.Prefs.Save(); ApplyLayout(); };
        ApplyLayout();

        frameTimer.Tick += (_, _) => Animate();
        dataTimer.Tick += (_, _) => Refresh();
        Loaded += (_, _) =>
        {
            Dock(App.Prefs.Edge, App.Prefs.Top ?? SystemParameters.WorkArea.Bottom - ActualHeight - 12);
            Refresh();
            Burst(8, 2);
            frameTimer.Start();
            dataTimer.Start();
        };
    }

    // ---- Size and collapsed parts ------------------------------------------------

    public const double MinScale = 0.4, MaxScale = 1.2;

    public void SetScale(double scale)
    {
        App.Prefs.Scale = Math.Clamp(scale, MinScale, MaxScale);
        App.Prefs.Save();
        ApplyLayout();
    }

    public void ApplyLayout()
    {
        double scale = Math.Clamp(App.Prefs.Scale, MinScale, MaxScale);
        Sprite.Width = Pets.CellWidth * scale;
        Sprite.Height = Pets.CellHeight * scale;
        BarsFull.Visibility = App.Prefs.BarsCollapsed ? Visibility.Collapsed : Visibility.Visible;
        BarsMini.Visibility = App.Prefs.BarsCollapsed ? Visibility.Visible : Visibility.Collapsed;
        ChatScroll.Visibility = App.Prefs.ChatsCollapsed ? Visibility.Collapsed : Visibility.Visible;
        ChatChevron.Text = App.Prefs.ChatsCollapsed ? "▸" : "▾";
        ChatHeaderBar.Margin = new Thickness(8, 0, 6, App.Prefs.ChatsCollapsed ? 0 : 4);
        // Wide enough for mascot and bars side by side, never narrower than the chat list needs.
        BarsCard.Measure(new Size(double.PositiveInfinity, double.PositiveInfinity));
        Width = Math.Max(250, Sprite.Width + BarsCard.DesiredSize.Width + 8);
        if (IsLoaded) Dock(App.Prefs.Edge, Top);
    }

    // ---- Character and animation -------------------------------------------------

    public void SetPet(string slug)
    {
        var next = pets.FirstOrDefault(p => p.Slug == slug);
        if (next == null) return;
        pet = next;
        App.Prefs.Pet = slug;
        App.Prefs.Save();
        frame = 0;
        Burst(8, 2);
    }

    public void Celebrate()
    {
        Burst(8, 3);
        Sounds.Play(App.Prefs.DoneSound, App.Prefs.Volume);
    }

    public void AskPreview()
    {
        Burst(6, 2);
        Sounds.Play(App.Prefs.QuestionSound, App.Prefs.Volume, force: true);
    }

    void Burst(int spriteRow, double seconds)
    {
        burstRow = spriteRow;
        burstUntil = DateTime.UtcNow.AddSeconds(seconds);
        frame = 0;
    }

    void Animate()
    {
        int wanted;
        if (dragging) wanted = row is 1 or 2 ? row : 1;
        else if (DateTime.UtcNow < burstUntil) wanted = burstRow;
        else wanted = mood == "waiting" ? 6 : mood == "busy" ? 7 : 0;
        if (wanted != row) { row = wanted; frame = 0; }
        else frame = (frame + 1) % Pets.FrameCounts[row];
        Sprite.Source = Pets.Frame(pet, row, frame);

        // Full-screen apps and the taskbar can cover the mascot; it takes the top back now and then.
        if (++ticks % 40 == 0 && !dragging && ContextMenu?.IsOpen != true) { Topmost = false; Topmost = true; }
    }

    // ---- Sessions and limits -----------------------------------------------------

    void Refresh()
    {
        var sessions = watcher.ReadSessions();
        mood = sessions.Any(s => s.Status == "waiting") ? "waiting" : sessions.Any(s => s.Status == "busy") ? "busy" : "idle";
        ShowChats(sessions);
        var (five, week) = Watcher.ReadUsage();
        ShowLimit(five, FivePct, FiveFill, FiveReset, FiveBox, "HH:mm", L.T("5 saatlik limit", "5-hour limit"));
        FiveMini.Text = L.T("5 saat  ", "5 hours  ") + FivePct.Text;
        ShowLimit(week, WeekPct, WeekFill, WeekReset, WeekBox, "ddd HH:mm", L.T("Haftalık limit", "Weekly limit"));
        WeekMini.Text = L.T("Hafta   ", "Week     ") + WeekPct.Text;
    }

    static void ShowLimit(Limit? limit, TextBlock pct, Border fill, TextBlock reset, FrameworkElement box, string format, string title)
    {
        if (limit == null)
        {
            pct.Text = "–";
            fill.Height = 0;
            reset.Text = "";
            box.ToolTip = title + L.T(": henüz veri yok. Bir Claude oturumunda mesaj gönderince gelir.", ": no data yet. It arrives after a message in a new Claude session.");
            return;
        }
        double value = Math.Clamp(limit.Percent, 0, 100);
        pct.Text = L.Percent(Math.Round(value));
        fill.Height = 78 * value / 100;
        fill.Background = (Brush)Application.Current.Resources["Accent"];
        if (value >= 90) fill.Background = new SolidColorBrush(Color.FromRgb(0xE5, 0x48, 0x4D));
        else if (value >= 70) fill.Background = new SolidColorBrush(Color.FromRgb(0xF0, 0xB4, 0x29));
        string when = limit.ResetsAt?.LocalDateTime.ToString(format, L.Culture) ?? "";
        reset.Text = when;
        box.ToolTip = title + ": " + L.Percent(value, "0.#") + L.T(" kullanıldı", " used") + (when == "" ? "" : L.T("\nSıfırlanma: ", "\nResets: ") + limit.ResetsAt?.LocalDateTime.ToString("dddd HH:mm", L.Culture));
    }

    void ShowChats(List<ChatSession> sessions)
    {
        string key = string.Join("|", sessions.Select(s => s.Id + s.Status + s.Name));
        if (key == chatKey) return;
        chatKey = key;
        int waiting = sessions.Count(x => x.Status == "waiting");
        // Collapsed, the header alone still tells when a chat waits for you.
        ChatHeader.Text = L.T("Sohbetler", "Chats") + (sessions.Count > 0 ? $" · {sessions.Count}" : "")
            + (waiting > 0 ? $" · {waiting} " + L.T("seni bekliyor", "waiting for you") : "");
        ChatList.Children.Clear();
        if (sessions.Count == 0)
        {
            ChatList.Children.Add(new TextBlock { Text = L.T("Açık sohbet yok", "No open chats"), Foreground = (Brush)FindResource("Dim"), FontSize = 12, Margin = new Thickness(8, 2, 8, 4) });
            return;
        }
        foreach (var s in sessions) ChatList.Children.Add(ChatRow(s));
    }

    UIElement ChatRow(ChatSession s)
    {
        var (color, label) = s.Status switch
        {
            "waiting" => (Color.FromRgb(0xF0, 0xB4, 0x29), s.WaitingFor == "permission prompt" ? L.T("İzin bekliyor", "Needs permission") : L.T("Seni bekliyor", "Waiting for you")),
            "busy" => (Color.FromRgb(0xD9, 0x77, 0x57), L.T("Çalışıyor", "Working")),
            _ => (Color.FromRgb(0x6F, 0x6B, 0x64), L.T("Boşta", "Idle")),
        };
        var dot = new Ellipse { Width = 8, Height = 8, Fill = new SolidColorBrush(color), Margin = new Thickness(2, 0, 9, 0), VerticalAlignment = VerticalAlignment.Center };
        var text = new StackPanel();
        text.Children.Add(new TextBlock { Text = s.Name, FontSize = 12.5, TextTrimming = TextTrimming.CharacterEllipsis });
        text.Children.Add(new TextBlock { Text = s.CanOpen ? label : label + " · terminal", FontSize = 10.5, Foreground = (Brush)FindResource("Dim") });
        var line = new DockPanel();
        DockPanel.SetDock(dot, System.Windows.Controls.Dock.Left);
        line.Children.Add(dot);
        line.Children.Add(text);
        var row = new Border
        {
            Child = line, Padding = new Thickness(8, 5, 8, 5), CornerRadius = new CornerRadius(8), Background = Brushes.Transparent,
            Cursor = s.CanOpen ? Cursors.Hand : Cursors.Arrow,
            ToolTip = s.CanOpen ? L.T("Sohbete git", "Open this chat") : L.T("Terminalde çalışan oturum, uygulamadan açılamaz", "Runs in a terminal, so it cannot be opened from here"),
        };
        row.MouseEnter += (_, _) => row.Background = (Brush)FindResource("Hover");
        row.MouseLeave += (_, _) => row.Background = Brushes.Transparent;
        if (s.CanOpen) row.MouseLeftButtonUp += (_, _) => OpenChat(s);
        return row;
    }

    static void OpenChat(ChatSession s)
    {
        try { Process.Start(new ProcessStartInfo(s.DeepLink) { UseShellExecute = true }); }
        catch (Exception ex) { MessageBox.Show(L.T("Sohbet açılamadı: ", "Could not open the chat: ") + ex.Message, "Claude Maskot"); }
    }

    // ---- Docking to a screen edge -------------------------------------------------

    void OnSpriteDown(object sender, MouseButtonEventArgs e)
    {
        if (e.ClickCount == 2) { ((App)Application.Current).OpenSettings(); return; }
        dragging = true;
        dragLastLeft = Left;
        try { DragMove(); } catch (InvalidOperationException) { }
        dragging = false;
        // Snaps to the nearer side once let go.
        var area = SystemParameters.WorkArea;
        Dock(Left + ActualWidth / 2 < area.Left + area.Width / 2 ? "left" : "right", Top);
    }

    void OnMoved()
    {
        if (!dragging) return;
        if (Left > dragLastLeft + 1) row = 1;
        else if (Left < dragLastLeft - 1) row = 2;
        dragLastLeft = Left;
    }

    void Dock(string edge, double top)
    {
        var area = SystemParameters.WorkArea;
        bool left = edge == "left";
        // Bars face the middle of the screen: mascot on the outer side.
        DockPanel.SetDock(Sprite, left ? System.Windows.Controls.Dock.Left : System.Windows.Controls.Dock.Right);
        DockPanel.SetDock(BarsCard, left ? System.Windows.Controls.Dock.Left : System.Windows.Controls.Dock.Right);
        Left = left ? area.Left + 4 : area.Right - Width - 4;
        double height = ActualHeight > 0 ? ActualHeight : 300;
        Top = Math.Clamp(top, area.Top, Math.Max(area.Top, area.Bottom - height));
        if (App.Prefs.Edge != edge || App.Prefs.Top != Top)
        {
            App.Prefs.Edge = edge;
            App.Prefs.Top = Top;
            App.Prefs.Save();
        }
    }

    public void ToggleVisible()
    {
        if (IsVisible) Hide(); else { Show(); Activate(); }
    }

    ContextMenu BuildMenu()
    {
        var menu = new ContextMenu();
        void Add(string header, Action act)
        {
            var item = new MenuItem { Header = header };
            item.Click += (_, _) => act();
            menu.Items.Add(item);
        }
        Add(L.T("Ayarlar…", "Settings…"), () => ((App)Application.Current).OpenSettings());
        Add(L.T("Diğer kenara geç", "Move to the other side"), () => Dock(App.Prefs.Edge == "left" ? "right" : "left", Top));
        Add(L.T("Gizle (tepsiden geri açılır)", "Hide (bring back from the tray)"), Hide);
        menu.Items.Add(new Separator());
        Add(L.T("Çıkış", "Quit"), () => ((App)Application.Current).Quit());
        return menu;
    }
}
