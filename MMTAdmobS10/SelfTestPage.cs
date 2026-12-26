using System.Diagnostics;
using Plugin.MauiMtAdmob;
using Plugin.MauiMtAdmob.Controls;
using Plugin.MauiMtAdmob.Interfaces;

namespace MMTAdmobSample10;

/// <summary>
/// Runs the self-test steps one after another. See <see cref="SelfTest"/> for how to launch it.
/// </summary>
public class SelfTestPage : ContentPage
{
    // Google's public test ad units.
    static readonly bool IsAndroid = DeviceInfo.Platform == DevicePlatform.Android;
    static readonly string BannerId = IsAndroid ? "ca-app-pub-3940256099942544/6300978111" : "ca-app-pub-3940256099942544/2934735716";
    static readonly string InterstitialId = IsAndroid ? "ca-app-pub-3940256099942544/1033173712" : "ca-app-pub-3940256099942544/4411468910";
    static readonly string RewardedId = IsAndroid ? "ca-app-pub-3940256099942544/5224354917" : "ca-app-pub-3940256099942544/1712485313";
    static readonly string RewardedInterstitialId = IsAndroid ? "ca-app-pub-3940256099942544/5354046379" : "ca-app-pub-3940256099942544/6978759866";

    static readonly TimeSpan LoadTimeout = TimeSpan.FromSeconds(30);
    static readonly TimeSpan ShowTimeout = TimeSpan.FromSeconds(10);
    static readonly TimeSpan RewardTimeout = TimeSpan.FromSeconds(40);

    readonly VerticalStackLayout _results = new() { Spacing = 4, Padding = 12 };
    readonly VerticalStackLayout _adHost = new() { Padding = 12 };
    readonly List<string> _logLines = [];
    int _pass, _fail, _skip;
    bool _started;

    IMTAdmob Ads => CrossMauiMTAdmob.Current;
    SelfTestRecorder Recorder => SelfTest.Recorder;

    public SelfTestPage()
    {
        Title = "Self-test";
        Content = new Grid
        {
            RowDefinitions = [new RowDefinition(GridLength.Auto), new RowDefinition(GridLength.Auto), new RowDefinition(GridLength.Star)],
            Children =
            {
                new Label { Text = "MTAdmob self-test", FontSize = 22, FontAttributes = FontAttributes.Bold, Padding = new Thickness(12, 12, 12, 0), AutomationId = "SelfTestTitle" },
                SetRow(_adHost, 1),
                SetRow(new ScrollView { Content = _results }, 2),
            }
        };
    }

    static View SetRow(View view, int row)
    {
        Grid.SetRow(view, row);
        return view;
    }

    protected override async void OnAppearing()
    {
        base.OnAppearing();
        if (_started)
            return;
        _started = true;

        try
        {
            await RunAsync();
        }
        catch (Exception ex)
        {
            Report("runner", false, 0, $"unhandled {ex.GetType().Name}: {ex.Message}");
        }
        finally
        {
            Finish();
        }
    }

    async Task RunAsync()
    {
        var initialised = await InitialiseAsync();
        ReportEnvironment(); // after Init, which validates the license
        if (!initialised)
            return; // Nothing else can load without the SDK.

        // App open ads would otherwise pop up over later steps; the app-open step turns them back on.
        var openAdsWereEnabled = Ads.AreOpenAdsEnabled;
        Ads.AreOpenAdsEnabled = false;
        await CloseStartupAppOpenAdAsync();

        ReportConsentAndTracking();
        await BannerAsync();
        await FullScreenAsync("interstitial",
            load: () => Ads.LoadInterstitial(InterstitialId),
            isLoaded: Ads.IsInterstitialLoaded,
            show: Ads.ShowInterstitial,
            prefix: "Interstitial");
        await FullScreenAsync("rewarded",
            load: () => Ads.LoadRewarded(RewardedId),
            isLoaded: () => Ads.IsRewardedLoaded(),
            show: () => Ads.ShowRewarded(),
            prefix: "Rewarded",
            expectReward: true);
        await FullScreenAsync("rewarded-interstitial",
            load: () => Ads.LoadRewardInterstitial(RewardedInterstitialId),
            isLoaded: () => Ads.IsRewardInterstitialLoaded(),
            show: () => Ads.ShowRewardInterstitial(),
            prefix: "Rewarded", // rewarded interstitials raise the rewarded events
            expectReward: true);
        await NativeAsync();
        await AppOpenAsync(openAdsWereEnabled);
        ReportPaidEvents();
    }

