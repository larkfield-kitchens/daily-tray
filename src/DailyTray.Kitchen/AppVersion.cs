using System.Reflection;

namespace DailyTray.Kitchen;

// Says which version is running, and from which commit it was built.
public record AppVersion(string Version, string Commit)
{
    // The build writes both into the program, in this form: 1.0.0+3f2c1ab...
    public static AppVersion Current { get; } = Read(
        typeof(AppVersion).Assembly
            .GetCustomAttribute<AssemblyInformationalVersionAttribute>()!
            .InformationalVersion);

    public static AppVersion Read(string stamp)
    {
        var parts = stamp.Split('+');
        var commit = parts.Length > 1 ? parts[1] : "unknown";

        return new AppVersion(parts[0], commit[..Math.Min(7, commit.Length)]);
    }
}
