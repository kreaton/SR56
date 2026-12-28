using System.Diagnostics;
using Avalonia.Controls;
using Avalonia.Input;
using Avalonia.Input.Platform;
using Avalonia.Interactivity;
using Avalonia.Layout;
using Avalonia.Media;
using Avalonia.Platform;
using Avalonia.Platform.Storage;
using Avalonia.Threading;
using Sr56.Core;

namespace Sr56.App;

public partial class MainWindow : Window
{
    static readonly FontFamily Mono = new("Cascadia Mono, Consolas, Menlo, DejaVu Sans Mono, monospace");
    static readonly IBrush Current = new SolidColorBrush(Color.Parse("#7A4A10"));
    static readonly DisplayText Busy = new("-          ", "-  ");
    static readonly FilePickerFileType[] FileTypes = [new("SR-56 program") { Patterns = ["*.txt"], MimeTypes = ["text/plain"] }, FilePickerFileTypes.All];
    const int SlowStepMs = 50, HeldStepMs = 250, PauseMs = 500, MaxTapeLines = 2000;

    readonly CalculatorView _view = new();
    readonly DispatcherTimer _timer = new(DispatcherPriority.Input) { Interval = TimeSpan.FromMilliseconds(15) };
    readonly List<string> _tape = [];
    Calculator? _calc;              // null while switched off
    bool _grads, _pauseHeld, _closing, _tapeChanged;
    long _pausedUntil, _nextStep;

    IStorageFile? _file;
    string _savedText = "";

    public MainWindow() : this(null) { }

    public MainWindow(string? path)
    {
        InitializeComponent();
        Face.Child = _view;
        Tape.FontFamily = Mono;
        for (int i = 0; i < Calculator.ProgramSize; i++)
            ProgramRows.Children.Add(new TextBlock { FontFamily = Mono, FontSize = 13, Padding = new(6, 1) });
        for (int i = 0; i < 11; i++)
            RegisterRows.Children.Add(new TextBlock { FontFamily = Mono, FontSize = 15, Padding = new(6, 4) });

        foreach (var uri in AssetLoader.GetAssets(new Uri("avares://Sr56/samples"), null).OrderBy(u => u.AbsolutePath, StringComparer.Ordinal))
        {
            var name = Path.GetFileNameWithoutExtension(uri.AbsolutePath);
            var item = new MenuItem { Header = char.ToUpperInvariant(name[0]) + name[1..].Replace('-', ' ') };
            item.Click += async (_, _) =>
            {
                if (!await ConfirmDiscard()) return;
                using var reader = new StreamReader(AssetLoader.Open(uri));
                Load(reader.ReadToEnd(), null);
            };
            SamplesItem.Items.Add(item);
        }

        _view.KeyPressed += Press;
        _view.PauseHeld += held => _pauseHeld = held;
        _view.AngleSwitched += () => { _grads = !_grads; if (_calc is not null) _calc.Grads = _grads; Refresh(); };
        _view.PowerSwitched += OnPower;
        _timer.Tick += (_, _) => Tick();
        PowerOn();
        _savedText = ProgramText();
        _timer.Start();

        Opened += async (_, _) =>
        {
            SetShortcuts();
            if (Screens.ScreenFromWindow(this) is { } screen)
                Height = Math.Min(Height, screen.WorkingArea.Height / screen.Scaling - 40);
            Focus();
            if (path is not null && await StorageProvider.TryGetFileFromPathAsync(Path.GetFullPath(path)) is { } file) await LoadFile(file);
        };
    }

    void SetShortcuts()
    {
        var cmd = Avalonia.Application.Current?.PlatformSettings?.HotkeyConfiguration.CommandModifiers ?? KeyModifiers.Control;
        void Set(MenuItem item, Key key, KeyModifiers mods) => item.HotKey = item.InputGesture = new KeyGesture(key, mods);
        Set(NewItem, Key.N, cmd);
        Set(OpenItem, Key.O, cmd);
        Set(SaveItem, Key.S, cmd);
        Set(SaveAsItem, Key.S, cmd | KeyModifiers.Shift);
        Set(GuideItem, Key.F1, KeyModifiers.None);
    }

    // ------------------------------------------------------------- calculator

    void PowerOn()
    {
        _calc = new Calculator { Grads = _grads };
        _calc.Print += line =>
        {
            _tape.Add(line);
            if (_tape.Count > MaxTapeLines) _tape.RemoveAt(0);
            _tapeChanged = true;
        };
        _calc.Paused += () => _pausedUntil = Environment.TickCount64 + PauseMs;
        Refresh();
    }

    async void OnPower()
    {
        if (_calc is null) { PowerOn(); return; }
        if (!await ConfirmDiscard()) return;
        _calc = null;
        Notes.Text = "";
        SetFile(null);
        _savedText = ProgramText();
        Refresh();
    }

    void Press(int key)
    {
        if (_calc is null) return;
        _calc.Press(key);
        _pausedUntil = 0;
        _nextStep = Environment.TickCount64;
        Refresh();
    }