    void ReportEnvironment()
    {
        var flavor = typeof(CrossMauiMTAdmob).Assembly.GetName().Name;
        Report("environment", null, 0,
            $"lib={flavor} platform={DeviceInfo.Platform} os={DeviceInfo.VersionString} model={DeviceInfo.Model} " +
            $"type={DeviceInfo.DeviceType} sdk={SafeGet(Ads.GetSdkVersion)} licensed={Ads.IsLicensed}");
    }

    async Task<bool> InitialiseAsync()
    {
        var sw = Stopwatch.StartNew();

        if (Recorder.Since(DateTime.MinValue, "MobileAdsInitialized").Count == 0 && !Ads.IsConsentInitialised)
            Ads.InitialiseConsent();

        // The consent form, when shown, waits for a tap, so allow time for it.
        SelfTest.Log("WAIT consent: the form, if shown, needs a tap");
        var hit = await Recorder.WaitAsync(DateTime.MinValue, TimeSpan.FromMinutes(3), "MobileAdsInitialized");

        var consentEvents = string.Join(",", Recorder.Since(DateTime.MinValue,
            "ConsentInfoUpdateSuccess", "ConsentInfoUpdateFailure", "ConsentFormLoadSuccess", "ConsentFormLoadFailure", "ConsentFormDismissed")
            .Select(e => e.Name));
        Report("initialise", hit != null, sw.ElapsedMilliseconds,
            $"consentInitialised={Ads.IsConsentInitialised} consentEvents=[{consentEvents}]");
        return hit != null;
    }

    void ReportConsentAndTracking()
    {
        if (!Ads.IsLicensed)
        {
            Report("consent-status", null, 0, "skipped: not licensed", skip: true);
        }
        else
        {
            Report("consent-status", null, 0,
                $"status={SafeGet(() => Ads.GetConsentStatus())} privacyOptions={Ads.PrivacyOptionStatus} " +
                $"personalised={SafeGet(Ads.CanShowPersonalisedAds)} nonPersonalised={SafeGet(Ads.CanShowNonPersonalisedAds)} limited={SafeGet(Ads.CanShowLimitedAds)}");
        }

        if (DeviceInfo.Platform == DevicePlatform.iOS)
            Report("tracking", null, 0, $"authorized={SafeGet(Ads.GetTrackingAuthorizationStatus)}");
    }

    async Task BannerAsync()
    {
        var sw = Stopwatch.StartNew();
        var view = new MTAdView { AdsId = BannerId, HeightRequest = 60 };
        var loaded = new TaskCompletionSource<string>(TaskCreationOptions.RunContinuationsAsynchronously);
        var impression = new TaskCompletionSource(TaskCreationOptions.RunContinuationsAsynchronously);
        view.AdsLoaded += (_, _) => loaded.TrySetResult("loaded");
        view.AdsFailedToLoad += (_, e) => loaded.TrySetResult($"failed reason={e.Reason} code={e.ErrorCode} msg={e.ErrorMessage}");
        view.AdsImpression += (_, _) => impression.TrySetResult();

        // The handler loads on its own when attached; only nudge it if that did not happen.
        _adHost.Add(view);
        if (await Task.WhenAny(loaded.Task, Task.Delay(5000)) != loaded.Task)
            view.LoadAd();

        var result = await Task.WhenAny(loaded.Task, Task.Delay(LoadTimeout)) == loaded.Task ? loaded.Task.Result : "timeout";
        var gotImpression = result == "loaded" && await Task.WhenAny(impression.Task, Task.Delay(5000)) == impression.Task;
        Report("banner", result == "loaded", sw.ElapsedMilliseconds, $"{result} impression={gotImpression}");
    }

