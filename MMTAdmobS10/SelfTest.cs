using Plugin.MauiMtAdmob;
using Plugin.MauiMtAdmob.Extra;

namespace MMTAdmobSample10;

/// <summary>
/// Self-test mode: runs every ad format unattended and logs results with the
/// "[MTSelfTest]" prefix, so the sample can be verified from logs alone.
///
/// Enable it with a launch argument or environment variable whose value is a
/// comma-separated list of options (empty or "1" = defaults):
///   iOS simulator: xcrun simctl launch --console-pty booted &lt;bundle-id&gt; --self-test=show
///   iOS device:    xcrun devicectl device process launch --console --device &lt;udid&gt; &lt;bundle-id&gt; --self-test=show
///   Android:       adb shell am start -n &lt;package&gt;/&lt;activity&gt; --es selftest show
///   any platform:  MTADMOB_SELFTEST=show (env var; SIMCTL_CHILD_MTADMOB_SELFTEST for simctl)
///
/// Options:
///   show    - also show the full-screen ads (they are dismissed automatically on iOS)
///   reset   - reset consent before the run, so the consent form is shown again
///   skipconsent - set SkipConsent, as an app with its own consent handling would
///                 (with "reset", consent status stays Unknown)
///   banner  - run only the banner device test (BannerDeviceTestPage): no-fallback regression, then the
///             banner fallback cycle; about 12 minutes, Google's test ad units only
///   long    - with "banner", wait through the 5-minute retry too (about 20 minutes)
///
/// Without "skipconsent", consent goes through the real UMP flow, as in a normal
/// launch: when the form is required it waits for a tap.
///
/// Output: one "[MTSelfTest] RESULT ..." line per step, then "[MTSelfTest] SUMMARY ..."
/// and "[MTSelfTest] DONE". The same lines are written to selftest.log in AppDataDirectory.
/// </summary>
public static class SelfTest
{
    public const string Tag = "[MTSelfTest]";
    const string ArgName = "--self-test";
    const string EnvName = "MTADMOB_SELFTEST";

    public static bool IsEnabled { get; private set; }
    public static bool ShowAds { get; private set; }
    public static bool ResetConsent { get; private set; }
    public static bool SkipConsent { get; private set; }
    public static bool BannerOnly { get; private set; }
    public static bool Long { get; private set; }

    public static SelfTestRecorder Recorder { get; } = new();

    /// <summary>
    /// Reads the options from the command line and the environment. Call it before
    /// CrossMauiMTAdmob.Current.Init so that event recording covers the whole startup.
    /// </summary>
    public static void Configure(IEnumerable<string>? args, string? platformSpec = null)
    {
        string? spec = platformSpec;

        foreach (var arg in args ?? [])
        {
            if (arg == ArgName)
                spec ??= "";
            else if (arg.StartsWith(ArgName + "=", StringComparison.Ordinal))
                spec = arg[(ArgName.Length + 1)..];
        }

        spec ??= Environment.GetEnvironmentVariable(EnvName);
        if (spec == null)
            return;

        var options = spec.Split(',', StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries)
                          .Select(o => o.ToLowerInvariant())
                          .ToHashSet();

        IsEnabled = true;
        ShowAds = options.Contains("show");
        ResetConsent = options.Contains("reset");
        SkipConsent = options.Contains("skipconsent");
        BannerOnly = options.Contains("banner");
        Long = options.Contains("long");

        if (SkipConsent)
            CrossMauiMTAdmob.Current.SkipConsent = true;

        Recorder.Attach();
        Log($"CONFIG show={ShowAds} reset={ResetConsent} skipConsent={SkipConsent} banner={BannerOnly} long={Long}");
    }

    public static void Log(string message) => Console.WriteLine($"{Tag} {message}");
}

/// <summary>
/// Records every global plugin event from startup onwards, so a step can wait for
/// an event even if it fired before the self-test page appeared.
/// </summary>
public class SelfTestRecorder
{
    public record Entry(DateTime Time, string Name, string Detail);

    readonly List<Entry> _entries = [];
    bool _attached;

    public void Add(string name, string detail = "")
    {
        lock (_entries)
            _entries.Add(new Entry(DateTime.UtcNow, name, detail));
        SelfTest.Log($"EVENT {name}{(detail.Length > 0 ? " " + detail : "")}");
    }

    public IReadOnlyList<Entry> Since(DateTime since, params string[] names)
    {
        lock (_entries)
            return _entries.Where(e => e.Time >= since && (names.Length == 0 || names.Contains(e.Name))).ToList();
    }

