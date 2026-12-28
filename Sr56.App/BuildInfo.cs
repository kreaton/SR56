using System.Globalization;
using System.Reflection;

namespace Sr56.App;

/// <summary>Version, commit and build time stamped in by Directory.Build.props.</summary>
public static class BuildInfo
{
    static readonly Assembly Assembly = typeof(BuildInfo).Assembly;

    // "1.0.3+a1b2c3d4..." - the part after + is the git commit, when the build had one.
    static readonly string[] Informational =
        (Assembly.GetCustomAttribute<AssemblyInformationalVersionAttribute>()?.InformationalVersion ?? "0.0.0").Split('+', 2);

    public static string Version { get; } = Informational[0];

    public static string? Commit { get; } =
        Informational.Length > 1 ? Informational[1][..Math.Min(7, Informational[1].Length)] : null;

    public static DateTime? BuildDate { get; } =
        DateTime.TryParse(
            Assembly.GetCustomAttributes<AssemblyMetadataAttribute>().FirstOrDefault(a => a.Key == "BuildDate")?.Value,
            CultureInfo.InvariantCulture, DateTimeStyles.AdjustToUniversal | DateTimeStyles.AssumeUniversal, out var utc)
            ? utc
            : null;

    /// <summary>"v1.0.3 · 2026-12-17 14:32 · a1b2c3d", with the build time in the PC's local time.</summary>
    public static string Display { get; } = string.Join(" · ", new[]
    {
        "v" + Version,
        BuildDate?.ToLocalTime().ToString("yyyy-MM-dd HH:mm", CultureInfo.InvariantCulture),
        Commit,
    }.Where(part => part is not null));

    public const string Copyright = "© 2026 Per Hejndorf";

    /// <summary>Public GitHub repo whose releases BuildRelease.ps1 uploads to and the app updates from.</summary>
    public const string RepoUrl = "https://github.com/kreaton/SR56";
}