    async Task FullScreenAsync(string step, Action load, Func<bool> isLoaded, Action show, string prefix, bool expectReward = false)
    {
        var sw = Stopwatch.StartNew();
        var since = DateTime.UtcNow;
        load();

        var hit = await Recorder.WaitAsync(since, LoadTimeout, $"{prefix}Loaded", $"{prefix}FailedToLoad");
        var loadedFlag = SafeGet(isLoaded);
        var loadOk = hit?.Name == $"{prefix}Loaded" && loadedFlag == true;
        Report($"{step}-load", loadOk, sw.ElapsedMilliseconds,
            $"{hit?.Name ?? "timeout"} {hit?.Detail} isLoaded={loadedFlag}".TrimEnd());

        if (!loadOk)
            return;
        if (!SelfTest.ShowAds)
        {
            Report($"{step}-show", null, 0, "skipped: run with the \"show\" option", skip: true);
            return;
        }

        sw.Restart();
        since = DateTime.UtcNow;
        show();

        var opened = await Recorder.WaitAsync(since, ShowTimeout, $"{prefix}Opened", $"{prefix}FailedToShow");
        var impression = await Recorder.WaitAsync(since, ShowTimeout, $"{prefix}Impression");
        var reward = expectReward && opened?.Name == $"{prefix}Opened"
            ? await Recorder.WaitAsync(since, RewardTimeout, "UserEarnedReward")
            : null;

        var (dismissed, closed) = await CloseFullScreenAsync(since, $"{prefix}Closed");

        var showOk = opened?.Name == $"{prefix}Opened" && impression != null && closed != null && (!expectReward || reward != null);
        Report($"{step}-show", showOk, sw.ElapsedMilliseconds,
            $"opened={opened?.Name ?? "timeout"} {opened?.Detail} impression={impression != null} " +
            (expectReward ? $"reward={(reward == null ? "none" : reward.Detail)} " : "") +
            $"dismissed={dismissed} closed={closed != null}");
    }

    async Task NativeAsync()
    {
        if (!Ads.IsLicensed)
        {
            Report("native-load", null, 0, "skipped: not licensed", skip: true);
            return;
        }

        var sw = Stopwatch.StartNew();
        var since = DateTime.UtcNow;
        Ads.LoadNativeAd();
        var hit = await Recorder.WaitAsync(since, LoadTimeout, "NativeLoaded", "NativeFailedToLoad");
        Report("native-load", hit?.Name == "NativeLoaded", sw.ElapsedMilliseconds, $"{hit?.Name ?? "timeout"} {hit?.Detail}".TrimEnd());

        if (hit?.Name == "NativeLoaded")
            await NativeShowAsync();
    }

    /// <summary>
    /// Renders the loaded native ad in the page. Native ads only record an impression (and
    /// so only report revenue) once they are on screen.
    /// </summary>
    async Task NativeShowAsync()
    {
        var sw = Stopwatch.StartNew();
        var since = DateTime.UtcNow;
        var view = new MTNativeAdView { ContentTemplate = NativeTemplate() };
        _adHost.Add(view);

        // Give the handler a moment to attach before asking it to render.
        await Task.Delay(500);
        view.ShowNativeAd();

        var impression = await Recorder.WaitAsync(since, ShowTimeout, "NativeImpression");
        var paid = await WaitForPaidAsync(since, "format=Native", ShowTimeout);
        Report("native-show", impression != null, sw.ElapsedMilliseconds,
            $"impression={impression != null} paid={paid != null}{(paid != null ? " " + paid.Detail : "")}");
    }