    void Tick()
    {
        long now = Environment.TickCount64;
        if (_calc is { Running: true } calc && now >= _pausedUntil)
        {
            if (_pauseHeld || SlowItem.IsChecked)
            {
                if (now < _nextStep) return;
                calc.Step();
                _nextStep = now + (_pauseHeld ? HeldStepMs : SlowStepMs);
            }
            else
            {
                // Work in short bursts so that R/S and the window stay responsive.
                long start = Stopwatch.GetTimestamp();
                while (calc.Running && _pausedUntil <= now && Stopwatch.GetElapsedTime(start).TotalMilliseconds < 8) calc.Step();
            }
            Refresh();
        }
        else if (_calc is { Error: true } or { Running: true }) Refresh();
    }

    void Refresh()
    {
        long now = Environment.TickCount64;
        _view.SetSwitches(_grads, _calc is not null, _calc?.Second ?? false);
        _view.Display.Text = _calc switch
        {
            null => default,
            { Running: true } when now >= _pausedUntil && !_pauseHeld => Busy,
            { Error: true, Learn: false } when now / 300 % 2 == 0 => default,
            _ => _calc.Display,
        };

        var status = new List<string>();
        if (_calc is null) status.Add("Off");
        else
        {
            status.Add(_calc.Running ? "Running" : _calc.Learn ? "Learn" : "Calculate");
            status.Add(_calc.Radians ? "Radians" : _grads ? "Grads" : "Degrees");
            status.Add($"Location {_calc.Pc:00}");
            if (_calc.Second) status.Add("2nd");
            if (_calc.Inverse) status.Add("INV");
            if (_calc.Fix is { } fix) status.Add($"fix {fix}");
            if (_calc.Error) status.Add("Error: press CE or CLR");
        }
        Status.Text = string.Join("   ·   ", status);
        if (Panel.IsVisible) RefreshPanel();
    }

    void RefreshPanel()
    {
        for (int i = 0; i < Calculator.ProgramSize; i++)
        {
            var row = (TextBlock)ProgramRows.Children[i];
            int code = _calc?.Program[i] ?? 0;
            row.Text = $"{i:00}  {code:00}  {Op.Names[code]}";
            bool here = _calc?.Pc == i;
            if (here == (row.Background is not null)) continue;
            row.Background = here ? Current : null;
            if (here && _calc is { Running: false }) row.BringIntoView();
        }
        for (int i = 0; i < 11; i++)
        {
            var value = _calc is null ? Num.Zero : i < 10 ? _calc.Registers[i] : _calc.T;
            ((TextBlock)RegisterRows.Children[i]).Text = $"{(i < 10 ? $"R{i}" : "T ")}  {value,16}";
        }
        if (_tapeChanged)
        {
            _tapeChanged = false;
            Tape.Text = string.Join('\n', _tape);
            Dispatcher.UIThread.Post(TapeScroll.ScrollToEnd, DispatcherPriority.Background);
        }
    }

    // --------------------------------------------------------------- keyboard

    static bool InTextBox(RoutedEventArgs e) => e.Source is TextBox or SelectableTextBlock;

    protected override void OnTextInput(TextInputEventArgs e)
    {
        base.OnTextInput(e);
        if (e.Handled || InTextBox(e) || e.Text is not { Length: 1 } text) return;
        if (KeyMap.FromChar(text[0]) is { } key) { PressFromKeyboard(key); e.Handled = true; }
    }

    protected override void OnKeyDown(KeyEventArgs e)
    {
        base.OnKeyDown(e);
        if (e.Handled || InTextBox(e) || e.KeyModifiers != KeyModifiers.None) return;
        int? key = e.Key switch
        {
            Key.Enter => Op.Eq,
            Key.Escape => Op.Clr,
            Key.Back => Op.Ce,
            Key.Home => Op.Rst,
            Key.F9 => Op.Chs,
            Key.F10 => Op.Sst,
            _ => null,
        };
        if (key is { } k) { PressFromKeyboard(k); e.Handled = true; }
    }

    void PressFromKeyboard(int key) { _view.Flash(key); Press(key); }

    // ------------------------------------------------------------------ files

    string ProgramText() => ProgramFile.Write(_calc?.Program.ToArray() ?? new int[Calculator.ProgramSize], Notes.Text ?? "");

    void SetFile(IStorageFile? file)
    {
        _file = file;
        Title = file is null ? "SR-56 Simulator" : $"{file.Name} - SR-56 Simulator";
    }

    void Load(string text, IStorageFile? file)
    {
        var (steps, notes) = ProgramFile.Read(text);
        if (_calc is null) PowerOn();
        _calc!.LoadProgram(steps);
        Notes.Text = notes;
        SetFile(file);
        _savedText = ProgramText();
        Refresh();
        Focus();
    }

    async Task LoadFile(IStorageFile file)
    {
        try
        {
            await using var stream = await file.OpenReadAsync();
            using var reader = new StreamReader(stream);
            Load(await reader.ReadToEndAsync(), file);
        }
        catch (Exception e) when (e is FormatException or IOException or UnauthorizedAccessException)
        {
            await Ask($"{file.Name} could not be opened.\n\n{e.Message}", "OK");
        }
    }

