using Avalonia;
using Velopack;

namespace Sr56.App;

static class Program
{
    [STAThread]
    public static int Main(string[] args)
    {
        // Must be the first thing to run: handles Velopack's install/update/uninstall hooks and may exit the process.
        // It installs an update that was downloaded earlier, but not while another copy is open: that would close it.
        VelopackApp.Build()
            .SetAutoApplyOnStartup(!Updater.IsAnotherCopyRunning())
            .Run();

        if (args is [var file, ..]) args = [Path.GetFullPath(file)];
        // Staying in the install folder, where the Start menu starts the app, would block updates: they rename the folder.
        if (Updater.IsInstalled) Environment.CurrentDirectory = Environment.GetFolderPath(Environment.SpecialFolder.UserProfile);

        Updater.Start(BuildInfo.RepoUrl);
        int result = BuildAvaloniaApp().StartWithClassicDesktopLifetime(args);
        Updater.InstallOnExit();        // a downloaded update is installed after the app has closed
        return result;
    }

    public static AppBuilder BuildAvaloniaApp() =>
        AppBuilder.Configure<App>().UsePlatformDetect().WithInterFont().LogToTrace();
}