    async Task<SelfTestRecorder.Entry?> WaitForPaidAsync(DateTime since, string format, TimeSpan timeout)
    {
        var deadline = DateTime.UtcNow + timeout;
        while (DateTime.UtcNow < deadline)
        {
            var hit = Recorder.Since(since, "AdPaid").FirstOrDefault(p => p.Detail.StartsWith(format + " ", StringComparison.Ordinal));
            if (hit != null)
                return hit;
            await Task.Delay(100);
        }
        return null;
    }

    static ControlTemplate NativeTemplate() => new(() => new VerticalStackLayout
    {
        Spacing = 4,
        Children =
        {
            new Label { AutomationId = "Attribution", Text = "Ad", FontAttributes = FontAttributes.Bold, TextColor = Colors.White, BackgroundColor = Color.FromArgb("#FFCC66"), HorizontalOptions = LayoutOptions.Start },
            new Label { AutomationId = "Headline", FontAttributes = FontAttributes.Bold, FontSize = 12 },
            new MTMediaView { AutomationId = "Media", HeightRequest = 150 },
            new Label { AutomationId = "Body", FontSize = 12 },
            new Button { AutomationId = "CallToAction", HorizontalOptions = LayoutOptions.Center },
        }
    });

    /// <summary>An app open ad may have been shown at startup, on top of this page.</summary>
    async Task CloseStartupAppOpenAdAsync()
    {
        var opened = Recorder.Since(DateTime.MinValue, "AppOpenOpened").Count;
        var closed = Recorder.Since(DateTime.MinValue, "AppOpenClosed").Count;
        if (opened > closed)
            await CloseFullScreenAsync(DateTime.MinValue, "AppOpenClosed");
    }

    async Task AppOpenAsync(bool wasEnabled)
    {
        var sw = Stopwatch.StartNew();
        var minutes = Ads.MinutesBetweenOpenAds;
        Ads.AreOpenAdsEnabled = true;
        Ads.MinutesBetweenOpenAds = 0;

        // If an app open ad already loaded at startup, judge that one; otherwise trigger a new one.
        // OnResume loads the ad if needed and shows it as soon as it is loaded.
        var since = Recorder.Since(DateTime.MinValue, "AppOpenLoaded").Count > 0 ? DateTime.MinValue : DateTime.UtcNow;
        if (since != DateTime.MinValue)
            Ads.OnResume();
        var hit = await Recorder.WaitAsync(since, LoadTimeout, "AppOpenLoaded", "AppOpenFailedToLoad");
        SelfTestRecorder.Entry? opened = null;
        if (hit?.Name == "AppOpenLoaded")
        {
            opened = await Recorder.WaitAsync(since, ShowTimeout, "AppOpenOpened", "AppOpenFailedToShow");
            if (opened == null)
            {
                // Loaded while open ads were switched off, so it was kept rather than shown.
                var showSince = DateTime.UtcNow;
                Ads.OnResume();
                opened = await Recorder.WaitAsync(showSince, ShowTimeout, "AppOpenOpened", "AppOpenFailedToShow");
            }
        }
        var (dismissed, closedEntry) = opened?.Name == "AppOpenOpened"
            ? await CloseFullScreenAsync(since, "AppOpenClosed")
            : (false, null);
        var closed = closedEntry != null;

        Ads.AreOpenAdsEnabled = wasEnabled;
        Ads.MinutesBetweenOpenAds = minutes;

        if (hit == null)
        {
            // The app open manager is only created when open ads are enabled in Init,
            // which needs a license; otherwise silence is expected.
            if (wasEnabled && Ads.IsLicensed)
                Report("app-open", false, sw.ElapsedMilliseconds, "no load response although open ads are enabled");
            else
                Report("app-open", null, sw.ElapsedMilliseconds, $"skipped: open ads enabled={wasEnabled} licensed={Ads.IsLicensed}", skip: true);
            return;
        }

        Report("app-open", hit.Name == "AppOpenLoaded" && opened?.Name == "AppOpenOpened" && closed, sw.ElapsedMilliseconds,
            $"{hit.Name} {hit.Detail} opened={opened?.Name ?? "timeout"} dismissed={dismissed} closed={closed}");
    }

