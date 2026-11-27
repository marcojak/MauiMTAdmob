using System.Reflection;

namespace MMTAdmobSample10;

/// <summary>What the build was given: -p:BeeAppieAppKey=bak_test_… (and, to try a local BeeAppie, -p:BeeAppieApiUrl=…).</summary>
internal static class BeeAppieSettings
{
    public static string AppKey => Read("BeeAppieAppKey") ?? "";

    /// <summary>Null for the BeeAppie cloud.</summary>
    public static Uri? ApiUrl => Uri.TryCreate(Read("BeeAppieApiUrl"), UriKind.Absolute, out var url) ? url : null;

    private static string? Read(string key) =>
        typeof(BeeAppieSettings).Assembly.GetCustomAttributes<AssemblyMetadataAttribute>()
            .FirstOrDefault(a => a.Key == key)?.Value is { Length: > 0 } value ? value : null;
}