    /// <summary>Waits for the first of <paramref name="names"/> recorded at or after <paramref name="since"/>.</summary>
    public async Task<Entry?> WaitAsync(DateTime since, TimeSpan timeout, params string[] names)
    {
        var deadline = DateTime.UtcNow + timeout;
        while (DateTime.UtcNow < deadline)
        {
            var hit = Since(since, names).FirstOrDefault();
            if (hit != null)
                return hit;
            await Task.Delay(100);
        }
        return null;
    }

    static string Err(MTEventArgs e) => $"reason={e.Reason} code={e.ErrorCode} domain={e.ErrorDomain} msg={e.ErrorMessage}";

    public void Attach()
    {
        if (_attached)
            return;
        _attached = true;

        var a = CrossMauiMTAdmob.Current;

        a.OnMobileAdsInitialized += (_, _) => Add("MobileAdsInitialized");

        a.OnInterstitialLoaded += (_, _) => Add("InterstitialLoaded");
        a.OnInterstitialFailedToLoad += (_, e) => Add("InterstitialFailedToLoad", Err(e));
        a.OnInterstitialOpened += (_, _) => Add("InterstitialOpened");
        a.OnInterstitialClosed += (_, _) => Add("InterstitialClosed");
        a.OnInterstitialFailedToShow += (_, e) => Add("InterstitialFailedToShow", Err(e));
        a.OnInterstitialImpression += (_, _) => Add("InterstitialImpression");
        a.OnInterstitialClicked += (_, _) => Add("InterstitialClicked");

        a.OnRewardedLoaded += (_, _) => Add("RewardedLoaded");
        a.OnRewardedFailedToLoad += (_, e) => Add("RewardedFailedToLoad", Err(e));
        a.OnRewardedOpened += (_, _) => Add("RewardedOpened");
        a.OnRewardedClosed += (_, _) => Add("RewardedClosed");
        a.OnRewardedFailedToShow += (_, e) => Add("RewardedFailedToShow", Err(e));
        a.OnRewardedImpression += (_, _) => Add("RewardedImpression");
        a.OnRewardedClicked += (_, _) => Add("RewardedClicked");
        a.OnUserEarnedReward += (_, e) => Add("UserEarnedReward", $"type={e.RewardType} amount={e.RewardAmount}");

        a.OnAppOpenAdLoaded += (_, _) => Add("AppOpenLoaded");
        a.OnAppOpenFailedToLoad += (_, e) => Add("AppOpenFailedToLoad", Err(e));
        a.OnAppOpenOpened += (_, _) => Add("AppOpenOpened");
        a.OnAppOpenClosed += (_, _) => Add("AppOpenClosed");
        a.OnAppOpenFailedToShow += (_, e) => Add("AppOpenFailedToShow", Err(e));
        a.OnAppOpenImpression += (_, _) => Add("AppOpenImpression");
        a.OnAppOpenClicked += (_, _) => Add("AppOpenClicked");

        a.OnNativeAdLoaded += (_, _) => Add("NativeLoaded");
        a.OnNativeAdFailedToLoad += (_, e) => Add("NativeFailedToLoad", Err(e));
        a.OnNativeAdFailedToShow += (_, e) => Add("NativeFailedToShow", Err(e));
        a.OnNativeAdImpression += (_, _) => Add("NativeImpression");
        a.OnNativeAdClicked += (_, _) => Add("NativeClicked");
        a.OnNativeAdOpened += (_, _) => Add("NativeOpened");
        a.OnNativeAdClosed += (_, _) => Add("NativeClosed");

        a.OnConsentInfoUpdateSuccess += (_, _) => Add("ConsentInfoUpdateSuccess");
        a.OnConsentInfoUpdateFailure += (_, e) => Add("ConsentInfoUpdateFailure", Err(e));
        a.OnConsentFormLoadSuccess += (_, _) => Add("ConsentFormLoadSuccess");
        a.OnConsentFormLoadFailure += (_, e) => Add("ConsentFormLoadFailure", Err(e));
        a.OnConsentFormDismissed += (_, e) => Add("ConsentFormDismissed", e.ErrorCode == null ? "" : Err(e));

        a.OnAdPaid += (_, e) => Add("AdPaid", $"format={e.AdFormat} unit={e.AdUnitId} micros={e.ValueMicros} {e.CurrencyCode} precision={e.Precision} source={e.AdSourceName}");
        a.OnAdInspectorClosed += (_, e) => Add("AdInspectorClosed", e.ErrorCode == null ? "" : Err(e));
    }
}