    void ReportPaidEvents()
    {
        var paid = Recorder.Since(DateTime.MinValue, "AdPaid");
        Report("ad-paid", null, 0, $"count={paid.Count} formats=[{string.Join(",", paid.Select(p => p.Detail.Split(' ')[0]))}]");
    }

    /// <summary>
    /// Closes the full-screen ad and waits for its closed event. Ads can ignore the back key
    /// for their first seconds, so this retries a few times.
    /// </summary>
    async Task<(bool Dismissed, SelfTestRecorder.Entry? Closed)> CloseFullScreenAsync(DateTime since, string closedEvent)
    {
        var dismissed = false;
        for (var attempt = 0; attempt < 4; attempt++)
        {
            dismissed |= await DismissFullScreenAsync(attempt);
            var closed = await Recorder.WaitAsync(since, TimeSpan.FromSeconds(5), closedEvent);
            if (closed != null)
                return (dismissed, closed);
        }
        return (dismissed, null);
    }

    /// <summary>
    /// Closes a full-screen ad without a tap. On Android the ad runs in its own activity,
    /// so the driver has to do it: a back key on the first attempt, then a tap on the close
    /// button (Next-Gen interstitials ignore the back key).
    /// </summary>
    async Task<bool> DismissFullScreenAsync(int attempt)
    {
#if IOS
        var window = UIKit.UIApplication.SharedApplication.ConnectedScenes
            .OfType<UIKit.UIWindowScene>()
            .SelectMany(s => s.Windows)
            .FirstOrDefault(w => w.IsKeyWindow);
        var root = window?.RootViewController;
        if (root?.PresentedViewController == null)
            return false;

        var done = new TaskCompletionSource(TaskCreationOptions.RunContinuationsAsynchronously);
        root.DismissViewController(true, () => done.TrySetResult());
        await Task.WhenAny(done.Task, Task.Delay(3000));
        return done.Task.IsCompleted;
#else
        SelfTest.Log($"ACTION close-ad attempt={attempt}");
        await Task.CompletedTask;
        return false;
#endif
    }

    void Report(string step, bool? ok, long ms, string detail, bool skip = false)
    {
        var status = skip ? "SKIP" : ok switch { true => "PASS", false => "FAIL", null => "INFO" };
        if (skip) _skip++;
        else if (ok == true) _pass++;
        else if (ok == false) _fail++;

        var line = $"RESULT {step} {status} {ms}ms {detail}";
        SelfTest.Log(line);
        _logLines.Add(line);

        _results.Add(new Label
        {
            Text = $"{status}  {step}  {detail}",
            FontSize = 12,
            TextColor = status switch { "PASS" => Colors.Green, "FAIL" => Colors.Red, _ => Colors.Gray },
            AutomationId = $"SelfTest_{step}",
        });
    }

    void Finish()
    {
        var summary = $"SUMMARY pass={_pass} fail={_fail} skip={_skip}";
        SelfTest.Log(summary);
        SelfTest.Log("DONE");
        _logLines.Add(summary);
        _results.Insert(0, new Label { Text = summary, FontAttributes = FontAttributes.Bold, AutomationId = "SelfTestSummary" });

        try
        {
            File.WriteAllLines(Path.Combine(FileSystem.AppDataDirectory, "selftest.log"), _logLines);
        }
        catch (Exception ex)
        {
            SelfTest.Log($"could not write selftest.log: {ex.Message}");
        }
    }

    static object? SafeGet<T>(Func<T> get)
    {
        try { return get(); }
        catch (Exception ex) { return $"error:{ex.GetType().Name}"; }
    }

    static bool? SafeGet(Func<bool> get)
    {
        try { return get(); }
        catch { return null; }
    }
}