    async void OnNew(object? sender, RoutedEventArgs e)
    {
        if (!await ConfirmDiscard()) return;
        _calc?.LoadProgram([]);
        Notes.Text = "";
        SetFile(null);
        _savedText = ProgramText();
        Refresh();
    }

    async void OnOpen(object? sender, RoutedEventArgs e)
    {
        if (!await ConfirmDiscard()) return;
        var files = await StorageProvider.OpenFilePickerAsync(new() { Title = "Open program", FileTypeFilter = FileTypes });
        if (files is [var file, ..]) await LoadFile(file);
    }

    async void OnSave(object? sender, RoutedEventArgs e) => await Save(_file);
    async void OnSaveAs(object? sender, RoutedEventArgs e) => await Save(null);

    async Task<bool> Save(IStorageFile? file)
    {
        file ??= await StorageProvider.SaveFilePickerAsync(new()
        {
            Title = "Save program", SuggestedFileName = _file?.Name ?? "program.txt", DefaultExtension = "txt", FileTypeChoices = FileTypes,
        });
        if (file is null) return false;
        var text = ProgramText();
        try
        {
            await using var stream = await file.OpenWriteAsync();
            if (stream.CanSeek) stream.SetLength(0);
            await using var writer = new StreamWriter(stream);
            await writer.WriteAsync(text);
        }
        catch (Exception e) when (e is IOException or UnauthorizedAccessException)
        {
            await Ask($"{file.Name} could not be saved.\n\n{e.Message}", "OK");
            return false;
        }
        SetFile(file);
        _savedText = text;
        return true;
    }

    /// <summary>Offers to save a changed program; false means the user cancelled.</summary>
    async Task<bool> ConfirmDiscard()
    {
        if (ProgramText() == _savedText) return true;
        return await Ask("The program has changes that are not saved.", "Save", "Don't save", "Cancel") switch
        {
            0 => await Save(_file),
            1 => true,
            _ => false,
        };
    }

    async Task<int> Ask(string message, params string[] buttons)
    {
        var row = new StackPanel { Orientation = Orientation.Horizontal, Spacing = 8, HorizontalAlignment = HorizontalAlignment.Right };
        var dialog = new Window
        {
            Title = "SR-56 Simulator", Width = 420, SizeToContent = SizeToContent.Height, CanResize = false, ShowInTaskbar = false,
            WindowStartupLocation = WindowStartupLocation.CenterOwner,
            Content = new StackPanel
            {
                Margin = new(20), Spacing = 20,
                Children = { new TextBlock { Text = message, TextWrapping = TextWrapping.Wrap }, row },
            },
        };
        int answer = -1;
        for (int i = 0; i < buttons.Length; i++)
        {
            int n = i;
            var b = new Button { Content = buttons[i], IsDefault = i == 0, IsCancel = i == buttons.Length - 1 };
            b.Click += (_, _) => { answer = n; dialog.Close(); };
            row.Children.Add(b);
        }
        await dialog.ShowDialog(this);
        return answer;
    }

    protected override async void OnClosing(WindowClosingEventArgs e)
    {
        base.OnClosing(e);
        if (_closing || ProgramText() == _savedText) return;
        e.Cancel = true;
        if (!await ConfirmDiscard()) return;
        _closing = true;
        Close();
    }

    // ------------------------------------------------------------- other menus

    void OnExit(object? sender, RoutedEventArgs e) => Close();

    async void OnCopy(object? sender, RoutedEventArgs e)
    {
        if (_calc is null || Clipboard is null) return;
        var d = _calc.Display;
        // "4.09" with an exponent becomes 4.E09, which other programs can read.
        await Clipboard.SetTextAsync(d.Exponent.Length == 0 ? d.Mantissa : $"{d.Mantissa}E{d.Exponent.Trim()}");
    }

    void OnPanel(object? sender, RoutedEventArgs e)
    {
        bool show = PanelItem.IsChecked;
        Panel.IsVisible = show;
        Body.ColumnDefinitions[1].Width = new(show ? 300 : 0);
        if (WindowState == WindowState.Normal) Width = Math.Max(MinWidth, Width + (show ? 300 : -300));
        Refresh();
    }

    void OnTearOff(object? sender, RoutedEventArgs e) { _tape.Clear(); _tapeChanged = true; Refresh(); Focus(); }

    void OnAbout(object? sender, RoutedEventArgs e) => ShowAbout();

    public async void ShowAbout()
    {
        if (OwnedWindows.OfType<AboutWindow>().Any()) return;   // the menu of a Mac still works while About is open
        await new AboutWindow(this).ShowDialog(this);
    }

    GuideWindow? _guide;

    void OnGuide(object? sender, RoutedEventArgs e)
    {
        if (_guide is not null) { _guide.Activate(); return; }
        _guide = new GuideWindow();
        _guide.Closed += (_, _) => _guide = null;
        _guide.Show(this);
    }
}
