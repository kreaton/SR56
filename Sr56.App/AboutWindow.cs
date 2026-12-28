using Avalonia;
using Avalonia.Automation;
using Avalonia.Controls;
using Avalonia.Input;
using Avalonia.Layout;
using Avalonia.Media;
using Avalonia.Media.Imaging;
using Avalonia.Platform;

namespace Sr56.App;

/// <summary>Version, licence and links, and a check for updates.</summary>
public sealed class AboutWindow : Window
{
    static readonly IBrush Quiet = new SolidColorBrush(Color.Parse("#A8B0AC")), LinkColor = new SolidColorBrush(Color.Parse("#5CC8E0"));
    readonly Window _main;
    readonly TextBlock _status = new() { TextWrapping = TextWrapping.Wrap, MaxWidth = 400, HorizontalAlignment = HorizontalAlignment.Left, Margin = new(0, 14, 0, 0) };
    readonly Button _update;
    bool _ready;

    public AboutWindow(Window main)
    {
        _main = main;
        Title = "About SR-56 Simulator";
        Icon = main.Icon;
        SizeToContent = SizeToContent.WidthAndHeight; CanResize = false; CanMinimize = false;
        WindowStartupLocation = WindowStartupLocation.CenterOwner; ShowInTaskbar = false;
        Background = new SolidColorBrush(Color.Parse("#171C1A")); Foreground = Brushes.White; FontSize = 13;

        var icon = Picture("app.png", 64, 64);
        icon.VerticalAlignment = VerticalAlignment.Top;
        _update = new Button { Content = "Check for updates", Padding = new(12, 6), Margin = new(0, 0, 8, 0) };
        _update.Click += async (_, _) => await Update();
        var ok = new Button { Content = "OK", IsDefault = true, IsCancel = true, MinWidth = 96, Padding = new(12, 6), HorizontalContentAlignment = HorizontalAlignment.Center };
        ok.Click += (_, _) => Close();

        _status.Text = Updater.IsInstalled
            ? "It looks for updates when it starts, and installs them when you close it."
            : "This copy was not installed, so it does not update itself.";

        Content = new StackPanel
        {
            Margin = new(28, 24, 28, 20), MinWidth = 320,
            Children =
            {
                new StackPanel
                {
                    Orientation = Orientation.Horizontal,
                    Children =
                    {
                        icon,
                        new StackPanel
                        {
                            Margin = new(18, 2, 0, 0), VerticalAlignment = VerticalAlignment.Center,
                            Children =
                            {
                                new TextBlock { Text = "SR-56 Simulator", FontSize = 22, FontWeight = FontWeight.SemiBold },
                                new SelectableTextBlock { Text = BuildInfo.Display, Foreground = Quiet, Margin = new(0, 2, 0, 0) }
                            }
                        }
                    }
                },
                Text("A simulator of the Texas Instruments SR-56 programmable calculator from 1976.", 18),
                Row(14, Link(BuildInfo.Copyright, "https://github.com/kreaton"), Link("MIT License", BuildInfo.RepoUrl + "/blob/main/LICENSE")),
                Text("Built with Avalonia, Velopack and the Inter font. Not affiliated with Texas Instruments.", 2, Quiet),
                Row(2, Link("Project page", BuildInfo.RepoUrl), Link("HOWTO guide", BuildInfo.RepoUrl + "/blob/main/HOWTO.md"), Link("What's new", BuildInfo.RepoUrl + "/releases")),
                // Buy Me a Coffee's own button, at the height their embed code uses for the small one.
                Row(14, Link(Picture("bmc-button.png", 128, 36), "https://www.buymeacoffee.com/phejndorf", "Buy me a coffee")),
                _status,
                new StackPanel { Orientation = Orientation.Horizontal, HorizontalAlignment = HorizontalAlignment.Right, Margin = new(0, 20, 0, 0), Children = { _update, ok } }
            }
        };
        Opened += (_, _) => ok.Focus();
    }

    static Image Picture(string asset, double width, double height)
    {
        var i = new Image { Source = new Bitmap(AssetLoader.Open(new Uri("avares://Sr56/Assets/" + asset))), Width = width, Height = height };
        RenderOptions.SetBitmapInterpolationMode(i, BitmapInterpolationMode.HighQuality);
        return i;
    }

    static TextBlock Text(string t, double top, IBrush? color = null)
    {
        var b = new TextBlock { Text = t, TextWrapping = TextWrapping.Wrap, MaxWidth = 400, HorizontalAlignment = HorizontalAlignment.Left, Margin = new(0, top, 0, 0) };
        if (color is not null) b.Foreground = color;
        return b;
    }

    static StackPanel Row(double top, params Control[] items)
    {
        var p = new StackPanel { Orientation = Orientation.Horizontal, Spacing = 16, Margin = new(0, top, 0, 0) };
        p.Children.AddRange(items);
        return p;
    }

    Button Link(object content, string url, string? name = null)
    {
        var b = new Button
        {
            Content = content, Foreground = LinkColor, Background = Brushes.Transparent, BorderThickness = new(0), Padding = new(0),
            Cursor = new Cursor(StandardCursorType.Hand)
        };
        ToolTip.SetTip(b, url.Replace("https://", ""));
        if (name is not null) AutomationProperties.SetName(b, name);
        b.Click += async (_, _) => await Launcher.LaunchUriAsync(new Uri(url));
        return b;
    }

    async Task Update()
    {
        if (_ready) { Close(); Updater.CloseAndInstall(_main); return; }
        if (!Updater.IsInstalled) { _status.Text = "Updates are only available in the installed app."; return; }

        _update.IsEnabled = false;
        _status.Text = "Checking for updates…";
        try
        {
            if (await Updater.DownloadLatestAsync() is not { } update) { _status.Text = "You have the latest version."; return; }
            if (Updater.IsAnotherCopyRunning())
            {
                _status.Text = $"Version {update.Version} is ready. It installs when you close all open copies of the app.";
                return;
            }
            _status.Text = $"Version {update.Version} is ready. Restart to install it now, or it installs when you close the app.";
            _update.Content = "Restart and install";
            _ready = true;
        }
        catch (Exception e)
        {
            _status.Text = "Update failed: " + e.Message;
        }
        finally
        {
            _update.IsEnabled = true;
        }
    }
}
