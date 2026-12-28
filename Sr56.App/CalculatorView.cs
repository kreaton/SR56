using Avalonia;
using Avalonia.Automation;
using Avalonia.Controls;
using Avalonia.Controls.Primitives;
using Avalonia.Controls.Presenters;
using Avalonia.Controls.Templates;
using Avalonia.Input;
using Avalonia.Interactivity;
using Avalonia.Layout;
using Avalonia.Media;
using Avalonia.Threading;
using Sr56.Core;

namespace Sr56.App;

/// <summary>The face of the calculator, drawn at the size of the reference photo (480 x 880).</summary>
public sealed class CalculatorView : Canvas
{
    static IBrush B(string c) => new SolidColorBrush(Color.Parse(c));
    static IBrush Gradient(string from, string to) => new LinearGradientBrush
    {
        StartPoint = RelativePoint.TopLeft,
        EndPoint = new RelativePoint(0, 1, RelativeUnit.Relative),
        GradientStops = { new(Color.Parse(from), 0), new(Color.Parse(to), 1) },
    };

    readonly Dictionary<int, Button> _keys = [];
    readonly Control _angleKnob, _powerKnob;

    public SegmentDisplay Display { get; } = new() { Width = 372, Height = 56 };
    public event Action<int>? KeyPressed;
    /// <summary>The ÷ (pause) key went down or up; holding it slows a running program.</summary>
    public event Action<bool>? PauseHeld;
    public event Action? AngleSwitched;
    public event Action? PowerSwitched;

    public CalculatorView()
    {
        Width = 480;
        Height = 880;

        Box(14, 5, 452, 870, Gradient("#23262C", "#0E1013"), radius: 12, border: "#3A3E46");
        Box(28, 16, 424, 846, Gradient("#1A1D23", "#101216"), radius: 6);
        // Display bezel
        Box(35, 41, 410, 222, B("#B9BCC0"), radius: 3);
        Box(39, 45, 402, 214, B("#15171B"));
        Box(42, 50, 396, 113, new RadialGradientBrush
        {
            GradientStops = { new(Color.Parse("#4A0508"), 0), new(Color.Parse("#260204"), 1) },
        });
        Place(Display, 54, 78);
        Label("G", 62, 183, 13, "#D0D0CC");
        Label("D", 214, 183, 13, "#D0D0CC");
        Label("ON", 420, 183, 13, "#D0D0CC");
        _angleKnob = Switch(74, 128, "Angle switch: G = grads, D = degrees", () => AngleSwitched?.Invoke());
        _powerKnob = Switch(252, 148, "Power switch. Switching off clears the program and the registers", () => PowerSwitched?.Invoke());
        // Name plate
        Box(39, 202, 402, 54, Gradient("#D9C07C", "#BFA25A"));
        Text("TEXAS INSTRUMENTS", 60, 221, 15, "#1B1812", FontWeight.SemiBold);
        Text("SR-56", 364, 219, 17, "#1B1812", FontWeight.Bold);
        // Keyboard frame
        Box(37, 270, 406, 554, B("#12151B"), border: "#6B5F3E");

        foreach (var k in KeyMap.Keys) AddKey(k);
    }

    public void SetSwitches(bool grads, bool on, bool second)
    {
        SetLeft(_angleKnob, grads ? 74 : 102);
        SetLeft(_powerKnob, on ? 282 : 252);
        _keys[Op.Second].BorderBrush = B(second ? "#FFFFFF" : "#5A3A08");
    }

    /// <summary>Shows a key as pressed for a moment, for presses from the PC keyboard.</summary>
    public void Flash(int code)
    {
        if (!_keys.TryGetValue(code, out var key)) return;
        key.Opacity = 0.6;
        DispatcherTimer.RunOnce(() => key.Opacity = 1, TimeSpan.FromMilliseconds(110));
    }

    void AddKey(KeyDef k)
    {
        var (from, to, fore, edge) = k.Kind switch
        {
            KeyKind.Orange => ("#FFC05A", "#EE9A2C", "#1C1408", "#5A3A08"),
            KeyKind.Cream => ("#F6EFDC", "#DDD3B8", "#1A1814", "#6E6650"),
            _ => ("#4A352B", "#33231B", "#F4EFE6", "#0A0706"),
        };
        var key = new Button
        {
            Width = k.Width,
            Height = 28,
            Content = k.Label,
            Background = Gradient(from, to),
            Foreground = B(fore),
            BorderBrush = B(edge),
            BorderThickness = new(1.5),
            FontSize = k.Label.Length == 1 ? 18 : 15,
            FontWeight = FontWeight.SemiBold,
            Focusable = false,
            ClickMode = ClickMode.Press,
            Cursor = new Cursor(StandardCursorType.Hand),
            Template = KeyTemplate,
        };
        string name = k.Second.Length > 0 ? $"{k.Label}: {k.Help}\n{k.Second}: {k.SecondHelp}" : $"{k.Label}: {k.Help}";
        ToolTip.SetTip(key, $"{name}\nPC key: {k.Shortcut}");
        ToolTip.SetShowDelay(key, 900);
        AutomationProperties.SetName(key, k.Label);
        key.Click += (_, _) => KeyPressed?.Invoke(k.Code);
        if (k.Code == Op.Div)
        {
            key.AddHandler(PointerPressedEvent, (_, _) => PauseHeld?.Invoke(true), RoutingStrategies.Tunnel);
            key.AddHandler(PointerReleasedEvent, (_, _) => PauseHeld?.Invoke(false), RoutingStrategies.Tunnel);
            key.PointerCaptureLost += (_, _) => PauseHeld?.Invoke(false);
        }
        _keys[k.Code] = key;
        Place(key, k.X - k.Width / 2, k.Y - 14);
        if (k.Second.Length > 0) Label(k.Second, k.X, k.Y - 25, 13.5, k.Blue ? "#7DB2DA" : "#A8966A");
    }

    static readonly IControlTemplate KeyTemplate = new FuncControlTemplate<Button>((button, _) =>
    {
        var text = new ContentPresenter
        {
            HorizontalContentAlignment = HorizontalAlignment.Center,
            VerticalContentAlignment = VerticalAlignment.Center,
            [!ContentPresenter.ContentProperty] = button[!ContentControl.ContentProperty],
        };
        return new Border
        {
            CornerRadius = new(3),
            Child = text,
            [!Border.BackgroundProperty] = button[!BackgroundProperty],
            [!Border.BorderBrushProperty] = button[!TemplatedControl.BorderBrushProperty],
            [!Border.BorderThicknessProperty] = button[!TemplatedControl.BorderThicknessProperty],
        };
    });

    Control Switch(double x, double width, string tip, Action toggled)
    {
        Box(x, 166, width, 34, B("#0A0B0D"));
        var knob = new Border
        {
            Width = width - 28,
            Height = 32,
            Background = new LinearGradientBrush
            {
                StartPoint = new(0, 0, RelativeUnit.Absolute),
                EndPoint = new(4, 0, RelativeUnit.Absolute),
                SpreadMethod = GradientSpreadMethod.Repeat,
                GradientStops = { new(Color.Parse("#33363C"), 0), new(Color.Parse("#15171A"), 1) },
            },
            Cursor = new Cursor(StandardCursorType.Hand),
        };
        ToolTip.SetTip(knob, tip);
        AutomationProperties.SetName(knob, tip);
        knob.PointerPressed += (_, _) => toggled();
        Place(knob, x, 167);
        return knob;
    }

    void Box(double x, double y, double w, double h, IBrush fill, double radius = 0, string? border = null) =>
        Place(new Border
        {
            Width = w, Height = h, Background = fill, CornerRadius = new(radius),
            BorderBrush = border is null ? null : B(border), BorderThickness = new(border is null ? 0 : 1.5),
        }, x, y);

    void Text(string text, double x, double y, double size, string color, FontWeight weight) =>
        Place(new TextBlock { Text = text, FontSize = size, Foreground = B(color), FontWeight = weight, IsHitTestVisible = false }, x, y);

    // Text centred on a point.
    void Label(string text, double x, double y, double size, string color) =>
        Place(new TextBlock
        {
            Text = text, FontSize = size, Foreground = B(color), Width = 80, TextAlignment = TextAlignment.Center, IsHitTestVisible = false,
        }, x - 40, y - size * 0.65);

    void Place(Control c, double x, double y)
    {
        SetLeft(c, x);
        SetTop(c, y);
        Children.Add(c);
    }
}
